  -- ClickHouse: identifiers are case-sensitive; engines, ON CLUSTER, ARRAY JOIN, FINAL, PREWHERE.
--⌄ enclosing_range_start scip-sql . clickhouse . analytics/
  CREATE DATABASE IF NOT EXISTS analytics ON CLUSTER main;
--                              ^^^^^^^^^ definition scip-sql . clickhouse . analytics/
--                                        kind Namespace
--                                        display_name analytics
--                                        documentation
--                                        > ```sql
--                                        > DATABASE analytics
--                                        > ```
--                                        documentation
--                                        > ClickHouse: identifiers are case-sensitive; engines, ON CLUSTER, ARRAY JOIN, FINAL, PREWHERE.
--                                                      ⌃ enclosing_range_end scip-sql . clickhouse . analytics/
  
--⌄ enclosing_range_start scip-sql . clickhouse . analytics/events#
  CREATE TABLE analytics.events ON CLUSTER main
--             ^^^^^^^^^ reference scip-sql . clickhouse . analytics/
--                       ^^^^^^ definition scip-sql . clickhouse . analytics/events#
--                              kind Class
--                              display_name events
--                              documentation
--                              > ```sql
--                              > TABLE analytics.events
--                              > ```
  (
--    ⌄ enclosing_range_start scip-sql . clickhouse . analytics/events#EventDate.
      EventDate Date,
--    ^^^^^^^^^ definition scip-sql . clickhouse . analytics/events#EventDate.
--              kind Field
--              display_name EventDate
--              documentation
--              > ```sql
--              > EventDate Date
--              > ```
--                 ⌃ enclosing_range_end scip-sql . clickhouse . analytics/events#EventDate.
--    ⌄ enclosing_range_start scip-sql . clickhouse . analytics/events#UserID.
      UserID UInt64,
--    ^^^^^^ definition scip-sql . clickhouse . analytics/events#UserID.
--           kind Field
--           display_name UserID
--           documentation
--           > ```sql
--           > UserID UInt64
--           > ```
--                ⌃ enclosing_range_end scip-sql . clickhouse . analytics/events#UserID.
--    ⌄ enclosing_range_start scip-sql . clickhouse . analytics/events#Tags.
      Tags Array(String),
--    ^^^^ definition scip-sql . clickhouse . analytics/events#Tags.
--         kind Field
--         display_name Tags
--         documentation
--         > ```sql
--         > Tags Array(String)
--         > ```
--                     ⌃ enclosing_range_end scip-sql . clickhouse . analytics/events#Tags.
--    ⌄ enclosing_range_start scip-sql . clickhouse . analytics/events#Url.
      Url String CODEC(ZSTD(3)),
--    ^^^ definition scip-sql . clickhouse . analytics/events#Url.
--        kind Field
--        display_name Url
--        documentation
--        > ```sql
--        > Url String CODEC(ZSTD(3))
--        > ```
--                            ⌃ enclosing_range_end scip-sql . clickhouse . analytics/events#Url.
--    ⌄ enclosing_range_start scip-sql . clickhouse . analytics/events#Duration.
      Duration Nullable(UInt32) DEFAULT 0
--    ^^^^^^^^ definition scip-sql . clickhouse . analytics/events#Duration.
--             kind Field
--             display_name Duration
--             documentation
--             > ```sql
--             > Duration Nullable(UInt32) DEFAULT 0
--             > ```
--                                      ⌃ enclosing_range_end scip-sql . clickhouse . analytics/events#Duration.
  )
  ENGINE = ReplicatedMergeTree('/clickhouse/tables/{shard}/events', '{replica}')
  PARTITION BY toYYYYMM(EventDate)
  ORDER BY (UserID, EventDate)
  SETTINGS index_granularity = 8192;
--                                ⌃ enclosing_range_end scip-sql . clickhouse . analytics/events#
  
