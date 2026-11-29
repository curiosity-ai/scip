  -- Ad-hoc SQLScript run against the container.
--⌄ enclosing_range_start scip-sql . hana . default/ORDERS_SYN#
  CREATE SYNONYM "ORDERS_SYN" FOR "acme.shop::Orders";
--               ^^^^^^^^^^^^ definition scip-sql . hana . default/ORDERS_SYN#
--                            kind TypeAlias
--                            display_name ORDERS_SYN
--                            documentation
--                            > ```sql
--                            > SYNONYM default.ORDERS_SYN FOR acme.shop::Orders
--                            > ```
--                            documentation
--                            > Ad-hoc SQLScript run against the container.
--                            relationship scip-sql . hana . default/`acme.shop::Orders`# reference
--                                ^^^^^^^^^^^^^^^^^^^ reference scip-sql . hana . default/`acme.shop::Orders`#
--                                                  ⌃ enclosing_range_end scip-sql . hana . default/ORDERS_SYN#
  
  DO (IN p_min DECIMAL(15, 2) => 100) BEGIN
--       ^^^^^ definition local 0
--             kind Parameter
--             display_name p_min
--             documentation
--             > ```sql
--             > IN p_min DECIMAL(15, 2)
--             > ```
--          ⌄ enclosing_range_start local 1
    DECLARE lv_count INTEGER;
--          ^^^^^^^^ definition local 1
--                   kind Variable
--                   display_name lv_count
--                   documentation
--                   > ```sql
--                   > DECLARE lv_count INTEGER
--                   > ```
--                         ⌃ enclosing_range_end local 1
    lt_rich = SELECT c."NAME", SUM(o."AMOUNT") AS "TOTAL"
--  ^^^^^^^ definition local 5
--          kind Variable
--          display_name lt_rich
--          documentation
--          > ```sql
--          > lt_rich = SELECT ...
--          > ```
--                   ^ reference local 3
--                     ^^^^^^ reference scip-sql . hana . default/`acme.shop::Customers`#NAME.
--                                 ^ reference local 2
--                                   ^^^^^^^^ reference scip-sql . hana . default/`acme.shop::Orders`#AMOUNT.
--                                                ^^^^^^^ definition local 4
--                                                        kind Variable
--                                                        display_name TOTAL
--                                                        documentation
--                                                        > ```sql
--                                                        > column alias TOTAL
--                                                        > ```
                FROM "ORDERS_SYN" AS o
--                   ^^^^^^^^^^^^ reference scip-sql . hana . default/ORDERS_SYN#
--                                   ^ definition local 2
--                                     kind Variable
--                                     display_name o
--                                     documentation
--                                     > ```sql
--                                     > o: ORDERS_SYN
--                                     > ```
                JOIN "acme.shop::Customers" AS c ON c."ID" = o."CUSTOMER_ID"
--                   ^^^^^^^^^^^^^^^^^^^^^^ reference scip-sql . hana . default/`acme.shop::Customers`#
--                                             ^ definition local 3
--                                               kind Variable
--                                               display_name c
--                                               documentation
--                                               > ```sql
--                                               > c: acme.shop::Customers
--                                               > ```
--                                                  ^ reference local 3
--                                                    ^^^^ reference scip-sql . hana . default/`acme.shop::Customers`#ID.
--                                                           ^ reference local 2
--                                                             ^^^^^^^^^^^^^ reference scip-sql . hana . default/`acme.shop::Orders`#CUSTOMER_ID.
               GROUP BY c."NAME"
--                      ^ reference local 3
--                        ^^^^^^ reference scip-sql . hana . default/`acme.shop::Customers`#NAME.
              HAVING SUM(o."AMOUNT") > :p_min;
--                       ^ reference local 2
--                         ^^^^^^^^ reference scip-sql . hana . default/`acme.shop::Orders`#AMOUNT.
--                                     ^^^^^^ reference local 0
    SELECT COUNT(*) INTO lv_count FROM :lt_rich;
--                       ^^^^^^^^ reference local 1
--                                     ^^^^^^^^ reference local 5
    SELECT "NAME", "TOTAL", "acme.shop::order_total"(1) AS "ONE" FROM :lt_rich WHERE "TOTAL" > 0;
