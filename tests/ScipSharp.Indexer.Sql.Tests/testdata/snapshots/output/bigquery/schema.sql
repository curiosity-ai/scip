  # BigQuery: `project.dataset.table` in one pair of backticks is a qualified name.
--⌄ enclosing_range_start scip-sql . bigquery . my-project/sales/
  CREATE SCHEMA IF NOT EXISTS `my-project.sales`;
--                            ^^^^^^^^^^^ reference scip-sql . bigquery . my-project/
--                                        ^^^^^^ definition scip-sql . bigquery . my-project/sales/
--                                               kind Namespace
--                                               display_name sales
--                                               documentation
--                                               > ```sql
--                                               > SCHEMA sales
--                                               > ```
--                                               documentation
--                                               > BigQuery: `project.dataset.table` in one pair of backticks is a qualified name.
--                                             ⌃ enclosing_range_end scip-sql . bigquery . my-project/sales/
  
--⌄ enclosing_range_start scip-sql . bigquery . my-project/sales/orders#
  CREATE TABLE `my-project.sales.orders` (
--             ^^^^^^^^^^^ reference scip-sql . bigquery . my-project/
--                         ^^^^^ reference scip-sql . bigquery . my-project/sales/
--                               ^^^^^^^ definition scip-sql . bigquery . my-project/sales/orders#
--                                       kind Class
--                                       display_name orders
--                                       documentation
--                                       > ```sql
--                                       > TABLE my-project.sales.orders
--                                       > ```
--  ⌄ enclosing_range_start scip-sql . bigquery . my-project/sales/orders#order_id.
    order_id INT64 NOT NULL,
--  ^^^^^^^^ definition scip-sql . bigquery . my-project/sales/orders#order_id.
--           kind Field
--           display_name order_id
--           documentation
--           > ```sql
--           > order_id INT64 NOT NULL
--           > ```
--                        ⌃ enclosing_range_end scip-sql . bigquery . my-project/sales/orders#order_id.
--  ⌄ enclosing_range_start scip-sql . bigquery . my-project/sales/orders#customer.
    customer STRUCT<id INT64, name STRING>,
--  ^^^^^^^^ definition scip-sql . bigquery . my-project/sales/orders#customer.
--           kind Field
--           display_name customer
--           documentation
--           > ```sql
--           > customer STRUCT<id INT64, name STRING>
--           > ```
--                  ^^ definition scip-sql . bigquery . my-project/sales/orders#customer.id.
--                     kind Field
--                     display_name id
--                     documentation
--                     > ```sql
--                     > id INT64
--                     > ```
--                            ^^^^ definition scip-sql . bigquery . my-project/sales/orders#customer.name.
--                                 kind Field
--                                 display_name name
--                                 documentation
--                                 > ```sql
--                                 > name STRING
--                                 > ```
--                                       ⌃ enclosing_range_end scip-sql . bigquery . my-project/sales/orders#customer.
--  ⌄ enclosing_range_start scip-sql . bigquery . my-project/sales/orders#items.
    items ARRAY<STRUCT<sku STRING, qty INT64>>,
--  ^^^^^ definition scip-sql . bigquery . my-project/sales/orders#items.
--        kind Field
--        display_name items
--        documentation
--        > ```sql
--        > items ARRAY<STRUCT<sku STRING, qty INT64>>
--        > ```
--                     ^^^ definition scip-sql . bigquery . my-project/sales/orders#items.sku.
--                         kind Field
--                         display_name sku
--                         documentation
--                         > ```sql
--                         > sku STRING
--                         > ```
--                                 ^^^ definition scip-sql . bigquery . my-project/sales/orders#items.qty.
--                                     kind Field
--                                     display_name qty
--                                     documentation
--                                     > ```sql
--                                     > qty INT64
--                                     > ```
--                                           ⌃ enclosing_range_end scip-sql . bigquery . my-project/sales/orders#items.
--  ⌄ enclosing_range_start scip-sql . bigquery . my-project/sales/orders#ordered_at.
    ordered_at TIMESTAMP
--  ^^^^^^^^^^ definition scip-sql . bigquery . my-project/sales/orders#ordered_at.
--             kind Field
--             display_name ordered_at
--             documentation
--             > ```sql
--             > ordered_at TIMESTAMP
--             > ```
--                     ⌃ enclosing_range_end scip-sql . bigquery . my-project/sales/orders#ordered_at.
  )
  PARTITION BY DATE(ordered_at)
  CLUSTER BY order_id
  OPTIONS (description = r"""Orders, one row per checkout""");
