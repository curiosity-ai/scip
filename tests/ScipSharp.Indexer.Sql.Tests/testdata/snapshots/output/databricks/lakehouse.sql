  -- Databricks notebook source
  -- Unity Catalog: catalog.schema.table names; Delta tables.
--⌄ enclosing_range_start scip-sql . databricks . main/
  CREATE CATALOG IF NOT EXISTS main;
--                             ^^^^ definition scip-sql . databricks . main/
--                                  kind Namespace
--                                  display_name main
--                                  documentation
--                                  > ```sql
--                                  > DATABASE main
--                                  > ```
--                                  documentation
--                                  > Databricks notebook source
--                                  > Unity Catalog: catalog.schema.table names; Delta tables.
--                                ⌃ enclosing_range_end scip-sql . databricks . main/
--⌄ enclosing_range_start scip-sql . databricks . main/bronze/
  CREATE SCHEMA IF NOT EXISTS main.bronze;
--                            ^^^^ reference scip-sql . databricks . main/
--                                 ^^^^^^ definition scip-sql . databricks . main/bronze/
--                                        kind Namespace
--                                        display_name bronze
--                                        documentation
--                                        > ```sql
--                                        > SCHEMA bronze
--                                        > ```
--                                      ⌃ enclosing_range_end scip-sql . databricks . main/bronze/
  USE CATALOG main;
--            ^^^^ reference scip-sql . databricks . main/
  
--⌄ enclosing_range_start scip-sql . databricks . main/bronze/events#
  CREATE TABLE IF NOT EXISTS main.bronze.events (
--                           ^^^^ reference scip-sql . databricks . main/
--                                ^^^^^^ reference scip-sql . databricks . main/bronze/
--                                       ^^^^^^ definition scip-sql . databricks . main/bronze/events#
--                                              kind Class
--                                              display_name events
--                                              documentation
--                                              > ```sql
--                                              > TABLE main.bronze.events
--                                              > ```
--  ⌄ enclosing_range_start scip-sql . databricks . main/bronze/events#event_id.
    event_id BIGINT GENERATED ALWAYS AS IDENTITY,
--  ^^^^^^^^ definition scip-sql . databricks . main/bronze/events#event_id.
--           kind Field
--           display_name event_id
--           documentation
--           > ```sql
--           > event_id BIGINT GENERATED ALWAYS AS IDENTITY
--           > ```
--                                             ⌃ enclosing_range_end scip-sql . databricks . main/bronze/events#event_id.
--  ⌄ enclosing_range_start scip-sql . databricks . main/bronze/events#user_id.
    user_id STRING COMMENT 'who',
--  ^^^^^^^ definition scip-sql . databricks . main/bronze/events#user_id.
--          kind Field
--          display_name user_id
--          documentation
--          > ```sql
--          > user_id STRING COMMENT 'who'
--          > ```
--          documentation
--          > who
--                             ⌃ enclosing_range_end scip-sql . databricks . main/bronze/events#user_id.
--  ⌄ enclosing_range_start scip-sql . databricks . main/bronze/events#tags.
    tags ARRAY<STRING>,
--  ^^^^ definition scip-sql . databricks . main/bronze/events#tags.
--       kind Field
--       display_name tags
--       documentation
--       > ```sql
--       > tags ARRAY<STRING>
--       > ```
--                   ⌃ enclosing_range_end scip-sql . databricks . main/bronze/events#tags.
--  ⌄ enclosing_range_start scip-sql . databricks . main/bronze/events#payload.
    payload STRING,
--  ^^^^^^^ definition scip-sql . databricks . main/bronze/events#payload.
--          kind Field
--          display_name payload
--          documentation
--          > ```sql
--          > payload STRING
--          > ```
--               ⌃ enclosing_range_end scip-sql . databricks . main/bronze/events#payload.
--  ⌄ enclosing_range_start scip-sql . databricks . main/bronze/events#event_date.
    event_date DATE
--  ^^^^^^^^^^ definition scip-sql . databricks . main/bronze/events#event_date.
--             kind Field
--             display_name event_date
--             documentation
--             > ```sql
--             > event_date DATE
--             > ```
--                ⌃ enclosing_range_end scip-sql . databricks . main/bronze/events#event_date.
  )
  USING DELTA
  PARTITIONED BY (event_date)
  CLUSTER BY (user_id)
  TBLPROPERTIES ('delta.enableChangeDataFeed' = 'true');
--                                                    ⌃ enclosing_range_end scip-sql . databricks . main/bronze/events#
  
  -- COMMAND ----------
  
