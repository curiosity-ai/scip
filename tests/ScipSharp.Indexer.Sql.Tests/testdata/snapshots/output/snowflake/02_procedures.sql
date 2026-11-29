  USE SCHEMA analytics.raw;
--           ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/
--                     ^^^ reference scip-sql . snowflake . ANALYTICS/RAW/
  
  -- Snowflake Scripting inside $$ ... $$: DECLARE, LET, cursors, FOR loops, RETURN.
--⌄ enclosing_range_start scip-sql . snowflake . ANALYTICS/RAW/REFRESH_REGION(`p_region varchar`).
  CREATE OR REPLACE PROCEDURE refresh_region(p_region VARCHAR)
--                            ^^^^^^^^^^^^^^ definition scip-sql . snowflake . ANALYTICS/RAW/REFRESH_REGION(`p_region varchar`).
--                                           kind Method
--                                           display_name refresh_region
--                                           documentation
--                                           > ```sql
--                                           > PROCEDURE ANALYTICS.RAW.refresh_region(p_region VARCHAR) RETURNS NUMBER
--                                           > ```
--                                           documentation
--                                           > Snowflake Scripting inside $$ ... $$: DECLARE, LET, cursors, FOR loops, RETURN.
  RETURNS NUMBER
  LANGUAGE SQL
  EXECUTE AS CALLER
  AS
  $$
  DECLARE
--    ⌄ enclosing_range_start local 0
      total NUMBER DEFAULT 0;
--    ^^^^^ definition local 0
--          kind Variable
--          display_name total
--          documentation
--          > ```sql
--          > DECLARE total NUMBER
--          > ```
--                         ⌃ enclosing_range_end local 0
--    ⌄ enclosing_range_start local 1
      c1 CURSOR FOR SELECT id FROM customers WHERE region = ?;
--    ^^ definition local 1
--       kind Variable
--       display_name c1
--       documentation
--       > ```sql
--       > DECLARE c1 cursor
--       > ```
--                         ^^ reference scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#ID.
--                                 ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#
--                                                 ^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#REGION.
--                                                          ⌃ enclosing_range_end local 1
  BEGIN
--        ⌄ enclosing_range_start local 2
      LET n NUMBER := 0;
--        ^ definition local 2
--          kind Variable
--          display_name n
--          documentation
--          > ```sql
--          > DECLARE n NUMBER
--          > ```
--                    ⌃ enclosing_range_end local 2
      FOR rec IN c1 DO
--        ^^^ definition local 3
--            kind Variable
--            display_name rec
--            documentation
--            > ```sql
--            > FOR rec IN ...
--            > ```
--               ^^ reference local 1
          n := n + 1;
--        ^ reference local 2
--             ^ reference local 2
      END FOR;
      SELECT COUNT(*) INTO :total FROM customers WHERE region = :p_region;
--                         ^^^^^^ reference local 0
--                                     ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#
--                                                     ^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#REGION.
      RETURN total + n;
--           ^^^^^ reference local 0
--                   ^ reference local 2
  END;
  $$;
-- ⌃ enclosing_range_end scip-sql . snowflake . ANALYTICS/RAW/REFRESH_REGION(`p_region varchar`).
  
  -- JavaScript bodies are not SQL: they are left alone.
--⌄ enclosing_range_start scip-sql . snowflake . ANALYTICS/RAW/JS_UPPER(`s varchar`).
  CREATE OR REPLACE FUNCTION js_upper(s VARCHAR)
--                           ^^^^^^^^ definition scip-sql . snowflake . ANALYTICS/RAW/JS_UPPER(`s varchar`).
--                                    kind Function
--                                    display_name js_upper
--                                    documentation
--                                    > ```sql
--                                    > FUNCTION ANALYTICS.RAW.js_upper(s VARCHAR) RETURNS VARCHAR
--                                    > ```
--                                    documentation
--                                    > JavaScript bodies are not SQL: they are left alone.
  RETURNS VARCHAR
  LANGUAGE JAVASCRIPT
  AS $$ return S.toUpperCase(); $$;
--                               ⌃ enclosing_range_end scip-sql . snowflake . ANALYTICS/RAW/JS_UPPER(`s varchar`).
  
  CREATE OR REPLACE TASK refresh_task
      WAREHOUSE = transform_wh
      SCHEDULE = '60 MINUTE'
  AS
      CALL refresh_region('EMEA');
--         ^^^^^^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/REFRESH_REGION(`p_region varchar`).
  
  SET min_id = 10;
  SELECT c."Display Name", c.REGION
--       ^ reference local 4
--         ^^^^^^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#`Display Name`.
--                         ^ reference local 4
--                           ^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#REGION.
  FROM IDENTIFIER('analytics.raw.customers') c
--                ^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/
--                ^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/
--                ^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#
--                                           ^ definition local 4
--                                             kind Variable
--                                             display_name c
--                                             documentation
--                                             > ```sql
--                                             > c: analytics.raw.customers
--                                             > ```
  WHERE c.id > $min_id;
--      ^ reference local 4
--        ^^ reference scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#ID.
  
  SELECT * EXCLUDE (region) FROM customers;
--                               ^^^^^^^^^ reference scip-sql . snowflake . ANALYTICS/RAW/CUSTOMERS#
  
