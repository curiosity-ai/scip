  -- Trino / Presto / Athena: catalog.schema.table, ROW types, lambdas, UNNEST WITH ORDINALITY.
--⌄ enclosing_range_start scip-sql . trino . hive/web/page_views#
  CREATE TABLE hive.web.page_views (
--             ^^^^ reference scip-sql . trino . hive/
--                  ^^^ reference scip-sql . trino . hive/web/
--                      ^^^^^^^^^^ definition scip-sql . trino . hive/web/page_views#
--                                 kind Class
--                                 display_name page_views
--                                 documentation
--                                 > ```sql
--                                 > TABLE hive.web.page_views
--                                 > ```
--                                 documentation
--                                 > Trino / Presto / Athena: catalog.schema.table, ROW types, lambdas, UNNEST WITH ORDINALITY.
--  ⌄ enclosing_range_start scip-sql . trino . hive/web/page_views#view_time.
    view_time TIMESTAMP,
--  ^^^^^^^^^ definition scip-sql . trino . hive/web/page_views#view_time.
--            kind Field
--            display_name view_time
--            documentation
--            > ```sql
--            > view_time TIMESTAMP
--            > ```
--                    ⌃ enclosing_range_end scip-sql . trino . hive/web/page_views#view_time.
--  ⌄ enclosing_range_start scip-sql . trino . hive/web/page_views#user_id.
    user_id BIGINT,
--  ^^^^^^^ definition scip-sql . trino . hive/web/page_views#user_id.
--          kind Field
--          display_name user_id
--          documentation
--          > ```sql
--          > user_id BIGINT
--          > ```
--               ⌃ enclosing_range_end scip-sql . trino . hive/web/page_views#user_id.
--  ⌄ enclosing_range_start scip-sql . trino . hive/web/page_views#page_url.
    page_url VARCHAR,
--  ^^^^^^^^ definition scip-sql . trino . hive/web/page_views#page_url.
--           kind Field
--           display_name page_url
--           documentation
--           > ```sql
--           > page_url VARCHAR
--           > ```
--                 ⌃ enclosing_range_end scip-sql . trino . hive/web/page_views#page_url.
--  ⌄ enclosing_range_start scip-sql . trino . hive/web/page_views#referrers.
    referrers ARRAY(VARCHAR),
--  ^^^^^^^^^ definition scip-sql . trino . hive/web/page_views#referrers.
--            kind Field
--            display_name referrers
--            documentation
--            > ```sql
--            > referrers ARRAY(VARCHAR)
--            > ```
--                         ⌃ enclosing_range_end scip-sql . trino . hive/web/page_views#referrers.
--  ⌄ enclosing_range_start scip-sql . trino . hive/web/page_views#geo.
    geo ROW(country VARCHAR, city VARCHAR)
--  ^^^ definition scip-sql . trino . hive/web/page_views#geo.
--      kind Field
--      display_name geo
--      documentation
--      > ```sql
--      > geo ROW(country VARCHAR, city VARCHAR)
--      > ```
--          ^^^^^^^ definition scip-sql . trino . hive/web/page_views#geo.country.
--                  kind Field
--                  display_name country
--                  documentation
--                  > ```sql
--                  > country VARCHAR
--                  > ```
--                           ^^^^ definition scip-sql . trino . hive/web/page_views#geo.city.
--                                kind Field
--                                display_name city
--                                documentation
--                                > ```sql
--                                > city VARCHAR
--                                > ```
--                                       ⌃ enclosing_range_end scip-sql . trino . hive/web/page_views#geo.
  )
  WITH (format = 'ORC', partitioned_by = ARRAY['view_time']);
--                                                         ⌃ enclosing_range_end scip-sql . trino . hive/web/page_views#
  
--⌄ enclosing_range_start scip-sql . trino . hive/web/top_pages#
  CREATE VIEW hive.web.top_pages AS
--            ^^^^ reference scip-sql . trino . hive/
--                 ^^^ reference scip-sql . trino . hive/web/
--                     ^^^^^^^^^ definition scip-sql . trino . hive/web/top_pages#
--                               kind Class
--                               display_name top_pages
--                               documentation
--                               > ```sql
--                               > VIEW hive.web.top_pages
--                               > ```
  SELECT page_url, approx_distinct(user_id) AS visitors
