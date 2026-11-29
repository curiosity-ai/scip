-- Snowflake: unquoted names fold to upper case; "quoted" names are exact.
CREATE DATABASE IF NOT EXISTS analytics;
CREATE SCHEMA IF NOT EXISTS analytics.raw;

-- Raw events land here as VARIANT documents.
CREATE OR REPLACE TRANSIENT TABLE analytics.raw.events (
    event_id NUMBER AUTOINCREMENT,
    payload VARIANT,
    loaded_at TIMESTAMP_NTZ DEFAULT CURRENT_TIMESTAMP()
) DATA_RETENTION_TIME_IN_DAYS = 1;

CREATE TABLE analytics.raw.customers (
    id NUMBER PRIMARY KEY,
    "Display Name" VARCHAR,
    region VARCHAR
) CHANGE_TRACKING = TRUE;

CREATE TABLE analytics.raw.customers_dev CLONE analytics.raw.customers;

CREATE STAGE analytics.raw.landing URL = 's3://bucket/events/' FILE_FORMAT = (TYPE = JSON);

COPY INTO analytics.raw.events (payload)
FROM (SELECT $1 FROM @analytics.raw.landing/2024/)
FILE_FORMAT = (TYPE = JSON) ON_ERROR = CONTINUE;

CREATE OR REPLACE STREAM analytics.raw.customer_changes ON TABLE analytics.raw.customers;

CREATE OR REPLACE DYNAMIC TABLE analytics.raw.events_flat
    TARGET_LAG = '5 minutes' WAREHOUSE = transform_wh
AS
SELECT e.event_id,
       e.payload:customer.id::NUMBER AS customer_id,
       f.value:sku::STRING AS sku
FROM analytics.raw.events e,
     LATERAL FLATTEN(input => e.payload:items) f
QUALIFY ROW_NUMBER() OVER (PARTITION BY e.event_id ORDER BY e.loaded_at DESC) = 1;