--⌄ enclosing_range_start scip-sql . clickhouse . analytics/daily#
--                              ⌄ enclosing_range_start scip-sql . clickhouse . analytics/daily#EventDate.
--                                              ⌄ enclosing_range_start scip-sql . clickhouse . analytics/daily#Users.
  CREATE TABLE analytics.daily (EventDate Date, Users UInt64)
--             ^^^^^^^^^ reference scip-sql . clickhouse . analytics/
--                       ^^^^^ definition scip-sql . clickhouse . analytics/daily#
--                             kind Class
--                             display_name daily
--                             documentation
--                             > ```sql
--                             > TABLE analytics.daily
--                             > ```
--                              ^^^^^^^^^ definition scip-sql . clickhouse . analytics/daily#EventDate.
--                                        kind Field
--                                        display_name EventDate
--                                        documentation
--                                        > ```sql
--                                        > EventDate Date
--                                        > ```
--                                              ^^^^^ definition scip-sql . clickhouse . analytics/daily#Users.
--                                                    kind Field
--                                                    display_name Users
--                                                    documentation
--                                                    > ```sql
--                                                    > Users UInt64
--                                                    > ```
--                                           ⌃ enclosing_range_end scip-sql . clickhouse . analytics/daily#EventDate.
--                                                         ⌃ enclosing_range_end scip-sql . clickhouse . analytics/daily#Users.
  ENGINE = SummingMergeTree() ORDER BY EventDate;
--                                             ⌃ enclosing_range_end scip-sql . clickhouse . analytics/daily#
  
--⌄ enclosing_range_start scip-sql . clickhouse . analytics/daily_mv#
  CREATE MATERIALIZED VIEW analytics.daily_mv TO analytics.daily AS
--                         ^^^^^^^^^ reference scip-sql . clickhouse . analytics/
--                                   ^^^^^^^^ definition scip-sql . clickhouse . analytics/daily_mv#
--                                            kind Class
--                                            display_name daily_mv
--                                            documentation
--                                            > ```sql
--                                            > MATERIALIZED VIEW analytics.daily_mv
--                                            > ```
--                                               ^^^^^^^^^ reference scip-sql . clickhouse . analytics/
--                                                         ^^^^^ reference scip-sql . clickhouse . analytics/daily#
  SELECT EventDate, uniqExact(UserID) AS Users
--       ^^^^^^^^^ reference scip-sql . clickhouse . analytics/events#EventDate.
--       ^^^^^^^^^ definition scip-sql . clickhouse . analytics/daily_mv#EventDate.
--                 kind Field
--                 display_name EventDate
--                 documentation
--                 > ```sql
--                 > EventDate (column of analytics.daily_mv)
--                 > ```
--                 relationship scip-sql . clickhouse . analytics/events#EventDate. reference
--                            ^^^^^^ reference scip-sql . clickhouse . analytics/events#UserID.
--                                       ^^^^^ definition scip-sql . clickhouse . analytics/daily_mv#Users.
--                                             kind Field
--                                             display_name Users
--                                             documentation
--                                             > ```sql
--                                             > Users (column of analytics.daily_mv)
--                                             > ```
  FROM analytics.events
--     ^^^^^^^^^ reference scip-sql . clickhouse . analytics/
--               ^^^^^^ reference scip-sql . clickhouse . analytics/events#
  GROUP BY EventDate;
--         ^^^^^^^^^ reference scip-sql . clickhouse . analytics/events#EventDate.
--                 ⌃ enclosing_range_end scip-sql . clickhouse . analytics/daily_mv#
  
--⌄ enclosing_range_start scip-sql . clickhouse . analytics/users_dict#
--                                        ⌄ enclosing_range_start scip-sql . clickhouse . analytics/users_dict#UserID.
--                                                       ⌄ enclosing_range_start scip-sql . clickhouse . analytics/users_dict#Name.
  CREATE DICTIONARY analytics.users_dict (UserID UInt64, Name String)