--       ^^^^^^^^ reference scip-sql . trino . hive/web/page_views#page_url.
--       ^^^^^^^^ definition scip-sql . trino . hive/web/top_pages#page_url.
--                kind Field
--                display_name page_url
--                documentation
--                > ```sql
--                > page_url (column of hive.web.top_pages)
--                > ```
--                relationship scip-sql . trino . hive/web/page_views#page_url. reference
--                                 ^^^^^^^ reference scip-sql . trino . hive/web/page_views#user_id.
--                                             ^^^^^^^^ definition scip-sql . trino . hive/web/top_pages#visitors.
--                                                      kind Field
--                                                      display_name visitors
--                                                      documentation
--                                                      > ```sql
--                                                      > visitors (column of hive.web.top_pages)
--                                                      > ```
  FROM hive.web.page_views
--     ^^^^ reference scip-sql . trino . hive/
--          ^^^ reference scip-sql . trino . hive/web/
--              ^^^^^^^^^^ reference scip-sql . trino . hive/web/page_views#
  GROUP BY page_url;
--         ^^^^^^^^ reference scip-sql . trino . hive/web/page_views#page_url.
--                ⌃ enclosing_range_end scip-sql . trino . hive/web/top_pages#
  
  SELECT v.user_id, r.ref, r.n, transform(v.referrers, x -> lower(x)) AS refs
--       ^ reference local 0
--         ^^^^^^^ reference scip-sql . trino . hive/web/page_views#user_id.
--                  ^ reference local 1
--                    ^^^ reference local 2
--                         ^ reference local 1
--                           ^ reference local 3
--                                        ^ reference local 0
--                                          ^^^^^^^^^ reference scip-sql . trino . hive/web/page_views#referrers.
--                                                     ^ definition local 4
--                                                       kind Parameter
--                                                       display_name x
--                                                       documentation
--                                                       > ```sql
--                                                       > lambda parameter x
--                                                       > ```
--                                                                ^ reference local 4
--                                                                       ^^^^ definition local 5
--                                                                            kind Variable
--                                                                            display_name refs
--                                                                            documentation
--                                                                            > ```sql
--                                                                            > column alias refs
--                                                                            > ```
  FROM hive.web.page_views AS v
--     ^^^^ reference scip-sql . trino . hive/
--          ^^^ reference scip-sql . trino . hive/web/
--              ^^^^^^^^^^ reference scip-sql . trino . hive/web/page_views#
--                            ^ definition local 0
--                              kind Variable
--                              display_name v
--                              documentation
--                              > ```sql
--                              > v: hive.web.page_views
--                              > ```
  CROSS JOIN UNNEST(v.referrers) WITH ORDINALITY AS r (ref, n)
--                  ^ reference local 0
--                    ^^^^^^^^^ reference scip-sql . trino . hive/web/page_views#referrers.
--                                                  ^ definition local 1
--                                                    kind Variable
--                                                    display_name r
--                                                    documentation
--                                                    > ```sql
--                                                    > r: UNNEST(...)
--                                                    > ```
--                                                     ^^^ definition local 2
--                                                         kind Variable
--                                                         display_name ref
--                                                         documentation
--                                                         > ```sql
--                                                         > column alias ref
--                                                         > ```
--                                                          ^ definition local 3
--                                                            kind Variable
--                                                            display_name n
--                                                            documentation
--                                                            > ```sql
--                                                            > column alias n
--                                                            > ```
  WHERE element_at(v.referrers, 1) IS NOT NULL
--                 ^ reference local 0
--                   ^^^^^^^^^ reference scip-sql . trino . hive/web/page_views#referrers.
    AND v.geo.country = 'NL';
--      ^ reference local 0
--        ^^^ reference scip-sql . trino . hive/web/page_views#geo.
--            ^^^^^^^ reference scip-sql . trino . hive/web/page_views#geo.country.
  
  INSERT INTO hive.web.page_views (view_time, user_id, page_url)
--            ^^^^ reference scip-sql . trino . hive/
--                 ^^^ reference scip-sql . trino . hive/web/
--                     ^^^^^^^^^^ reference scip-sql . trino . hive/web/page_views#
--                                 ^^^^^^^^^ reference scip-sql . trino . hive/web/page_views#view_time.
--                                            ^^^^^^^ reference scip-sql . trino . hive/web/page_views#user_id.
--                                                     ^^^^^^^^ reference scip-sql . trino . hive/web/page_views#page_url.
  SELECT from_iso8601_timestamp(ts), uid, url
--                              ^^ reference scip-sql . trino . tpch/tiny/raw_views#ts.
--                                        ^^^ reference scip-sql . trino . tpch/tiny/raw_views#url.
  FROM tpch.tiny.raw_views;
--     ^^^^ reference scip-sql . trino . tpch/
--          ^^^^ reference scip-sql . trino . tpch/tiny/
--               ^^^^^^^^^ reference scip-sql . trino . tpch/tiny/raw_views#
  
