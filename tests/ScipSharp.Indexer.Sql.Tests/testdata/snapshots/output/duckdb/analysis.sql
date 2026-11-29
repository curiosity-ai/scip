  -- DuckDB: table functions over files, FROM-first queries, macros, EXCLUDE/REPLACE, PIVOT.
  INSTALL httpfs;
  LOAD httpfs;
  ATTACH 'warehouse.duckdb' AS wh (READ_ONLY);
  
--⌄ enclosing_range_start scip-sql . duckdb . main/trips#
  CREATE TABLE trips AS
--             ^^^^^ definition scip-sql . duckdb . main/trips#
--                   kind Class
--                   display_name trips
--                   documentation
--                   > ```sql
--                   > TABLE main.trips
--                   > ```
  SELECT * FROM read_csv('trips.csv', header = true);
--                                                 ⌃ enclosing_range_end scip-sql . duckdb . main/trips#
  
--⌄ enclosing_range_start scip-sql . duckdb . main/zones#
--                    ⌄ enclosing_range_start scip-sql . duckdb . main/zones#zone_id.
--                                                 ⌄ enclosing_range_start scip-sql . duckdb . main/zones#borough.
--                                                                  ⌄ enclosing_range_start scip-sql . duckdb . main/zones#zone.
  CREATE TABLE zones (zone_id INTEGER PRIMARY KEY, borough VARCHAR, zone VARCHAR);
--             ^^^^^ definition scip-sql . duckdb . main/zones#
--                   kind Class
--                   display_name zones
--                   documentation
--                   > ```sql
--                   > TABLE main.zones
--                   > ```
--                    ^^^^^^^ definition scip-sql . duckdb . main/zones#zone_id.
--                            kind Field
--                            display_name zone_id
--                            documentation
--                            > ```sql
--                            > zone_id INTEGER PRIMARY KEY
--                            > ```
--                                                 ^^^^^^^ definition scip-sql . duckdb . main/zones#borough.
--                                                         kind Field
--                                                         display_name borough
--                                                         documentation
--                                                         > ```sql
--                                                         > borough VARCHAR
--                                                         > ```
--                                                                  ^^^^ definition scip-sql . duckdb . main/zones#zone.
--                                                                       kind Field
--                                                                       display_name zone
--                                                                       documentation
--                                                                       > ```sql
--                                                                       > zone VARCHAR
--                                                                       > ```
--                                              ⌃ enclosing_range_end scip-sql . duckdb . main/zones#zone_id.
--                                                               ⌃ enclosing_range_end scip-sql . duckdb . main/zones#borough.
--                                                                             ⌃ enclosing_range_end scip-sql . duckdb . main/zones#zone.
--                                                                              ⌃ enclosing_range_end scip-sql . duckdb . main/zones#
  
--⌄ enclosing_range_start scip-sql . duckdb . main/fare_per_mile().
  CREATE MACRO fare_per_mile(fare, miles) AS fare / nullif(miles, 0);
--             ^^^^^^^^^^^^^ definition scip-sql . duckdb . main/fare_per_mile().
--                           kind Function
--                           display_name fare_per_mile
--                           documentation
--                           > ```sql
--                           > FUNCTION main.fare_per_mile(IN fare, IN miles)
--                           > ```
--                           ^^^^ definition scip-sql . duckdb . main/fare_per_mile().(fare)
--                                kind Parameter
--                                display_name fare
--                                documentation
--                                > ```sql
--                                > IN fare
--                                > ```
--                                 ^^^^^ definition scip-sql . duckdb . main/fare_per_mile().(miles)
--                                       kind Parameter
--                                       display_name miles
--                                       documentation
--                                       > ```sql
--                                       > IN miles
--                                       > ```
--                                           ^^^^ reference scip-sql . duckdb . main/fare_per_mile().(fare)
--                                                         ^^^^^ reference scip-sql . duckdb . main/fare_per_mile().(miles)
--                                                                 ⌃ enclosing_range_end scip-sql . duckdb . main/fare_per_mile().
  