--                                                          ⌃ enclosing_range_end scip-sql . bigquery . my-project/sales/orders#
  
--⌄ enclosing_range_start scip-sql . bigquery . my-project/sales/order_lines#
  CREATE OR REPLACE VIEW `my-project.sales.order_lines` AS
--                       ^^^^^^^^^^^ reference scip-sql . bigquery . my-project/
--                                   ^^^^^ reference scip-sql . bigquery . my-project/sales/
--                                         ^^^^^^^^^^^^ definition scip-sql . bigquery . my-project/sales/order_lines#
--                                                      kind Class
--                                                      display_name order_lines
--                                                      documentation
--                                                      > ```sql
--                                                      > VIEW my-project.sales.order_lines
--                                                      > ```
  SELECT o.order_id, item.sku, item.qty, pos
--       ^ reference local 0
--         ^^^^^^^^ reference scip-sql . bigquery . my-project/sales/orders#order_id.
--         ^^^^^^^^ definition scip-sql . bigquery . my-project/sales/order_lines#order_id.
--                  kind Field
--                  display_name order_id
--                  documentation
--                  > ```sql
--                  > order_id (column of my-project.sales.order_lines)
--                  > ```
--                  relationship scip-sql . bigquery . my-project/sales/orders#order_id. reference
--                   ^^^^ reference local 1
--                        ^^^ reference scip-sql . bigquery . my-project/sales/orders#items.sku.
--                        ^^^ definition scip-sql . bigquery . my-project/sales/order_lines#sku.
--                            kind Field
--                            display_name sku
--                            documentation
--                            > ```sql
--                            > sku (column of my-project.sales.order_lines)
--                            > ```
--                            relationship scip-sql . bigquery . my-project/sales/orders#items.sku. reference
--                             ^^^^ reference local 1
--                                  ^^^ reference scip-sql . bigquery . my-project/sales/orders#items.qty.
--                                  ^^^ definition scip-sql . bigquery . my-project/sales/order_lines#qty.
--                                      kind Field
--                                      display_name qty
--                                      documentation
--                                      > ```sql
--                                      > qty (column of my-project.sales.order_lines)
--                                      > ```
--                                      relationship scip-sql . bigquery . my-project/sales/orders#items.qty. reference
--                                       ^^^ definition scip-sql . bigquery . my-project/sales/order_lines#pos.
--                                           kind Field
--                                           display_name pos
--                                           documentation
--                                           > ```sql
--                                           > pos (column of my-project.sales.order_lines)
--                                           > ```
  FROM `my-project.sales.orders` AS o, UNNEST(o.items) AS item WITH OFFSET AS pos
--     ^^^^^^^^^^^ reference scip-sql . bigquery . my-project/
--                 ^^^^^ reference scip-sql . bigquery . my-project/sales/
--                       ^^^^^^^ reference scip-sql . bigquery . my-project/sales/orders#
--                                  ^ definition local 0
--                                    kind Variable
--                                    display_name o
--                                    documentation
--                                    > ```sql
--                                    > o: my-project.sales.orders
--                                    > ```
--                                            ^ reference local 0
--                                              ^^^^^ reference scip-sql . bigquery . my-project/sales/orders#items.
--                                                        ^^^^ definition local 1
--                                                             kind Variable
--                                                             display_name item
--                                                             documentation
--                                                             > ```sql
--                                                             > item: UNNEST(...)
--                                                             > ```
  WHERE o.ordered_at > TIMESTAMP_SUB(CURRENT_TIMESTAMP(), INTERVAL 7 DAY);