--⌄ enclosing_range_start scip-sql . databricks . main/bronze/events_copy#
  CREATE OR REPLACE TABLE main.bronze.events_copy SHALLOW CLONE main.bronze.events;
--                        ^^^^ reference scip-sql . databricks . main/
--                             ^^^^^^ reference scip-sql . databricks . main/bronze/
--                                    ^^^^^^^^^^^ definition scip-sql . databricks . main/bronze/events_copy#
--                                                kind Class
--                                                display_name events_copy
--                                                documentation
--                                                > ```sql
--                                                > TABLE main.bronze.events_copy
--                                                > ```
--                                                              ^^^^ reference scip-sql . databricks . main/
--                                                                   ^^^^^^ reference scip-sql . databricks . main/bronze/
--                                                                          ^^^^^^ reference scip-sql . databricks . main/bronze/events#
--                                                                               ⌃ enclosing_range_end scip-sql . databricks . main/bronze/events_copy#
  
--⌄ enclosing_range_start scip-sql . databricks . main/bronze/user_tags#
  CREATE OR REPLACE VIEW main.bronze.user_tags AS
--                       ^^^^ reference scip-sql . databricks . main/
--                            ^^^^^^ reference scip-sql . databricks . main/bronze/
--                                   ^^^^^^^^^ definition scip-sql . databricks . main/bronze/user_tags#
--                                             kind Class
--                                             display_name user_tags
--                                             documentation
--                                             > ```sql
--                                             > VIEW main.bronze.user_tags
--                                             > ```
  SELECT e.user_id, tag, e.payload:device.os AS os
--       ^ reference local 0
--         ^^^^^^^ reference scip-sql . databricks . main/bronze/events#user_id.
--         ^^^^^^^ definition scip-sql . databricks . main/bronze/user_tags#user_id.
--                 kind Field
--                 display_name user_id
--                 documentation
--                 > ```sql
--                 > user_id (column of main.bronze.user_tags)
--                 > ```
--                 relationship scip-sql . databricks . main/bronze/events#user_id. reference
--                  ^^^ reference local 1
--                  ^^^ definition scip-sql . databricks . main/bronze/user_tags#tag.
--                      kind Field
--                      display_name tag
--                      documentation
--                      > ```sql
--                      > tag (column of main.bronze.user_tags)
--                      > ```
--                       ^ reference local 0
--                         ^^^^^^^ reference scip-sql . databricks . main/bronze/events#payload.
--                                              ^^ definition scip-sql . databricks . main/bronze/user_tags#os.
--                                                 kind Field
--                                                 display_name os
--                                                 documentation
--                                                 > ```sql
--                                                 > os (column of main.bronze.user_tags)
--                                                 > ```
--                                                 relationship scip-sql . databricks . main/bronze/events#payload. reference
  FROM main.bronze.events e
--     ^^^^ reference scip-sql . databricks . main/
--          ^^^^^^ reference scip-sql . databricks . main/bronze/
--                 ^^^^^^ reference scip-sql . databricks . main/bronze/events#
--                        ^ definition local 0
--                          kind Variable
--                          display_name e
--                          documentation
--                          > ```sql
--                          > e: main.bronze.events
--                          > ```
  LATERAL VIEW explode(e.tags) t AS tag
--                     ^ reference local 0
--                       ^^^^ reference scip-sql . databricks . main/bronze/events#tags.
--                             ^ definition local 2
--                               kind Variable
--                               display_name t
--                               documentation
--                               > ```sql
--                               > t: derived table
--                               > ```
--                                  ^^^ definition local 1
--                                      kind Variable
--                                      display_name tag
--                                      documentation
--                                      > ```sql
--                                      > column alias tag
--                                      > ```
  WHERE array_contains(transform(e.tags, x -> upper(x)), 'VIP');
--                               ^ reference local 0
--                                 ^^^^ reference scip-sql . databricks . main/bronze/events#tags.
--                                       ^ definition local 3
--                                         kind Parameter
--                                         display_name x
--                                         documentation
--                                         > ```sql
--                                         > lambda parameter x
--                                         > ```
--                                                  ^ reference local 3
--                                                            ⌃ enclosing_range_end scip-sql . databricks . main/bronze/user_tags#
  
  MERGE INTO main.bronze.events AS tgt
--           ^^^^ reference scip-sql . databricks . main/
--                ^^^^^^ reference scip-sql . databricks . main/bronze/
--                       ^^^^^^ reference scip-sql . databricks . main/bronze/events#
--                                 ^^^ definition local 4
--                                     kind Variable
--                                     display_name tgt
--                                     documentation
--                                     > ```sql
--                                     > tgt: main.bronze.events
--                                     > ```
  USING (SELECT * FROM main.bronze.events_copy VERSION AS OF 3) AS src
