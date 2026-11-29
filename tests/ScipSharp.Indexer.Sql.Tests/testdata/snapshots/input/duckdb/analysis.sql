-- DuckDB: table functions over files, FROM-first queries, macros, EXCLUDE/REPLACE, PIVOT.
INSTALL httpfs;
LOAD httpfs;
ATTACH 'warehouse.duckdb' AS wh (READ_ONLY);

CREATE TABLE trips AS
SELECT * FROM read_csv('trips.csv', header = true);

CREATE TABLE zones (zone_id INTEGER PRIMARY KEY, borough VARCHAR, zone VARCHAR);

CREATE MACRO fare_per_mile(fare, miles) AS fare / nullif(miles, 0);

CREATE MACRO trips_in(b) AS TABLE
SELECT t.* FROM trips t JOIN zones z ON z.zone_id = t.pickup_zone WHERE z.borough = b;

FROM trips WHERE fare > 10 LIMIT 5;

FROM zones SELECT borough, count(*) AS n GROUP BY ALL ORDER BY ALL;

SELECT * EXCLUDE (borough) REPLACE (upper(zone) AS zone) FROM zones;

SELECT zone_id, list_transform([1, 2, 3], x -> x + zone_id) AS shifted FROM zones;

PIVOT zones ON borough USING count(*);

COPY (SELECT * FROM zones) TO 'zones.parquet' (FORMAT parquet);