--      ^ reference local 0
--        ^^^^^^^^^^ reference scip-sql . bigquery . my-project/sales/orders#ordered_at.
--                                                                      ⌃ enclosing_range_end scip-sql . bigquery . my-project/sales/order_lines#
  
--⌄ enclosing_range_start scip-sql . bigquery . default/js_total(`int64,float64`).
  CREATE TEMP FUNCTION js_total(qty INT64, price FLOAT64)
--                     ^^^^^^^^ definition scip-sql . bigquery . default/js_total(`int64,float64`).
--                              kind Function
--                              display_name js_total
--                              documentation
--                              > ```sql
--                              > FUNCTION default.js_total(qty INT64, price FLOAT64) RETURNS FLOAT64
--                              > ```
--                              ^^^ definition scip-sql . bigquery . default/js_total(`int64,float64`).(qty)
--                                  kind Parameter
--                                  display_name qty
--                                  documentation
--                                  > ```sql
--                                  > qty INT64
--                                  > ```
--                                         ^^^^^ definition scip-sql . bigquery . default/js_total(`int64,float64`).(price)
--                                               kind Parameter
--                                               display_name price
--                                               documentation
--                                               > ```sql
--                                               > price FLOAT64
--                                               > ```
  RETURNS FLOAT64
  LANGUAGE js AS r"""
    return qty * price;
  """;
--  ⌃ enclosing_range_end scip-sql . bigquery . default/js_total(`int64,float64`).
  
--⌄ enclosing_range_start scip-sql . bigquery . default/line_total(`int64,float64`).
  CREATE TEMP FUNCTION line_total(qty INT64, price FLOAT64) AS (qty * price);
--                     ^^^^^^^^^^ definition scip-sql . bigquery . default/line_total(`int64,float64`).
--                                kind Function
--                                display_name line_total
--                                documentation
--                                > ```sql
--                                > FUNCTION default.line_total(qty INT64, price FLOAT64)
--                                > ```
--                                ^^^ definition scip-sql . bigquery . default/line_total(`int64,float64`).(qty)
--                                    kind Parameter
--                                    display_name qty
--                                    documentation
--                                    > ```sql
--                                    > qty INT64
--                                    > ```
--                                           ^^^^^ definition scip-sql . bigquery . default/line_total(`int64,float64`).(price)
--                                                 kind Parameter
--                                                 display_name price
--                                                 documentation
--                                                 > ```sql
--                                                 > price FLOAT64
--                                                 > ```
--                                                              ^^^ reference scip-sql . bigquery . default/line_total(`int64,float64`).(qty)
--                                                                    ^^^^^ reference scip-sql . bigquery . default/line_total(`int64,float64`).(price)
--                                                                         ⌃ enclosing_range_end scip-sql . bigquery . default/line_total(`int64,float64`).
  
  SELECT * EXCEPT (items) REPLACE (UPPER(customer.name) AS customer)
  FROM my-project.sales.orders
--     ^^^^^^^^^^ reference scip-sql . bigquery . my-project/
--                ^^^^^ reference scip-sql . bigquery . my-project/sales/
--                      ^^^^^^ reference scip-sql . bigquery . my-project/sales/orders#
  QUALIFY ROW_NUMBER() OVER (PARTITION BY order_id ORDER BY ordered_at DESC) = 1;
--                                        ^^^^^^^^ reference scip-sql . bigquery . my-project/sales/orders#order_id.
--                                                          ^^^^^^^^^^ reference scip-sql . bigquery . my-project/sales/orders#ordered_at.
  
  -- Scripting: DECLARE, SET, loops and procedures.
--        ⌄ enclosing_range_start local 2
--                ⌄ enclosing_range_start local 3
  DECLARE cutoff, total INT64 DEFAULT 0;