--                     ^^^^ reference scip-sql . databricks . main/
--                          ^^^^^^ reference scip-sql . databricks . main/bronze/
--                                 ^^^^^^^^^^^ reference scip-sql . databricks . main/bronze/events_copy#
--                                                                 ^^^ definition local 5
--                                                                     kind Variable
--                                                                     display_name src
--                                                                     documentation
--                                                                     > ```sql
--                                                                     > src: derived table
--                                                                     > ```
  ON tgt.event_id = src.event_id
--   ^^^ reference local 4
--       ^^^^^^^^ reference scip-sql . databricks . main/bronze/events#event_id.
--                  ^^^ reference local 5
--                      ^^^^^^^^ reference scip-sql . databricks . main/bronze/events#event_id.
  WHEN MATCHED THEN UPDATE SET tgt.payload = src.payload
--                             ^^^ reference local 4
--                                 ^^^^^^^ reference scip-sql . databricks . main/bronze/events#payload.
--                                           ^^^ reference local 5
--                                               ^^^^^^^ reference scip-sql . databricks . main/bronze/events#payload.
  WHEN NOT MATCHED THEN INSERT *;
  
  INSERT OVERWRITE main.bronze.events_copy
--                 ^^^^ reference scip-sql . databricks . main/
--                      ^^^^^^ reference scip-sql . databricks . main/bronze/
--                             ^^^^^^^^^^^ reference scip-sql . databricks . main/bronze/events_copy#
  SELECT * FROM main.bronze.events WHERE event_date >= current_date() - INTERVAL 7 DAYS;
--              ^^^^ reference scip-sql . databricks . main/
--                   ^^^^^^ reference scip-sql . databricks . main/bronze/
--                          ^^^^^^ reference scip-sql . databricks . main/bronze/events#
--                                       ^^^^^^^^^^ reference scip-sql . databricks . main/bronze/events#event_date.
  
--⌄ enclosing_range_start scip-sql . databricks . main/bronze/tag_count(`array<string>`).
  CREATE FUNCTION main.bronze.tag_count(tags ARRAY<STRING>) RETURNS INT
--                ^^^^ reference scip-sql . databricks . main/
--                     ^^^^^^ reference scip-sql . databricks . main/bronze/
--                            ^^^^^^^^^ definition scip-sql . databricks . main/bronze/tag_count(`array<string>`).
--                                      kind Function
--                                      display_name tag_count
--                                      documentation
--                                      > ```sql
--                                      > FUNCTION main.bronze.tag_count(tags ARRAY<STRING>) RETURNS INT
--                                      > ```
--                                      ^^^^ definition scip-sql . databricks . main/bronze/tag_count(`array<string>`).(tags)
--                                           kind Parameter
--                                           display_name tags
--                                           documentation
--                                           > ```sql
--                                           > tags ARRAY<STRING>
--                                           > ```
  RETURN size(filter(tags, t -> t <> ''));
--                   ^^^^ reference scip-sql . databricks . main/bronze/tag_count(`array<string>`).(tags)
--                         ^ definition local 6
--                           kind Parameter
--                           display_name t
--                           documentation
--                           > ```sql
--                           > lambda parameter t
--                           > ```
--                              ^ reference local 6
--                                      ⌃ enclosing_range_end scip-sql . databricks . main/bronze/tag_count(`array<string>`).
  
  SELECT user_id, main.bronze.tag_count(tags) AS n
--       ^^^^^^^ reference scip-sql . databricks . main/bronze/events#user_id.
--                ^^^^ reference scip-sql . databricks . main/
--                     ^^^^^^ reference scip-sql . databricks . main/bronze/
--                            ^^^^^^^^^ reference scip-sql . databricks . main/bronze/tag_count(`array<string>`).
--                                      ^^^^ reference scip-sql . databricks . main/bronze/events#tags.
--                                               ^ definition local 7
--                                                 kind Variable
--                                                 display_name n
--                                                 documentation
--                                                 > ```sql
--                                                 > column alias n
--                                                 > ```
  FROM main.bronze.events
--     ^^^^ reference scip-sql . databricks . main/
--          ^^^^^^ reference scip-sql . databricks . main/bronze/
--                 ^^^^^^ reference scip-sql . databricks . main/bronze/events#
  DISTRIBUTE BY user_id SORT BY n;
--              ^^^^^^^ reference scip-sql . databricks . main/bronze/events#user_id.
--                              ^ reference local 7
  
