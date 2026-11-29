  -- Snowflake: unquoted names fold to upper case; "quoted" names are exact.
--⌄ enclosing_range_start scip-sql . snowflake . ANALYTICS/
  CREATE DATABASE IF NOT EXISTS analytics;
--                              ^^^^^^^^^ definition scip-sql . snowflake . ANALYTICS/
--                                        kind Namespace
--                                        display_name analytics
--                                        documentation
--                                        > ```sql
--                                        > DATABASE analytics
--                                        > ```
--                                        documentation
--                                        > Snowflake: unquoted names fold to upper case; "quoted" names are exact.
--                                      ⌃ enclosing_range_end scip-sql . snowflake . ANALYTICS/
--⌄ enclosing_range_start scip-sql . snowflake . ANALYTICS/RAW/
  CREATE SCHEMA IF NOT EXISTS analytics.raw;
--                            ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/
--                                      ^^^ definition scip-sql . snowflake . ANALYTICS/RAW/
--                                          kind Namespace
--                                          display_name raw
--                                          documentation
--                                          > ```sql
--                                          > SCHEMA raw
--                                          > ```
--                                        ⌃ enclosing_range_end scip-sql . snowflake . ANALYTICS/RAW/
  
  -- Raw events land here as VARIANT documents.
--⌄ enclosing_range_start scip-sql . snowflake . ANALYTICS/RAW/EVENTS#
  CREATE OR REPLACE TRANSIENT TABLE analytics.raw.events (
--                                  ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/
--                                            ^^^ reference scip-sql . snowflake . ANALYTICS/RAW/
--                                                ^^^^^^ definition scip-sql . snowflake . ANALYTICS/RAW/EVENTS#
--                                                       kind Class
--                                                       display_name events
--                                                       documentation
--                                                       > ```sql
--                                                       > TABLE ANALYTICS.RAW.events
--                                                       > ```
--                                                       documentation
--                                                       > Raw events land here as VARIANT documents.
--    ⌄ enclosing_range_start scip-sql . snowflake . ANALYTICS/RAW/EVENTS#EVENT_ID.
      event_id NUMBER AUTOINCREMENT,
--    ^^^^^^^^ definition scip-sql . snowflake . ANALYTICS/RAW/EVENTS#EVENT_ID.
--             kind Field
--             display_name event_id
--             documentation
--             > ```sql
--             > event_id NUMBER AUTOINCREMENT
--             > ```
--                                ⌃ enclosing_range_end scip-sql . snowflake . ANALYTICS/RAW/EVENTS#EVENT_ID.
--    ⌄ enclosing_range_start scip-sql . snowflake . ANALYTICS/RAW/EVENTS#PAYLOAD.
      payload VARIANT,
--    ^^^^^^^ definition scip-sql . snowflake . ANALYTICS/RAW/EVENTS#PAYLOAD.
--            kind Field
--            display_name payload
--            documentation
--            > ```sql
--            > payload VARIANT
--            > ```
--                  ⌃ enclosing_range_end scip-sql . snowflake . ANALYTICS/RAW/EVENTS#PAYLOAD.
--    ⌄ enclosing_range_start scip-sql . snowflake . ANALYTICS/RAW/EVENTS#LOADED_AT.
      loaded_at TIMESTAMP_NTZ DEFAULT CURRENT_TIMESTAMP()
--    ^^^^^^^^^ definition scip-sql . snowflake . ANALYTICS/RAW/EVENTS#LOADED_AT.
--              kind Field
--              display_name loaded_at
--              documentation
--              > ```sql
--              > loaded_at TIMESTAMP_NTZ DEFAULT CURRENT_TIMESTAMP()
--              > ```
--                                                      ⌃ enclosing_range_end scip-sql . snowflake . ANALYTICS/RAW/EVENTS#LOADED_AT.
  ) DATA_RETENTION_TIME_IN_DAYS = 1;
--                                ⌃ enclosing_range_end scip-sql . snowflake . ANALYTICS/RAW/EVENTS#
  
--⌄ enclosing_range_start scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#
  CREATE TABLE analytics.raw.customers (
--             ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/
--                       ^^^ reference scip-sql . snowflake . ANALYTICS/RAW/
--                           ^^^^^^^^^ definition scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#
--                                     kind Class
--                                     display_name customers
--                                     documentation
--                                     > ```sql
--                                     > TABLE ANALYTICS.RAW.customers
--                                     > ```
--    ⌄ enclosing_range_start scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#ID.
      id NUMBER PRIMARY KEY,
--    ^^ definition scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#ID.
--       kind Field
--       display_name id
--       documentation
--       > ```sql
--       > id NUMBER PRIMARY KEY
--       > ```
--                        ⌃ enclosing_range_end scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#ID.
--    ⌄ enclosing_range_start scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#`Display Name`.
      "Display Name" VARCHAR,
--    ^^^^^^^^^^^^^^ definition scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#`Display Name`.
--                   kind Field
--                   display_name Display Name
--                   documentation
--                   > ```sql
--                   > "Display Name" VARCHAR
--                   > ```
--                         ⌃ enclosing_range_end scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#`Display Name`.
--    ⌄ enclosing_range_start scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#REGION.
      region VARCHAR
--    ^^^^^^ definition scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#REGION.
--           kind Field
--           display_name region
--           documentation
--           > ```sql
--           > region VARCHAR
--           > ```
--                 ⌃ enclosing_range_end scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#REGION.
  ) CHANGE_TRACKING = TRUE;
--                       ⌃ enclosing_range_end scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#
  
--⌄ enclosing_range_start scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS_DEV#
  CREATE TABLE analytics.raw.customers_dev CLONE analytics.raw.customers;