--                  ^^^^^^^^^ reference scip-sql . clickhouse . analytics/
--                            ^^^^^^^^^^ definition scip-sql . clickhouse . analytics/users_dict#
--                                       kind Class
--                                       display_name users_dict
--                                       documentation
--                                       > ```sql
--                                       > DICTIONARY analytics.users_dict
--                                       > ```
--                                        ^^^^^^ definition scip-sql . clickhouse . analytics/users_dict#UserID.
--                                               kind Field
--                                               display_name UserID
--                                               documentation
--                                               > ```sql
--                                               > UserID UInt64
--                                               > ```
--                                                       ^^^^ definition scip-sql . clickhouse . analytics/users_dict#Name.
--                                                            kind Field
--                                                            display_name Name
--                                                            documentation
--                                                            > ```sql
--                                                            > Name String
--                                                            > ```
--                                                    ⌃ enclosing_range_end scip-sql . clickhouse . analytics/users_dict#UserID.
--                                                                 ⌃ enclosing_range_end scip-sql . clickhouse . analytics/users_dict#Name.
  PRIMARY KEY UserID
  SOURCE(CLICKHOUSE(TABLE 'users' DB 'analytics'))
  LAYOUT(HASHED())
  LIFETIME(300);
--            ⌃ enclosing_range_end scip-sql . clickhouse . analytics/users_dict#
  
  WITH 30 AS min_duration, toDate('2024-01-01') AS since
--           ^^^^^^^^^^^^ definition local 0
--                        kind Variable
--                        display_name min_duration
--                        documentation
--                        > ```sql
--                        > WITH ... AS min_duration
--                        > ```
--                                                 ^^^^^ definition local 1
--                                                       kind Variable
--                                                       display_name since
--                                                       documentation
--                                                       > ```sql
--                                                       > WITH ... AS since
--                                                       > ```
  SELECT e.UserID, tag, arrayMap(x -> lower(x), e.Tags) AS lowered
--       ^ reference local 2
--         ^^^^^^ reference scip-sql . clickhouse . analytics/events#UserID.
--                 ^^^ reference local 3
--                               ^ definition local 4
--                                 kind Parameter
--                                 display_name x
--                                 documentation
--                                 > ```sql
--                                 > lambda parameter x
--                                 > ```
--                                          ^ reference local 4
--                                              ^ reference local 2
--                                                ^^^^ reference scip-sql . clickhouse . analytics/events#Tags.
--                                                         ^^^^^^^ definition local 5
--                                                                 kind Variable
--                                                                 display_name lowered
--                                                                 documentation
--                                                                 > ```sql
--                                                                 > column alias lowered
--                                                                 > ```
  FROM analytics.events AS e FINAL
--     ^^^^^^^^^ reference scip-sql . clickhouse . analytics/
--               ^^^^^^ reference scip-sql . clickhouse . analytics/events#
--                         ^ definition local 2
--                           kind Variable
--                           display_name e
--                           documentation
--                           > ```sql
--                           > e: analytics.events
--                           > ```
  ARRAY JOIN e.Tags AS tag
--           ^ reference local 2
--             ^^^^ reference scip-sql . clickhouse . analytics/events#Tags.
--                     ^^^ definition local 3
--                         kind Variable
--                         display_name tag
--                         documentation
--                         > ```sql
--                         > column alias tag
--                         > ```
  PREWHERE e.EventDate >= since
--         ^ reference local 2
--           ^^^^^^^^^ reference scip-sql . clickhouse . analytics/events#EventDate.
--                        ^^^^^ reference local 1
  WHERE e.Duration > min_duration
--      ^ reference local 2
--        ^^^^^^^^ reference scip-sql . clickhouse . analytics/events#Duration.
--                   ^^^^^^^^^^^^ reference local 0
  LIMIT 3 BY e.UserID
--           ^ reference local 2
--             ^^^^^^ reference scip-sql . clickhouse . analytics/events#UserID.
  SETTINGS max_threads = 4;
  
  SELECT userid FROM analytics.events;
--       ^^^^^^ reference scip-sql . clickhouse . analytics/events#userid.
--                   ^^^^^^^^^ reference scip-sql . clickhouse . analytics/
--                             ^^^^^^ reference scip-sql . clickhouse . analytics/events#
  
