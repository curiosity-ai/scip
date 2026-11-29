  -- Redshift: PostgreSQL syntax plus distribution, sort keys, column encodings and Spectrum.
--⌄ enclosing_range_start scip-sql . redshift . public/sales#
  CREATE TABLE public.sales (
--             ^^^^^^ reference scip-sql . redshift . public/
--                    ^^^^^ definition scip-sql . redshift . public/sales#
--                          kind Class
--                          display_name sales
--                          documentation
--                          > ```sql
--                          > TABLE public.sales
--                          > ```
--                          documentation
--                          > Redshift: PostgreSQL syntax plus distribution, sort keys, column encodings and Spectrum.
--    ⌄ enclosing_range_start scip-sql . redshift . public/sales#sale_id.
      sale_id BIGINT IDENTITY(1, 1) ENCODE az64,
--    ^^^^^^^ definition scip-sql . redshift . public/sales#sale_id.
--            kind Field
--            display_name sale_id
--            documentation
--            > ```sql
--            > sale_id BIGINT IDENTITY(1, 1) ENCODE az64
--            > ```
--                                            ⌃ enclosing_range_end scip-sql . redshift . public/sales#sale_id.
--    ⌄ enclosing_range_start scip-sql . redshift . public/sales#customer_id.
      customer_id INTEGER NOT NULL DISTKEY,
--    ^^^^^^^^^^^ definition scip-sql . redshift . public/sales#customer_id.
--                kind Field
--                display_name customer_id
--                documentation
--                > ```sql
--                > customer_id INTEGER NOT NULL DISTKEY
--                > ```
--                                       ⌃ enclosing_range_end scip-sql . redshift . public/sales#customer_id.
--    ⌄ enclosing_range_start scip-sql . redshift . public/sales#sold_at.
      sold_at TIMESTAMP ENCODE zstd,
--    ^^^^^^^ definition scip-sql . redshift . public/sales#sold_at.
--            kind Field
--            display_name sold_at
--            documentation
--            > ```sql
--            > sold_at TIMESTAMP ENCODE zstd
--            > ```
--                                ⌃ enclosing_range_end scip-sql . redshift . public/sales#sold_at.
--    ⌄ enclosing_range_start scip-sql . redshift . public/sales#amount.
      amount DECIMAL(12, 2),
--    ^^^^^^ definition scip-sql . redshift . public/sales#amount.
--           kind Field
--           display_name amount
--           documentation
--           > ```sql
--           > amount DECIMAL(12, 2)
--           > ```
--                        ⌃ enclosing_range_end scip-sql . redshift . public/sales#amount.
--    ⌄ enclosing_range_start scip-sql . redshift . public/sales#attrs.
      attrs SUPER
--    ^^^^^ definition scip-sql . redshift . public/sales#attrs.
--          kind Field
--          display_name attrs
--          documentation
--          > ```sql
--          > attrs SUPER
--          > ```
--              ⌃ enclosing_range_end scip-sql . redshift . public/sales#attrs.
  )
  DISTSTYLE KEY
  COMPOUND SORTKEY (sold_at, customer_id);
--                                      ⌃ enclosing_range_end scip-sql . redshift . public/sales#
  
--⌄ enclosing_range_start scip-sql . redshift . spectrum/
  CREATE EXTERNAL SCHEMA spectrum
--                       ^^^^^^^^ definition scip-sql . redshift . spectrum/
--                                kind Namespace
--                                display_name spectrum
--                                documentation
--                                > ```sql
--                                > SCHEMA spectrum
--                                > ```
  FROM DATA CATALOG DATABASE 'lake' IAM_ROLE 'arn:aws:iam::123456789012:role/spectrum';
--                                                                                   ⌃ enclosing_range_end scip-sql . redshift . spectrum/
  