--         ^^^^^^ reference scip-sql . hana . default/`acme.shop::Customers`#NAME.
--                 ^^^^^^^ reference local 4
--                          ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-sql . hana . default/`acme.shop::order_total`().
--                                                         ^^^^^ definition local 6
--                                                               kind Variable
--                                                               display_name ONE
--                                                               documentation
--                                                               > ```sql
--                                                               > column alias ONE
--                                                               > ```
--                                                                    ^^^^^^^^ reference local 5
--                                                                                   ^^^^^^^ reference local 4
    SELECT * FROM "acme.shop::orders_of"(1);
--                ^^^^^^^^^^^^^^^^^^^^^^ reference scip-sql . hana . default/`acme.shop::orders_of`().
    SELECT "CUSTOMER_ID", "AMOUNT_EUR" FROM "acme.shop::CV_SALES"(PLACEHOLDER."$$IP_MIN$$" => '10');
--         ^^^^^^^^^^^^^ reference scip-sql . hana . default/`acme.shop::CV_SALES`#CUSTOMER_ID.
--                        ^^^^^^^^^^^^ reference scip-sql . hana . default/`acme.shop::CV_SALES`#AMOUNT_EUR.
--                                          ^^^^^^^^^^^^^^^^^^^^^ reference scip-sql . hana . default/`acme.shop::CV_SALES`#
    SELECT CE_COLUMN_TABLE("acme.shop::Orders", ["ID", "AMOUNT"]) FROM DUMMY;
--                         ^^^^^^^^^^^^^^^^^^^ reference scip-sql . hana . default/`acme.shop::Orders`#
--                                               ^^^^ reference scip-sql . hana . default/`acme.shop::Orders`#ID.
--                                                     ^^^^^^^^ reference scip-sql . hana . default/`acme.shop::Orders`#AMOUNT.
  END;
  
  MERGE INTO "acme.shop::Customers" AS t
--           ^^^^^^^^^^^^^^^^^^^^^^ reference scip-sql . hana . default/`acme.shop::Customers`#
--                                     ^ definition local 7
--                                       kind Variable
--                                       display_name t
--                                       documentation
--                                       > ```sql
--                                       > t: acme.shop::Customers
--                                       > ```
    USING "acme.shop::OpenOrders" AS s ON t."NAME" = s."CUSTOMER"
--        ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-sql . hana . default/`acme.shop::OpenOrders`#
--                                   ^ definition local 8
--                                     kind Variable
--                                     display_name s
--                                     documentation
--                                     > ```sql
--                                     > s: acme.shop::OpenOrders
--                                     > ```
--                                        ^ reference local 7
--                                          ^^^^^^ reference scip-sql . hana . default/`acme.shop::Customers`#NAME.
--                                                   ^ reference local 8
--                                                     ^^^^^^^^^^ reference scip-sql . hana . default/`acme.shop::OpenOrders`#CUSTOMER.
    WHEN MATCHED THEN UPDATE SET t."COUNTRY" = 'DE';
--                               ^ reference local 7
--                                 ^^^^^^^^^ reference scip-sql . hana . default/`acme.shop::Customers`#COUNTRY.
  
  SET SCHEMA "REPORTING";
--           ^^^^^^^^^^^ reference scip-sql . hana . REPORTING/
  SELECT "NAME" FROM "acme.shop::Customers" WHERE "ID" IN (SELECT "CUSTOMER_ID" FROM "ORDERS_SYN");
--       ^^^^^^ reference scip-sql . hana . default/`acme.shop::Customers`#NAME.
--                   ^^^^^^^^^^^^^^^^^^^^^^ reference scip-sql . hana . default/`acme.shop::Customers`#
--                                                ^^^^ reference scip-sql . hana . default/`acme.shop::Customers`#ID.
--                                                                ^^^^^^^^^^^^^ reference scip-sql . hana . default/`acme.shop::Orders`#CUSTOMER_ID.
--                                                                                   ^^^^^^^^^^^^ reference scip-sql . hana . default/ORDERS_SYN#
  
