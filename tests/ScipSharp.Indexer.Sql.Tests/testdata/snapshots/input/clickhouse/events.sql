-- ClickHouse: identifiers are case-sensitive; engines, ON CLUSTER, ARRAY JOIN, FINAL, PREWHERE.
CREATE DATABASE IF NOT EXISTS analytics ON CLUSTER main;

CREATE TABLE analytics.events ON CLUSTER main
(
    EventDate Date,
    UserID UInt64,
    Tags Array(String),
    Url String CODEC(ZSTD(3)),
    Duration Nullable(UInt32) DEFAULT 0
)
ENGINE = ReplicatedMergeTree('/clickhouse/tables/{shard}/events', '{replica}')
PARTITION BY toYYYYMM(EventDate)
ORDER BY (UserID, EventDate)
SETTINGS index_granularity = 8192;

CREATE TABLE analytics.daily (EventDate Date, Users UInt64)
ENGINE = SummingMergeTree() ORDER BY EventDate;

CREATE MATERIALIZED VIEW analytics.daily_mv TO analytics.daily AS
SELECT EventDate, uniqExact(UserID) AS Users
FROM analytics.events
GROUP BY EventDate;

CREATE DICTIONARY analytics.users_dict (UserID UInt64, Name String)
PRIMARY KEY UserID
SOURCE(CLICKHOUSE(TABLE 'users' DB 'analytics'))
LAYOUT(HASHED())
LIFETIME(300);

WITH 30 AS min_duration, toDate('2024-01-01') AS since
SELECT e.UserID, tag, arrayMap(x -> lower(x), e.Tags) AS lowered
FROM analytics.events AS e FINAL
ARRAY JOIN e.Tags AS tag
PREWHERE e.EventDate >= since
WHERE e.Duration > min_duration
LIMIT 3 BY e.UserID
SETTINGS max_threads = 4;

SELECT userid FROM analytics.events;