--⌄ enclosing_range_start scip-sql . redshift . spectrum/clicks#
  CREATE EXTERNAL TABLE spectrum.clicks (
--                      ^^^^^^^^ reference scip-sql . redshift . spectrum/
--                               ^^^^^^ definition scip-sql . redshift . spectrum/clicks#
--                                      kind Class
--                                      display_name clicks
--                                      documentation
--                                      > ```sql
--                                      > TABLE spectrum.clicks
--                                      > ```
--    ⌄ enclosing_range_start scip-sql . redshift . spectrum/clicks#customer_id.
      customer_id INTEGER,
--    ^^^^^^^^^^^ definition scip-sql . redshift . spectrum/clicks#customer_id.
--                kind Field
--                display_name customer_id
--                documentation
--                > ```sql
--                > customer_id INTEGER
--                > ```
--                      ⌃ enclosing_range_end scip-sql . redshift . spectrum/clicks#customer_id.
--    ⌄ enclosing_range_start scip-sql . redshift . spectrum/clicks#url.
      url VARCHAR(2048)
--    ^^^ definition scip-sql . redshift . spectrum/clicks#url.
--        kind Field
--        display_name url
--        documentation
--        > ```sql
--        > url VARCHAR(2048)
--        > ```
--                    ⌃ enclosing_range_end scip-sql . redshift . spectrum/clicks#url.
  )
  STORED AS PARQUET
  LOCATION 's3://bucket/clicks/';
--                             ⌃ enclosing_range_end scip-sql . redshift . spectrum/clicks#
  
  COPY public.sales (customer_id, sold_at, amount)
--     ^^^^^^ reference scip-sql . redshift . public/
--            ^^^^^ reference scip-sql . redshift . public/sales#
--                   ^^^^^^^^^^^ reference scip-sql . redshift . public/sales#customer_id.
--                                ^^^^^^^ reference scip-sql . redshift . public/sales#sold_at.
--                                         ^^^^^^ reference scip-sql . redshift . public/sales#amount.
  FROM 's3://bucket/sales/'
  IAM_ROLE 'arn:aws:iam::123456789012:role/load'
  FORMAT AS CSV;
  
  UNLOAD ('SELECT customer_id, amount FROM public.sales WHERE amount > 100')
--                ^^^^^^^^^^^ reference scip-sql . redshift . public/sales#customer_id.
--                             ^^^^^^ reference scip-sql . redshift . public/sales#amount.
--                                         ^^^^^^ reference scip-sql . redshift . public/
--                                                ^^^^^ reference scip-sql . redshift . public/sales#
--                                                            ^^^^^^ reference scip-sql . redshift . public/sales#amount.
  TO 's3://bucket/big-sales/'
  IAM_ROLE 'arn:aws:iam::123456789012:role/unload';
  
  -- SUPER navigation with PartiQL.
  SELECT s.sale_id, s.attrs.channel, tag
--       ^ reference local 0
--         ^^^^^^^ reference scip-sql . redshift . public/sales#sale_id.
--                  ^ reference local 0
--                    ^^^^^ reference scip-sql . redshift . public/sales#attrs.
--                                   ^^^ reference local 1
  FROM public.sales AS s, s.attrs.tags AS tag
--     ^^^^^^ reference scip-sql . redshift . public/
--            ^^^^^ reference scip-sql . redshift . public/sales#
--                     ^ definition local 0
--                       kind Variable
--                       display_name s
--                       documentation
--                       > ```sql
--                       > s: public.sales
--                       > ```
--                        ^ reference local 0
--                          ^^^^^ reference scip-sql . redshift . public/sales#attrs.
--                                        ^^^ definition local 1
--                                            kind Variable
--                                            display_name tag
--                                            documentation
--                                            > ```sql
--                                            > tag: s.attrs.tags
--                                            > ```
  WHERE s.amount > 10;
--      ^ reference local 0
--        ^^^^^^ reference scip-sql . redshift . public/sales#amount.
  
--⌄ enclosing_range_start scip-sql . redshift . public/top_customers(numeric).
  CREATE OR REPLACE PROCEDURE public.top_customers(min_amount DECIMAL)
