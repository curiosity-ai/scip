-- Databricks notebook source
-- Unity Catalog: catalog.schema.table names; Delta tables.
CREATE CATALOG IF NOT EXISTS main;
CREATE SCHEMA IF NOT EXISTS main.bronze;
USE CATALOG main;

CREATE TABLE IF NOT EXISTS main.bronze.events (
  event_id BIGINT GENERATED ALWAYS AS IDENTITY,
  user_id STRING COMMENT 'who',
  tags ARRAY<STRING>,
  payload STRING,
  event_date DATE
)
USING DELTA
PARTITIONED BY (event_date)
CLUSTER BY (user_id)
TBLPROPERTIES ('delta.enableChangeDataFeed' = 'true');

-- COMMAND ----------

CREATE OR REPLACE TABLE main.bronze.events_copy SHALLOW CLONE main.bronze.events;

CREATE OR REPLACE VIEW main.bronze.user_tags AS
SELECT e.user_id, tag, e.payload:device.os AS os
FROM main.bronze.events e
LATERAL VIEW explode(e.tags) t AS tag
WHERE array_contains(transform(e.tags, x -> upper(x)), 'VIP');

MERGE INTO main.bronze.events AS tgt
USING (SELECT * FROM main.bronze.events_copy VERSION AS OF 3) AS src
ON tgt.event_id = src.event_id
WHEN MATCHED THEN UPDATE SET tgt.payload = src.payload
WHEN NOT MATCHED THEN INSERT *;

INSERT OVERWRITE main.bronze.events_copy
SELECT * FROM main.bronze.events WHERE event_date >= current_date() - INTERVAL 7 DAYS;

CREATE FUNCTION main.bronze.tag_count(tags ARRAY<STRING>) RETURNS INT
RETURN size(filter(tags, t -> t <> ''));

SELECT user_id, main.bronze.tag_count(tags) AS n
FROM main.bronze.events
DISTRIBUTE BY user_id SORT BY n;
