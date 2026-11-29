-- Trino / Presto / Athena: catalog.schema.table, ROW types, lambdas, UNNEST WITH ORDINALITY.
CREATE TABLE hive.web.page_views (
  view_time TIMESTAMP,
  user_id BIGINT,
  page_url VARCHAR,
  referrers ARRAY(VARCHAR),
  geo ROW(country VARCHAR, city VARCHAR)
)
WITH (format = 'ORC', partitioned_by = ARRAY['view_time']);

CREATE VIEW hive.web.top_pages AS
SELECT page_url, approx_distinct(user_id) AS visitors
FROM hive.web.page_views
GROUP BY page_url;

SELECT v.user_id, r.ref, r.n, transform(v.referrers, x -> lower(x)) AS refs
FROM hive.web.page_views AS v
CROSS JOIN UNNEST(v.referrers) WITH ORDINALITY AS r (ref, n)
WHERE element_at(v.referrers, 1) IS NOT NULL
  AND v.geo.country = 'NL';

INSERT INTO hive.web.page_views (view_time, user_id, page_url)
SELECT from_iso8601_timestamp(ts), uid, url
FROM tpch.tiny.raw_views;
