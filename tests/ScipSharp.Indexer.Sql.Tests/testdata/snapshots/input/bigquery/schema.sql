# BigQuery: `project.dataset.table` in one pair of backticks is a qualified name.
CREATE SCHEMA IF NOT EXISTS `my-project.sales`;

CREATE TABLE `my-project.sales.orders` (
  order_id INT64 NOT NULL,
  customer STRUCT<id INT64, name STRING>,
  items ARRAY<STRUCT<sku STRING, qty INT64>>,
  ordered_at TIMESTAMP
)
PARTITION BY DATE(ordered_at)
CLUSTER BY order_id
OPTIONS (description = r"""Orders, one row per checkout""");

CREATE OR REPLACE VIEW `my-project.sales.order_lines` AS
SELECT o.order_id, item.sku, item.qty, pos
FROM `my-project.sales.orders` AS o, UNNEST(o.items) AS item WITH OFFSET AS pos
WHERE o.ordered_at > TIMESTAMP_SUB(CURRENT_TIMESTAMP(), INTERVAL 7 DAY);

CREATE TEMP FUNCTION js_total(qty INT64, price FLOAT64)
RETURNS FLOAT64
LANGUAGE js AS r"""
  return qty * price;
""";

CREATE TEMP FUNCTION line_total(qty INT64, price FLOAT64) AS (qty * price);

SELECT * EXCEPT (items) REPLACE (UPPER(customer.name) AS customer)
FROM my-project.sales.orders
QUALIFY ROW_NUMBER() OVER (PARTITION BY order_id ORDER BY ordered_at DESC) = 1;

-- Scripting: DECLARE, SET, loops and procedures.
DECLARE cutoff, total INT64 DEFAULT 0;
SET cutoff = (SELECT MAX(order_id) FROM sales.orders);

CREATE OR REPLACE PROCEDURE sales.count_lines(IN min_qty INT64, OUT line_count INT64)
BEGIN
  DECLARE n INT64 DEFAULT 0;
  FOR line IN (SELECT qty FROM sales.order_lines WHERE qty >= min_qty) DO
    SET n = n + line.qty;
  END FOR;
  SET line_count = n;
END;

CALL sales.count_lines(2, total);