--        ^^^^^^ definition local 2
--               kind Variable
--               display_name cutoff
--               documentation
--               > ```sql
--               > DECLARE cutoff INT64
--               > ```
--                ^^^^^ definition local 3
--                      kind Variable
--                      display_name total
--                      documentation
--                      > ```sql
--                      > DECLARE total INT64
--                      > ```
--                                    ⌃ enclosing_range_end local 2
--                                    ⌃ enclosing_range_end local 3
  SET cutoff = (SELECT MAX(order_id) FROM sales.orders);
--    ^^^^^^ reference local 2
--                         ^^^^^^^^ reference scip-sql . bigquery . my-project/sales/orders#order_id.
--                                        ^^^^^ reference scip-sql . bigquery . my-project/sales/
--                                              ^^^^^^ reference scip-sql . bigquery . my-project/sales/orders#
  
--⌄ enclosing_range_start scip-sql . bigquery . sales/count_lines(int64).
  CREATE OR REPLACE PROCEDURE sales.count_lines(IN min_qty INT64, OUT line_count INT64)
--                            ^^^^^ reference scip-sql . bigquery . my-project/sales/
--                                  ^^^^^^^^^^^ definition scip-sql . bigquery . sales/count_lines(int64).
--                                              kind Method
--                                              display_name count_lines
--                                              documentation
--                                              > ```sql
--                                              > PROCEDURE sales.count_lines(IN min_qty INT64, OUT line_count INT64)
--                                              > ```
--                                                 ^^^^^^^ definition scip-sql . bigquery . sales/count_lines(int64).(min_qty)
--                                                         kind Parameter
--                                                         display_name min_qty
--                                                         documentation
--                                                         > ```sql
--                                                         > IN min_qty INT64
--                                                         > ```
--                                                                    ^^^^^^^^^^ definition scip-sql . bigquery . sales/count_lines(int64).(line_count)
--                                                                               kind Parameter
--                                                                               display_name line_count
--                                                                               documentation
--                                                                               > ```sql
--                                                                               > OUT line_count INT64
--                                                                               > ```
  BEGIN
--          ⌄ enclosing_range_start local 4
    DECLARE n INT64 DEFAULT 0;
--          ^ definition local 4
--            kind Variable
--            display_name n
--            documentation
--            > ```sql
--            > DECLARE n INT64
--            > ```
--                          ⌃ enclosing_range_end local 4
    FOR line IN (SELECT qty FROM sales.order_lines WHERE qty >= min_qty) DO
--      ^^^^ definition local 5
--           kind Variable
--           display_name line
--           documentation
--           > ```sql
--           > FOR line IN ...
--           > ```
--                      ^^^ reference scip-sql . bigquery . my-project/sales/order_lines#qty.
--                               ^^^^^ reference scip-sql . bigquery . my-project/sales/
--                                     ^^^^^^^^^^^ reference scip-sql . bigquery . my-project/sales/order_lines#
--                                                       ^^^ reference scip-sql . bigquery . my-project/sales/order_lines#qty.
--                                                              ^^^^^^^ reference scip-sql . bigquery . sales/count_lines(int64).(min_qty)
      SET n = n + line.qty;
--        ^ reference local 4
--            ^ reference local 4
--                ^^^^ reference local 5
--                     ^^^ reference scip-sql . bigquery . my-project/sales/order_lines#qty.
    END FOR;
    SET line_count = n;
--      ^^^^^^^^^^ reference scip-sql . bigquery . sales/count_lines(int64).(line_count)
--                   ^ reference local 4
  END;
--  ⌃ enclosing_range_end scip-sql . bigquery . sales/count_lines(int64).
  
  CALL sales.count_lines(2, total);
--     ^^^^^ reference scip-sql . bigquery . my-project/sales/
--           ^^^^^^^^^^^ reference scip-sql . bigquery . sales/count_lines(int64).
--                          ^^^^^ reference local 3
  
