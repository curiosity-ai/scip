-- Ad-hoc SQLScript run against the container.
CREATE SYNONYM "ORDERS_SYN" FOR "acme.shop::Orders";

DO (IN p_min DECIMAL(15, 2) => 100) BEGIN
  DECLARE lv_count INTEGER;
  lt_rich = SELECT c."NAME", SUM(o."AMOUNT") AS "TOTAL"
              FROM "ORDERS_SYN" AS o
              JOIN "acme.shop::Customers" AS c ON c."ID" = o."CUSTOMER_ID"
             GROUP BY c."NAME"
            HAVING SUM(o."AMOUNT") > :p_min;
  SELECT COUNT(*) INTO lv_count FROM :lt_rich;
  SELECT "NAME", "TOTAL", "acme.shop::order_total"(1) AS "ONE" FROM :lt_rich WHERE "TOTAL" > 0;
  SELECT * FROM "acme.shop::orders_of"(1);
  SELECT "CUSTOMER_ID", "AMOUNT_EUR" FROM "acme.shop::CV_SALES"(PLACEHOLDER."$$IP_MIN$$" => '10');
  SELECT CE_COLUMN_TABLE("acme.shop::Orders", ["ID", "AMOUNT"]) FROM DUMMY;
END;

MERGE INTO "acme.shop::Customers" AS t
  USING "acme.shop::OpenOrders" AS s ON t."NAME" = s."CUSTOMER"
  WHEN MATCHED THEN UPDATE SET t."COUNTRY" = 'DE';

SET SCHEMA "REPORTING";
SELECT "NAME" FROM "acme.shop::Customers" WHERE "ID" IN (SELECT "CUSTOMER_ID" FROM "ORDERS_SYN");
