-- Redshift: PostgreSQL syntax plus distribution, sort keys, column encodings and Spectrum.
CREATE TABLE public.sales (
    sale_id BIGINT IDENTITY(1, 1) ENCODE az64,
    customer_id INTEGER NOT NULL DISTKEY,
    sold_at TIMESTAMP ENCODE zstd,
    amount DECIMAL(12, 2),
    attrs SUPER
)
DISTSTYLE KEY
COMPOUND SORTKEY (sold_at, customer_id);

CREATE EXTERNAL SCHEMA spectrum
FROM DATA CATALOG DATABASE 'lake' IAM_ROLE 'arn:aws:iam::123456789012:role/spectrum';

CREATE EXTERNAL TABLE spectrum.clicks (
    customer_id INTEGER,
    url VARCHAR(2048)
)
STORED AS PARQUET
LOCATION 's3://bucket/clicks/';

COPY public.sales (customer_id, sold_at, amount)
FROM 's3://bucket/sales/'
IAM_ROLE 'arn:aws:iam::123456789012:role/load'
FORMAT AS CSV;

UNLOAD ('SELECT customer_id, amount FROM public.sales WHERE amount > 100')
TO 's3://bucket/big-sales/'
IAM_ROLE 'arn:aws:iam::123456789012:role/unload';

-- SUPER navigation with PartiQL.
SELECT s.sale_id, s.attrs.channel, tag
FROM public.sales AS s, s.attrs.tags AS tag
WHERE s.amount > 10;

CREATE OR REPLACE PROCEDURE public.top_customers(min_amount DECIMAL)
AS $$
DECLARE
    n INTEGER;
BEGIN
    SELECT INTO n COUNT(DISTINCT customer_id) FROM public.sales WHERE amount >= min_amount;
    RAISE INFO 'customers: %', n;
END;
$$ LANGUAGE plpgsql;

CREATE MATERIALIZED VIEW public.daily_sales
AUTO REFRESH YES
AS
SELECT DATE_TRUNC('day', s.sold_at) AS day, SUM(s.amount) AS total
FROM public.sales s
JOIN spectrum.clicks c ON c.customer_id = s.customer_id
GROUP BY 1;