--             ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/
--                       ^^^ reference scip-sql . snowflake . ANALYTICS/RAW/
--                           ^^^^^^^^^^^^^ definition scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS_DEV#
--                                         kind Class
--                                         display_name customers_dev
--                                         documentation
--                                         > ```sql
--                                         > TABLE ANALYTICS.RAW.customers_dev
--                                         > ```
--                                               ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/
--                                                         ^^^ reference scip-sql . snowflake . ANALYTICS/RAW/
--                                                             ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#
--                                                                     ⌃ enclosing_range_end scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS_DEV#
  
  CREATE STAGE analytics.raw.landing URL = 's3://bucket/events/' FILE_FORMAT = (TYPE = JSON);
  
  COPY INTO analytics.raw.events (payload)
--          ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/
--                    ^^^ reference scip-sql . snowflake . ANALYTICS/RAW/
--                        ^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/EVENTS#
--                                ^^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/EVENTS#PAYLOAD.
  FROM (SELECT $1 FROM @analytics.raw.landing/2024/)
--                     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition local 0
--                                                  kind Variable
--                                                  display_name @analytics.raw.landing/2024/
--                                                  documentation
--                                                  > ```sql
--                                                  > user variable @analytics.raw.landing/2024/
--                                                  > ```
  FILE_FORMAT = (TYPE = JSON) ON_ERROR = CONTINUE;
  
--⌄ enclosing_range_start scip-sql . snowflake . ANALYTICS/RAW/CUSTOMER_CHANGES#
  CREATE OR REPLACE STREAM analytics.raw.customer_changes ON TABLE analytics.raw.customers;
--                         ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/
--                                   ^^^ reference scip-sql . snowflake . ANALYTICS/RAW/
--                                       ^^^^^^^^^^^^^^^^ definition scip-sql . snowflake . ANALYTICS/RAW/CUSTOMER_CHANGES#
--                                                        kind Class
--                                                        display_name customer_changes
--                                                        documentation
--                                                        > ```sql
--                                                        > STREAM ANALYTICS.RAW.customer_changes
--                                                        > ```
--                                                                 ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/
--                                                                           ^^^ reference scip-sql . snowflake . ANALYTICS/RAW/
--                                                                               ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#
--                                                                                       ⌃ enclosing_range_end scip-sql . snowflake . ANALYTICS/RAW/CUSTOMER_CHANGES#
  
--⌄ enclosing_range_start scip-sql . snowflake . ANALYTICS/RAW/EVENTS_FLAT#
  CREATE OR REPLACE DYNAMIC TABLE analytics.raw.events_flat
--                                ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/
--                                          ^^^ reference scip-sql . snowflake . ANALYTICS/RAW/
--                                              ^^^^^^^^^^^ definition scip-sql . snowflake . ANALYTICS/RAW/EVENTS_FLAT#
--                                                          kind Class
--                                                          display_name events_flat
--                                                          documentation
--                                                          > ```sql
--                                                          > TABLE ANALYTICS.RAW.events_flat
--                                                          > ```
      TARGET_LAG = '5 minutes' WAREHOUSE = transform_wh
  AS
  SELECT e.event_id,
--       ^ reference local 1
--         ^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/EVENTS#EVENT_ID.
--         ^^^^^^^^ definition scip-sql . snowflake . ANALYTICS/RAW/EVENTS_FLAT#EVENT_ID.
--                  kind Field
--                  display_name event_id
--                  documentation
--                  > ```sql
--                  > event_id (column of ANALYTICS.RAW.events_flat)
--                  > ```
--                  relationship scip-sql . snowflake . ANALYTICS/RAW/EVENTS#EVENT_ID. reference
         e.payload:customer.id::NUMBER AS customer_id,
--       ^ reference local 1
--         ^^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/EVENTS#PAYLOAD.
--                                        ^^^^^^^^^^^ definition scip-sql . snowflake . ANALYTICS/RAW/EVENTS_FLAT#CUSTOMER_ID.
--                                                    kind Field
--                                                    display_name customer_id
--                                                    documentation
--                                                    > ```sql
--                                                    > customer_id (column of ANALYTICS.RAW.events_flat)
--                                                    > ```
--                                                    relationship scip-sql . snowflake . ANALYTICS/RAW/EVENTS#PAYLOAD. reference
         f.value:sku::STRING AS sku
--       ^ reference local 2
--                              ^^^ definition scip-sql . snowflake . ANALYTICS/RAW/EVENTS_FLAT#SKU.
--                                  kind Field
--                                  display_name sku
--                                  documentation
--                                  > ```sql
--                                  > sku (column of ANALYTICS.RAW.events_flat)
--                                  > ```
  FROM analytics.raw.events e,
--     ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/
--               ^^^ reference scip-sql . snowflake . ANALYTICS/RAW/
--                   ^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/EVENTS#
--                          ^ definition local 1
--                            kind Variable
--                            display_name e
--                            documentation
--                            > ```sql
--                            > e: analytics.raw.events
--                            > ```
       LATERAL FLATTEN(input => e.payload:items) f
--                              ^ reference local 1
--                                ^^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/EVENTS#PAYLOAD.
--                                               ^ definition local 2
--                                                 kind Variable
--                                                 display_name f
--                                                 documentation
--                                                 > ```sql
--                                                 > f: FLATTEN(...)
--                                                 > ```
  QUALIFY ROW_NUMBER() OVER (PARTITION BY e.event_id ORDER BY e.loaded_at DESC) = 1;
--                                        ^ reference local 1
--                                          ^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/EVENTS#EVENT_ID.
--                                                            ^ reference local 1
--                                                              ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/EVENTS#LOADED_AT.
--                                                                                ⌃ enclosing_range_end scip-sql . snowflake . ANALYTICS/RAW/EVENTS_FLAT#
  
