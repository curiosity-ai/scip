USE SCHEMA analytics.raw;

-- Snowflake Scripting inside $$ ... $$: DECLARE, LET, cursors, FOR loops, RETURN.
CREATE OR REPLACE PROCEDURE refresh_region(p_region VARCHAR)
RETURNS NUMBER
LANGUAGE SQL
EXECUTE AS CALLER
AS
$$
DECLARE
    total NUMBER DEFAULT 0;
    c1 CURSOR FOR SELECT id FROM customers WHERE region = ?;
BEGIN
    LET n NUMBER := 0;
    FOR rec IN c1 DO
        n := n + 1;
    END FOR;
    SELECT COUNT(*) INTO :total FROM customers WHERE region = :p_region;
    RETURN total + n;
END;
$$;

-- JavaScript bodies are not SQL: they are left alone.
CREATE OR REPLACE FUNCTION js_upper(s VARCHAR)
RETURNS VARCHAR
LANGUAGE JAVASCRIPT
AS $$ return S.toUpperCase(); $$;

CREATE OR REPLACE TASK refresh_task
    WAREHOUSE = transform_wh
    SCHEDULE = '60 MINUTE'
AS
    CALL refresh_region('EMEA');

SET min_id = 10;
SELECT c."Display Name", c.REGION
FROM IDENTIFIER('analytics.raw.customers') c
WHERE c.id > $min_id;

SELECT * EXCLUDE (region) FROM customers;