--⌄ enclosing_range_start scip-sql . duckdb . main/trips_in().
  CREATE MACRO trips_in(b) AS TABLE
--             ^^^^^^^^ definition scip-sql . duckdb . main/trips_in().
--                      kind Function
--                      display_name trips_in
--                      documentation
--                      > ```sql
--                      > FUNCTION main.trips_in(IN b)
--                      > ```
--                      ^ definition scip-sql . duckdb . main/trips_in().(b)
--                        kind Parameter
--                        display_name b
--                        documentation
--                        > ```sql
--                        > IN b
--                        > ```
  SELECT t.* FROM trips t JOIN zones z ON z.zone_id = t.pickup_zone WHERE z.borough = b;
--       ^ reference local 0
--                ^^^^^ reference scip-sql . duckdb . main/trips#
--                      ^ definition local 0
--                        kind Variable
--                        display_name t
--                        documentation
--                        > ```sql
--                        > t: trips
--                        > ```
--                             ^^^^^ reference scip-sql . duckdb . main/zones#
--                                   ^ definition local 1
--                                     kind Variable
--                                     display_name z
--                                     documentation
--                                     > ```sql
--                                     > z: zones
--                                     > ```
--                                        ^ reference local 1
--                                          ^^^^^^^ reference scip-sql . duckdb . main/zones#zone_id.
--                                                    ^ reference local 0
--                                                      ^^^^^^^^^^^ reference scip-sql . duckdb . main/trips#pickup_zone.
--                                                                        ^ reference local 1
--                                                                          ^^^^^^^ reference scip-sql . duckdb . main/zones#borough.
--                                                                                    ^ reference scip-sql . duckdb . main/trips_in().(b)
--                                                                                    ⌃ enclosing_range_end scip-sql . duckdb . main/trips_in().
  
  FROM trips WHERE fare > 10 LIMIT 5;
--     ^^^^^ reference scip-sql . duckdb . main/trips#
--                 ^^^^ reference scip-sql . duckdb . main/trips#fare.
  
  FROM zones SELECT borough, count(*) AS n GROUP BY ALL ORDER BY ALL;
--     ^^^^^ reference scip-sql . duckdb . main/zones#
--                  ^^^^^^^ reference scip-sql . duckdb . main/zones#borough.
--                                       ^ definition local 2
--                                         kind Variable
--                                         display_name n
--                                         documentation
--                                         > ```sql
--                                         > column alias n
--                                         > ```
  
  SELECT * EXCLUDE (borough) REPLACE (upper(zone) AS zone) FROM zones;
--                                                              ^^^^^ reference scip-sql . duckdb . main/zones#
  
  SELECT zone_id, list_transform([1, 2, 3], x -> x + zone_id) AS shifted FROM zones;
--       ^^^^^^^ reference scip-sql . duckdb . main/zones#zone_id.
--                                          ^ definition local 3
--                                            kind Parameter
--                                            display_name x
--                                            documentation
--                                            > ```sql
--                                            > lambda parameter x
--                                            > ```
--                                               ^ reference local 3
--                                                   ^^^^^^^ reference scip-sql . duckdb . main/zones#zone_id.
--                                                               ^^^^^^^ definition local 4
--                                                                       kind Variable
--                                                                       display_name shifted
--                                                                       documentation
--                                                                       > ```sql
--                                                                       > column alias shifted
--                                                                       > ```
--                                                                            ^^^^^ reference scip-sql . duckdb . main/zones#
  
  PIVOT zones ON borough USING count(*);
--      ^^^^^ reference scip-sql . duckdb . main/zones#
--               ^^^^^^^ reference scip-sql . duckdb . main/zones#borough.
  
  COPY (SELECT * FROM zones) TO 'zones.parquet' (FORMAT parquet);
--                    ^^^^^ reference scip-sql . duckdb . main/zones#
  