--                            ^^^^^^ reference scip-sql . redshift . public/
--                                   ^^^^^^^^^^^^^ definition scip-sql . redshift . public/top_customers(numeric).
--                                                 kind Method
--                                                 display_name top_customers
--                                                 documentation
--                                                 > ```sql
--                                                 > PROCEDURE public.top_customers(min_amount DECIMAL)
--                                                 > ```
--                                                 ^^^^^^^^^^ definition scip-sql . redshift . public/top_customers(numeric).(min_amount)
--                                                            kind Parameter
--                                                            display_name min_amount
--                                                            documentation
--                                                            > ```sql
--                                                            > min_amount DECIMAL
--                                                            > ```
  AS $$
  DECLARE
--    ⌄ enclosing_range_start local 2
      n INTEGER;
--    ^ definition local 2
--      kind Variable
--      display_name n
--      documentation
--      > ```sql
--      > DECLARE n INTEGER
--      > ```
--            ⌃ enclosing_range_end local 2
  BEGIN
      SELECT INTO n COUNT(DISTINCT customer_id) FROM public.sales WHERE amount >= min_amount;
--                ^ reference local 2
--                                 ^^^^^^^^^^^ reference scip-sql . redshift . public/sales#customer_id.
--                                                   ^^^^^^ reference scip-sql . redshift . public/
--                                                          ^^^^^ reference scip-sql . redshift . public/sales#
--                                                                      ^^^^^^ reference scip-sql . redshift . public/sales#amount.
--                                                                                ^^^^^^^^^^ reference scip-sql . redshift . public/top_customers(numeric).(min_amount)
      RAISE INFO 'customers: %', n;
--                               ^ reference local 2
  END;
  $$ LANGUAGE plpgsql;
--                  ⌃ enclosing_range_end scip-sql . redshift . public/top_customers(numeric).
  
--⌄ enclosing_range_start scip-sql . redshift . public/daily_sales#
  CREATE MATERIALIZED VIEW public.daily_sales
--                         ^^^^^^ reference scip-sql . redshift . public/
--                                ^^^^^^^^^^^ definition scip-sql . redshift . public/daily_sales#
--                                            kind Class
--                                            display_name daily_sales
--                                            documentation
--                                            > ```sql
--                                            > MATERIALIZED VIEW public.daily_sales
--                                            > ```
  AUTO REFRESH YES
  AS
  SELECT DATE_TRUNC('day', s.sold_at) AS day, SUM(s.amount) AS total
--                         ^ reference local 3
--                           ^^^^^^^ reference scip-sql . redshift . public/sales#sold_at.
--                                       ^^^ definition scip-sql . redshift . public/daily_sales#day.
--                                           kind Field
--                                           display_name day
--                                           documentation
--                                           > ```sql
--                                           > day (column of public.daily_sales)
--                                           > ```
--                                                ^ reference local 3
--                                                  ^^^^^^ reference scip-sql . redshift . public/sales#amount.
--                                                             ^^^^^ definition scip-sql . redshift . public/daily_sales#total.
--                                                                   kind Field
--                                                                   display_name total
--                                                                   documentation
--                                                                   > ```sql
--                                                                   > total (column of public.daily_sales)
--                                                                   > ```
  FROM public.sales s
--     ^^^^^^ reference scip-sql . redshift . public/
--            ^^^^^ reference scip-sql . redshift . public/sales#
--                  ^ definition local 3
--                    kind Variable
--                    display_name s
--                    documentation
--                    > ```sql
--                    > s: public.sales
--                    > ```
  JOIN spectrum.clicks c ON c.customer_id = s.customer_id
--     ^^^^^^^^ reference scip-sql . redshift . spectrum/
--              ^^^^^^ reference scip-sql . redshift . spectrum/clicks#
--                     ^ definition local 4
--                       kind Variable
--                       display_name c
--                       documentation
--                       > ```sql
--                       > c: spectrum.clicks
--                       > ```
--                          ^ reference local 4
--                            ^^^^^^^^^^^ reference scip-sql . redshift . spectrum/clicks#customer_id.
--                                          ^ reference local 3
--                                            ^^^^^^^^^^^ reference scip-sql . redshift . public/sales#customer_id.
  GROUP BY 1;
--         ⌃ enclosing_range_end scip-sql . redshift . public/daily_sales#
  
