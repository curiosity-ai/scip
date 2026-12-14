# ScipSharp.Indexer.Sql

A native C# SCIP indexer for SQL: ANSI, PostgreSQL (incl. PL/pgSQL), T-SQL, MySQL/MariaDB, SQLite, Oracle (PL/SQL),
SAP HANA (SQLScript, plus the HDI design-time artefacts: `.hdbtable`, `.hdbprocedure`, calculation views, synonyms, ...),
Snowflake (incl. Snowflake Scripting), BigQuery (incl. scripting), Redshift, Databricks / Spark SQL / Hive, Trino /
Presto / Athena, DuckDB, ClickHouse, Db2 (SQL PL), Teradata (incl. BTEQ scripts and macros), and on a best-effort basis
Greenplum, Vertica, Exasol, StarRocks/Doris, Materialize, Flink SQL, Firebird and Informix (see
[Dialects and families](#dialects-and-families)). Run it with `scip index sql`. It needs no database server, `psql`, `sqlfluff` or any other external tool: lexing,
statement splitting, parsing and name resolution are all implemented here. There is no upstream `scip-sql` project
to port, so this is an original design.

```bash
scip index sql --project-root db/ --output index.scip
scip index sql --dialect=tsql --default-schema=dbo --package-name=warehouse
scip index sql --project-root db/   # an SAP HDI module (db/src/*.hdb*): HANA is detected from the artefacts
scip index sql --dialect=snowflake --project-root models/
scip lint index.scip
```

## Options

| Option | Meaning |
|---|---|
| `--dialect=<d>` | `ansi`, `postgres` (`pg`), `tsql` (`mssql`, `sqlserver`), `mysql`, `sqlite`, `plsql` (`oracle`), `hana` (`sqlscript`, `hdi`), and the dialects in [Dialects and families](#dialects-and-families) (`snowflake`, `bigquery`, `redshift`, `databricks`, `sparksql`, `hive`, `trino`, `duckdb`, `clickhouse`, `db2`, `teradata`, `mariadb`, `greenplum`, `vertica`, `exasol`, `starrocks`, `materialize`, `flink`, `firebird`, `informix`, with aliases such as `presto`, `athena`, `impala`, `doris`). The default is to detect the dialect per file, falling back to a guess for the whole project when a file shows no clear signs. HDI artefacts (`.hdb*`) are always HANA, and a project that has any is a HANA project for files without clear signs. |
| `--default-schema=<s>` | The schema that unqualified names resolve to. The default depends on the dialect: `public` (PostgreSQL family), `dbo`, `main` (SQLite, DuckDB), `PUBLIC` (Snowflake), or `default` (also for HANA and HDI container objects). |
| `--package-name=<n>` | The package name in symbols. The default is the project directory's name. |
| `--package-version=<v>` | The package version in symbols. The default is empty. |
| `-h`, `--help` | Prints usage. |

## How it works

1. **Discovery.** The indexer reads every `.sql` file below the root (also `.ddl`, `.pks`, `.pkb`, `.pls`, `.prc`,
   `.fnc`, `.trg`, `.pgsql`, …, `.hql`, `.bteq`, `.db2`, `.spl`, and the SAP HDI artefacts listed under [SAP HANA](#sap-hana-sqlscript-and-hdi)). It skips hidden directories and `node_modules`, `target`, `dbt_packages` and
   `bin`/`obj`. Files are taken in **natural sort order** (`V2__x.sql` before `V10__y.sql`) so that migration
   directories (Flyway, Liquibase SQL, Rails/Django dumps, `NNN_*.sql`) replay correctly.
2. **Lexing** (`Lexing/SqlLexer.cs`) is dialect-aware:
   - Quoted identifiers: `"x"`, `[x]` (T-SQL, SQLite), `` `x` `` (MySQL, SQLite).
   - Strings: `''` escapes, `E''`, `N''`, `X''`, `B''`, `U&''`, Oracle `q'[..]'`, PostgreSQL `$tag$..$tag$`, MySQL
     backslash escapes, and MySQL double-quoted strings.
   - Comments: nested `/* */` (PostgreSQL, T-SQL), `--`, and MySQL `#`.
   - Separators and directives: T-SQL `GO [n]`, SQL\*Plus `/`, and MySQL `DELIMITER`. psql `\` meta-commands and
     SQL\*Plus commands are skipped.
   - Templates: dbt/Jinja `{{ ref() }}`/`{{ source() }}` become table references. `{% %}` control blocks and
     `{# #}` comments are skipped, so both branches of an `{% if %}` are indexed.
   - The newer dialects' quirks (Snowflake `//` comments and stages, BigQuery backtick paths and triple-quoted strings,
     ClickHouse query parameters, Db2 `@` terminators, Teradata BTEQ commands, ...) are listed under
     [Dialects and families](#dialects-and-families).
3. **Splitting** (`Lexing/StatementSplitter.cs`) cuts at `;` only outside parentheses and procedural blocks
   (`BEGIN..END`, `CASE..END`, PL/SQL `IS|AS … BEGIN … END` declaration sections). `GO`, `/` and custom delimiters
   always split. A PostgreSQL top-level `BEGIN;` is treated as a transaction. T-SQL scripts without semicolons are
   handled by the parser, which stops statements at statement-starting keywords.
4. **Parsing** (`Syntax/`) uses a tolerant recursive-descent parser that never throws. It keeps only what matters for
   names, in a flat AST:
   - DDL: `CREATE`, `ALTER`, `DROP` and `COMMENT ON` for schemas and databases, tables (columns, constraints,
     `INHERITS`, `LIKE`, `PARTITION OF`, CTAS), views and materialized views, indexes, sequences, types (enum,
     composite, Oracle object/collection, T-SQL table/alias types), domains, functions and procedures, triggers
     (including Oracle compound triggers), PL/SQL packages (spec and body) and Oracle `CREATE TYPE BODY`.
   - Rename statements: `ALTER TABLE ADD/DROP/RENAME/ALTER/MODIFY/CHANGE COLUMN`, `RENAME TABLE`,
     `ALTER … RENAME TO`, `SET SCHEMA`, `ALTER TYPE … ADD VALUE`, and T-SQL `[EXEC] sp_rename 'a.b', 'c'[, 'COLUMN']`.
   - Structured column types (`Syntax/SqlParser.Types.cs`): the fields of `STRUCT<a INT64, b STRUCT<…>>` (BigQuery),
     `STRUCT<a: INT>` (Spark family), `ROW(a INT)` (Trino), `STRUCT(a INT)` (DuckDB), `Tuple(a Int32)` /
     `Nested(a Int32)` (ClickHouse) and `OBJECT(a INT)` (Snowflake), the element of `ARRAY<T>`, `Array(T)`, `T[]` and
     the value of `MAP<K, V>`, and named composite / object types.
   - DML: `SELECT` with joins, subqueries, CTEs (including `RECURSIVE` and data-modifying CTEs), set operations,
     windows, `LATERAL`/`APPLY`, `PIVOT`, `VALUES` and `TABLE t`. Also `INSERT`, `UPDATE`, `DELETE` and `MERGE` with
     `ON CONFLICT`, `ON DUPLICATE KEY`, `RETURNING` and `OUTPUT`, and the T-SQL/MySQL multi-table forms.
   - Procedural code: T-SQL batches and `@vars`; PL/pgSQL bodies (dollar-quoted bodies are re-lexed in place, so
     positions stay exact); PL/SQL blocks, nested routines, cursors, `%TYPE`/`%ROWTYPE` and cursor `FOR` loops; MySQL
     routines, handlers and `@user` variables; and `DO` blocks.
   - Anything the parser does not understand is skipped, but any expressions inside it are still resolved.
5. **Binding** (`Semantics/Binder*.cs`) runs two passes over the whole project.
   - The **catalog pass** replays all DDL. It records the final state of every object, together with `COMMENT ON`
     texts, relationships, and which tables use which trigger functions.
   - The **emitting pass** replays everything again in order and writes one document per file.
   - A reference resolves against the catalog as it stands at that statement. When the name is missing there, it
     falls back to the final catalog and then to every object ever created. This covers `pg_dump`-style forward
     references (functions written before their tables) and older code that uses columns renamed later.
   - Scopes follow SQL. FROM sources are tables, views, CTEs, derived tables, table functions and table variables.
     Aliases shadow table names. Correlated subqueries see the sources of outer scopes. ORDER BY and GROUP BY can
     use select-list aliases. `t.c`, `s.t.c` and `db.s.t.c` are resolved.
   - An unqualified column takes the first source in scope that has it. If no source has it, procedural variables
     and parameters are tried, then select aliases. Last, a column whose only possible source has an unknown column
     list (an unresolved table, or `SELECT *` from one) is attributed to that source.
   - `SELECT *` and `t.*` expand to the source's columns when they are known.
   - In triggers, `NEW`/`OLD`, `:NEW`/`:OLD`, T-SQL `inserted`/`deleted`, PostgreSQL `excluded` and `REFERENCING`
     aliases resolve to the trigger table. A PL/pgSQL `RETURNS trigger` function gets the table of the trigger that
     executes it.

## Symbol scheme

```
scip-sql . <package> <version> [<database>/]<schema>/<object>#<member>.
```

| Object | Descriptor | Example |
|---|---|---|
| database (T-SQL `USE`/`CREATE DATABASE`) | namespace | `Shop/` (a prefix of everything created after `USE Shop`) |
| schema (MySQL databases are schemas) | namespace | `public/` |
| table, view, materialized view, sequence, type, domain, dbt model | type | `public/orders#` |
| column, view output column, composite-type attribute | term | `public/orders#customer_id.` |
| field of a structured column type (array elements are transparent) | term below the column | `ds/orders#customer.address.city.`, `ds/orders#items.sku.` |
| enum label | term | `public/mood#happy.` |
| named constraint, index, trigger (owned by their table) | meta | `public/orders#orders_pkey:` |
| function or procedure (overloads disambiguated by normalized `IN` parameter types in PostgreSQL, PL/SQL and ANSI) | method | ``public/area(`integer,integer`).`` |
| parameter, or `RETURNS TABLE` column | parameter | `public/area(...).(w)` |
| PL/SQL package or SAP HANA SQLScript library, with its members | namespace | `hr/emp_pkg/`, `hr/emp_pkg/raise(number).`, `hr/emp_pkg/g_rate.` |
| synonym (Oracle, T-SQL, HANA `CREATE SYNONYM`, HDI `.hdbsynonym`) | type | `default/DUMMY#` (a `reference` relationship to its target) |

- **Case folding.** Names are case-folded the way each dialect does it. PostgreSQL folds unquoted names to lower case
  and keeps quoted names exact (also Greenplum, Materialize, Informix). Oracle, SAP HANA, Snowflake, Db2, Exasol and
  Firebird fold to upper case. ClickHouse and Flink compare exactly. The other dialects compare case-insensitively (also
  quoted names), so their keys are lower case. The definition's spelling is kept as `display_name`.
- **Fields.** Fields declared inline in a column type are terms below the column (below the parameter for routine
  parameters, locals for variables and struct literals). Fields of a named type are its attributes
  (`public/address#city.`, `default/ADDR_T#CITY.`), reached through the column's type. Paths are resolved one part at a
  time through aliases, CTEs, views, CTAS, `UNNEST(arr) AS x` / `FROM t, t.arr AS x` / `LATERAL VIEW explode(arr) t
  AS x` / ClickHouse `ARRAY JOIN` (the alias names the element; a struct element's fields are also columns of the
  source), subscripts (`arr[OFFSET(0)].a`), `(rec).field` and `%ROWTYPE`/record variables. A part that is not a
  declared field stops the path without attributing anything, so semi-structured paths (Snowflake `v:a.b`, JSON
  operators, BigQuery JSON, Redshift `SUPER`) resolve only the column. Unqualified `col.field` is resolved when `col`
  has a declared structured type, or in the dialects where `col.field` navigates semi-structured values.
- **BigQuery** compares project, dataset and table names case-sensitively (columns, aliases and CTE names stay
  case-insensitive), so its symbols keep the spelling of those names. An object created as `dataset.t` is placed under
  the project of an earlier `` CREATE SCHEMA `project.dataset` `` when exactly one project has such a dataset.
- **Renames.** Rename-in-place keeps column identities: after `ALTER TABLE users RENAME TO accounts`,
  `accounts.email` still resolves to `users#email.`. The new table symbol has a `reference` relationship to the old
  one. A renamed column gets a new symbol, with a relationship to the old one.
- **Locals.** These are `local N` symbols, each with SymbolInformation: table and derived-table aliases, CTEs and their
  columns, select-list aliases outside views and CTAS, procedural variables, cursors, loop variables, and MySQL
  `@user` variables (scoped to the file). Variables are scoped per T-SQL batch, or per top-level statement or block
  in the other dialects.
- **Unresolved names.** Tables and columns that are not defined anywhere in the project get ordinary symbols in the
  current or given schema, such as `public/missing#col.`. These are emitted as `external_symbols`. Built-in functions
  and unresolvable routine calls produce no occurrence.

Each definition gets the following:

- **Documentation:** a code block (the column definition text, `TABLE s.t`, or the routine signature), the `--` or
  `/* */` comments directly above the statement or column, a trailing `-- comment` on the column's line, MySQL
  `COMMENT '…'`, and `COMMENT ON` text (even from a later file).
- **Kind:** Class (tables and views), Field, Namespace, Type, Enum/EnumMember, TypeAlias, Function, Method, Parameter,
  Event (triggers), Key (indexes and constraints), Package, or Variable.
- **Relationships:**
  - An FK column has a `reference` to the referenced column (the PK when no columns are given).
  - A view, CTAS or dbt-model column has a `reference` to its source column.
  - A column with a user-defined type has a `type_definition` to the type.
  - Renames have a `reference` to the old symbol.
- **Enclosing range:** the statement, or the column definition.

Every document sets `position_encoding = UTF16CodeUnitOffsetFromLineStart`, and files are read as UTF-8, falling back
to Latin-1.

## Dialects and families

Every dialect belongs to a **family**: one of the seven core dialects (ANSI, PostgreSQL, T-SQL, MySQL, SQLite,
PL/SQL, SAP HANA) whose parser and binder behaviour it shares. Its own lexical and naming rules (case folding, quote
characters, string syntaxes, comment styles, default schema, file extensions) come from a per-dialect rules table
(`DialectRules` in `SqlDialect.cs`); syntax that only one dialect has is gated on the dialect itself. The rules follow
the vendor documentation, cross-checked with sqlglot's dialect modules (`NORMALIZATION_STRATEGY`, `QUOTES`,
`IDENTIFIERS`, `COMMENTS`, `STRING_ESCAPES`, `RAW_STRINGS`).

| Dialect | `--dialect` names | Family | Unquoted / quoted names | Default schema | Depth |
|---|---|---|---|---|---|
| Snowflake | `snowflake`, `snowsql` | ANSI | UPPER / exact | `PUBLIC` | full |
| BigQuery | `bigquery`, `bq`, `googlesql` | ANSI | case-insensitive (also quoted) | `default` | full |
| Redshift | `redshift` | PostgreSQL | case-insensitive (also quoted) | `public` | full |
| Databricks | `databricks`, `unity` | ANSI (Spark) | case-insensitive | `default` | full |
| Spark SQL | `spark`, `sparksql` | ANSI (Spark) | case-insensitive | `default` | full |
| Hive (Impala) | `hive`, `hiveql`, `impala` | ANSI (Spark) | case-insensitive | `default` | full (Impala: as Hive) |
| Trino / Presto / Athena | `trino`, `presto`, `athena`, `starburst` | ANSI | case-insensitive | `default` | partial |
| DuckDB | `duckdb`, `motherduck` | PostgreSQL | case-insensitive (also quoted) | `main` | partial |
| ClickHouse | `clickhouse`, `ch` | ANSI | case-sensitive (also unquoted) | `default` | partial |
| Db2 | `db2`, `db2luw`, `db2zos`, `db2i`, `sqlpl` | ANSI | UPPER / exact | `default` | partial |
| Teradata | `teradata`, `td`, `bteq` | ANSI | case-insensitive | `default` | partial |
| MariaDB | `mariadb` | MySQL | case-insensitive | `default` | as MySQL |
| Greenplum | `greenplum`, `gpdb` | PostgreSQL | lower / exact | `public` | best effort |
| Vertica | `vertica` | PostgreSQL | case-insensitive | `public` | best effort |
| Exasol | `exasol` | ANSI | UPPER / exact | `default` | best effort |
| StarRocks / Doris | `starrocks`, `doris` | MySQL | case-insensitive | `default` | best effort |
| Materialize | `materialize` | PostgreSQL | lower / exact | `public` | best effort |
| Flink SQL | `flink`, `flinksql` | ANSI | case-sensitive | `default` | best effort |
| Firebird | `firebird`, `interbase` | ANSI | UPPER / exact | `default` | best effort |
| Informix | `informix` | ANSI | lower / exact | `default` | best effort |

T-SQL also accepts `synapse` and `fabric`. SOQL (Salesforce) is not supported: it is a query language over objects,
not SQL DDL, and has no files to index in a typical repository.

**Detection.** Without `--dialect`, each newer dialect has its own signals (for example Snowflake `CREATE STAGE`,
`LATERAL FLATTEN`, `v:a.b::string`; BigQuery `` `project.dataset.table` ``, `INT64`, `SAFE_DIVIDE`; Redshift
`DISTKEY`/`SORTKEY`/`ENCODE az64`, `UNLOAD (`; Databricks `USING DELTA`, `ZORDER`, notebook `-- COMMAND ---`;
Spark `TBLPROPERTIES`, `LATERAL VIEW`; Hive `STORED AS`, `ROW FORMAT`; Trino `WITH (format = ...)`,
`approx_distinct`; DuckDB `read_parquet(`, `CREATE MACRO m(a) AS`; ClickHouse `ENGINE = MergeTree`, `UInt64`;
Db2 `--#SET TERMINATOR`, `SYSIBM.`; Teradata `CREATE MULTISET TABLE`, `PRIMARY INDEX (`, BTEQ `.LOGON`; ...). The
signals are chosen so that the core dialects' corpora are detected exactly as before (a test checks every file).
Syntax several dialects share (`$$` bodies, `::` casts, `` `x` ``, `@x`) counts for the core dialect only until a
newer dialect shows a sign of its own, and a file whose only signs are such shared syntax takes the project's dialect.
File extensions also decide: `.hql`/`.hive` are Hive, `.bteq`/`.btq`/`.tdsql` Teradata, `.db2` Db2, `.spl` Informix.

**Lexical rules.**

- Snowflake: `//` comments, `$$ … $$` (no tags), `$var` session variables, `&var` SnowSQL substitution, backslash
  escapes, stage names `@db.s.stage/path/`, `@~`, `@%t` as one token, SnowSQL `!commands` skipped.
- BigQuery: `#` comments, `"` strings, `'''…'''`/`"""…"""`, `r''`/`b""`/`rb''` prefixes, backslash escapes;
  `` `my-project.dataset.table` `` is split into a three-part name (each part keeps its own range) and unquoted
  dashed project names (`FROM my-project.ds.t`) are one identifier.
- Spark / Databricks / Hive: `"` strings, backslash escapes, `r''` raw strings, `${var}` / `${hiveconf:x}`
  substitutions; Databricks/Spark nested `/* */`.
- ClickHouse: `#` comments, `"` and `` ` `` identifiers, backslash escapes, heredocs `$tag$`, query parameters
  `{name:Type}`.
- Db2: `--#SET TERMINATOR x` and a bare `@` end statements (CLP `-td@` scripts).
- Teradata: BTEQ `.commands` are comments; `SEL`/`INS`/`UPD`/`DEL` read as `SELECT`/`INSERT`/`UPDATE`/`DELETE`.
- Firebird: `SET TERM ^ ;` sets the terminator. Informix: `{ … }` comments.

**Syntax.** Shared mechanisms first: lambdas (`x -> x + 1`, `(a, b) -> …`, DuckDB `lambda x: …`) whose parameters
are locals that shadow columns; semi-structured paths after an operand (`v:a.b[0]::string`) whose elements are not
columns; angle-bracket types (`ARRAY<STRUCT<a INT64>>`, `MAP<K, V>`); `CLONE`/`COPY`/`LIKE` table copies; window
frames (`RANGE BETWEEN … CURRENT ROW`), `GROUPING SETS`, `INTERVAL <expr> DAY`, `QUALIFY`; `USE [DATABASE|CATALOG|SCHEMA]
db.schema`; `CREATE SCHEMA db.schema`; `DESCRIBE`/`GRANT … ON <non-relation kind>` no longer produce bogus tables.
Per dialect:

- **Snowflake:** Snowflake Scripting in `$$` bodies and anonymous blocks (`DECLARE` sections, `LET x [type] := …`,
  `LET c CURSOR FOR …`, `RESULTSET`, `FOR r IN c DO`, `RETURN`, `:var` binds), `EXECUTE IMMEDIATE $$…$$`;
  JavaScript/Python/Java/Scala bodies are opaque; `EXECUTE AS CALLER`; `IDENTIFIER('db.s.t')` (as a name) and
  `IDENTIFIER($t)`; `CREATE … CLONE`; `CREATE STREAM s ON TABLE t` (a relation with t's columns); `CREATE TASK`/`PIPE
  … AS <stmt>` (the statement is indexed); `DYNAMIC TABLE … AS SELECT`; `COPY INTO t (cols) FROM (SELECT …)` / `FROM
  @stage` (an insert into t); `LATERAL FLATTEN(input => …) f` (columns `VALUE`, `KEY`, `PATH`, `INDEX`, `SEQ`, `THIS`);
  `* EXCLUDE`/`RENAME`/`ILIKE`; `AT(…)`/`BEFORE(…)`/`CHANGES(…)`; `ASOF JOIN … MATCH_CONDITION(…)`.
- **BigQuery:** scripting (`DECLARE a, b INT64 DEFAULT …` — script variables live for the whole file — `SET`,
  `BEGIN … END`, `LOOP`, `FOR x IN (query) DO`), procedures, `CREATE TEMP FUNCTION … LANGUAGE js AS r"""…"""` (opaque)
  and SQL UDFs `AS (expr)`, `CREATE TABLE FUNCTION`, `UNNEST(a) AS x [WITH OFFSET AS o]` (the alias is the element),
  `FROM t, t.arr AS x`, `SELECT AS STRUCT`, `* EXCEPT(…) REPLACE(…)`, date-part arguments (`DATE_DIFF(a, b, DAY)`,
  `EXTRACT(WEEK(SUNDAY) FROM d)`), FROM-first pipe syntax (`FROM t |> WHERE … |> SELECT …`, best effort).
- **Redshift:** `DISTKEY`/`SORTKEY`/`DISTSTYLE`/`ENCODE`, `ALTER … DISTSTYLE/SORTKEY`, external schemas and Spectrum
  tables, `COPY`, `UNLOAD ('query')` (the query in the string is indexed in place), `SUPER` with PartiQL navigation
  (`FROM t AS s, s.items AS i [AT idx]`, `a.b[0].c`), stored procedures in `LANGUAGE plpgsql` (PL/pgSQL, including
  `SELECT INTO v expr`), `ANALYZE COMPRESSION`.
- **Databricks / Spark / Hive:** `USING delta`, `PARTITIONED BY (col TYPE)` (Hive partition columns are columns),
  `CLUSTER BY`, `TBLPROPERTIES`, `LATERAL VIEW [OUTER] explode(x) t AS a, b` (columns are locals bound to the
  sources before them), `INSERT OVERWRITE [TABLE]`, `INSERT OVERWRITE DIRECTORY`, Hive multi-insert `FROM src INSERT …
  SELECT …`, `MERGE`, Unity Catalog `CREATE CATALOG`, `USE CATALOG`, `SHALLOW|DEEP CLONE`, `VERSION|TIMESTAMP AS OF`,
  `col:path` JSON access, `parquet.`/path`` file sources, DLT `STREAM t`, `CLUSTER|DISTRIBUTE|SORT BY`,
  SQL UDFs `RETURN expr` (class-name UDFs `AS 'com.x.Udf'` are opaque), `CREATE TEMPORARY MACRO`, `DATE_ADD(unit, …)`.
- **Trino / Presto / Athena:** `catalog.schema.table`, `ROW(…)`/`ARRAY(…)` types, lambdas, `UNNEST … WITH
  ORDINALITY AS r (a, n)`, `CREATE TABLE … WITH (…)`, `FOR VERSION|TIMESTAMP AS OF`. Athena DDL (Hive style) is
  read by the same parser.
- **DuckDB:** FROM-first queries (`FROM t [SELECT …] [WHERE …]`), `CREATE MACRO m(a, b := 1) AS expr | AS TABLE
  query` (parameters are locals), `* EXCLUDE/REPLACE`, `COLUMNS(…)`, table functions over files, `USING SAMPLE`,
  statement `PIVOT t ON c USING agg`, `ATTACH`/`INSTALL`/`LOAD` (no symbols), `ASOF`/`POSITIONAL` joins.
- **ClickHouse:** case-sensitive names; `ENGINE = …`, `ON CLUSTER`, `ORDER BY`/`PARTITION BY`/`TTL`/`SETTINGS`,
  column `CODEC`/`MATERIALIZED`/`ALIAS`, `CREATE TABLE t AS other`, materialized views `TO target`, dictionaries
  (`CREATE DICTIONARY` defines a relation), `ARRAY JOIN e.tags AS tag` (columns are locals), `FINAL`, `PREWHERE`,
  `LIMIT n BY`, `WITH TOTALS`, `WITH FILL`, scalar CTEs (`WITH 1 AS x`, `WITH x AS (expr)`), `GLOBAL`/`ANY`/`ALL`/
  `ASOF`/`PASTE` joins, `SETTINGS`/`FORMAT` tails, parametric aggregates `f(10)(x)`.
- **Db2:** SQL PL (`BEGIN [ATOMIC]`, MySQL-style `DECLARE v, w INT DEFAULT …`, `DECLARE c CURSOR WITH HOLD FOR`,
  `DECLARE CONTINUE HANDLER`, `FOR v AS [c CURSOR FOR] SELECT … DO`), `@` terminators, `CREATE ALIAS a FOR [TABLE] t`
  (a synonym), `DECLARE GLOBAL TEMPORARY TABLE session.t`, special registers (`CURRENT TIMESTAMP`, `CURRENT SCHEMA`),
  `FETCH FIRST`, `WITH UR`, temporal tables (`PERIOD SYSTEM_TIME`).
- **Teradata:** `CREATE [MULTISET|SET] [VOLATILE] TABLE t, NO FALLBACK, … (…)`, `PRIMARY INDEX`, `AS (query) WITH
  [NO] DATA`, data attributes (`FORMAT '…'`, `(DATE FORMAT '…')`, `[NOT] CASESPECIFIC`), macros (`CREATE|REPLACE MACRO
  m (p INT) AS (stmt; …)` — a procedure whose statements are indexed, `:p` resolves to the parameter — run with
  `EXEC m(1)`), `LOCKING ROW FOR ACCESS <stmt>`, `SELECT NORMALIZE`, `QUALIFY`, `SAMPLE`, BTEQ scripts.
- **Best effort** (dialect selection, folding/quoting, detection and the key DDL so that their sqlfluff fixtures
  index lint-clean): MariaDB (MySQL rules; system-versioned tables), Greenplum (`DISTRIBUTED BY`, external tables),
  Vertica (projections as materialized views, `ENCODING`, `SEGMENTED BY`), Exasol (`DISTRIBUTE BY` inside the column
  list), StarRocks/Doris (`DUPLICATE KEY`, `DISTRIBUTED BY HASH`), Materialize (`IN CLUSTER`, sources and sinks are
  skipped), Flink (`WATERMARK`, `WITH ('connector' = …)`), Firebird (`SET TERM`, `RECREATE`, generators as
  sequences), Informix (SPL `CREATE PROCEDURE … END PROCEDURE` as one statement, `FOREACH`, `{}` comments).

## dbt

If `dbt_project.yml` exists at the root, every file under a `models/` directory defines a relation named after the
file. Its columns come from the model's top-level `SELECT`. `{{ ref('m') }}` resolves to that relation, and
`{{ source('s', 't') }}` resolves to the table `s/t#`.

## SAP HANA (SQLScript and HDI)

`--dialect=hana` is chosen automatically for HDI artefacts and for scripts with HANA signs (`LANGUAGE SQLSCRIPT`,
`COLUMN TABLE`, `"ns::object"` names, `CE_*` calls, ...). Unquoted names fold to upper case; quoted names (including
HDI names such as `"com.acme.app::Orders"` or CDS-generated `"Context.Entity"`) are exact.

**SQL and SQLScript.** `CREATE [COLUMN|ROW|HISTORY|GLOBAL TEMPORARY|LOCAL TEMPORARY] TABLE` (`#local` temporary
tables), `CREATE TYPE … AS TABLE`, views, sequences with `RESET BY SELECT …`, synonyms, triggers with
`REFERENCING NEW ROW x`, `UPSERT`/`REPLACE`, `MERGE INTO`, `MERGE DELTA OF`, `SET SCHEMA`, and procedures and
functions with `LANGUAGE SQLSCRIPT`, `SQL SECURITY`, `READS SQL DATA`, `DEFAULT SCHEMA` and `AS BEGIN … END` bodies:

- Parameters `IN`/`OUT`/`INOUT`, including table parameters (`OUT t TABLE (…)` gives the parameter fields; `OUT t
  "TT"` takes the table type's columns). Scalar functions' named results (`RETURNS r INTEGER`) are parameters.
  `RETURNS TABLE (…)` columns are the function's result columns (not variables, unlike PL/pgSQL).
- `DECLARE` of scalars (`CONSTANT`, `ARRAY`, `DEFAULT`/`:=`/`=`), table variables (`TABLE (…)`, a table type,
  `LIKE :other`), cursors (`DECLARE CURSOR c (p INT) FOR SELECT …`), conditions and `EXIT`/`CONTINUE` handlers.
- **Table variables.** `lt = SELECT …;` declares `lt` on first assignment (a local whose columns are the query's), and
  `:lt` / `lt` in `FROM`, `INTO`, expressions and `:lt.col` resolve to it. `lt2 = :lt;` copies the column list.
- `:var` references, `x := …`, `SELECT … INTO`, `FOR r AS cursor[(args)] DO … END FOR` (the loop row has the cursor's
  columns), `FOR i IN 1..n DO`, `WHILE … DO`, `BEGIN AUTONOMOUS TRANSACTION`, `BEGIN SEQUENTIAL EXECUTION`,
  anonymous blocks `DO [(IN p INT => 1)] BEGIN … END`, `RETURN SELECT …`, `CALL p(a => 1)` (named arguments resolve to
  the parameters, in every dialect), AMDP-style bodies (they are plain SQLScript), and libraries (`CREATE LIBRARY`
  with `PUBLIC|PRIVATE` `VARIABLE`/`PROCEDURE`/`FUNCTION` members; `CALL lib:member(…)`).
- `CE_COLUMN_TABLE("T", ["A"])`, `CE_JOIN_VIEW`, `CE_OLAP_VIEW`, `CE_CALC_VIEW` reference the relation and its
  columns; other `CE_*` functions resolve quoted column lists against their table-variable arguments.
- A calculation view (or synonym) called with parameters in `FROM "CV"(PLACEHOLDER."$$P$$" => 'x')` is a relation.
  `FROM DUMMY` is ignored unless the project defines a `DUMMY` (for example a synonym).

**HDI design-time artefacts.** Each artefact is a document; all of them feed the same catalog as the SQL files, in
natural file order with the usual forward-reference fallback (HDI itself deploys in dependency order).

| Artefact | Read as |
|---|---|
| `.hdbtable`, `.hdbdropcreatetable`, `.hdbview`, `.hdbprojectionview`, `.hdbprocedure`, `.hdbfunction`, `.hdbtabletype`, `.hdbsequence`, `.hdbindex`, `.hdbfulltextindex`, `.hdbtrigger`, `.hdblibrary`, `.hdbvirtualtable`, `.hdbstructuredprivilege` | SQL: one `CREATE` statement written without the keyword (a zero-width `CREATE` token is implied, so positions are exact). |
| `.hdbconstraint` | `CONSTRAINT name ON table FOREIGN KEY … REFERENCES …`: a named constraint of the table, with the FK relationship. |
| `.hdbsynonym` (JSON) | Each key defines a synonym (at the key's string); `target.object`/`schema`/`database` are references. Columns referenced through a synonym resolve to the target's columns (looked up lazily, so later targets work). |
| `.hdbsynonymconfig` (JSON) | Re-targets synonyms defined elsewhere: references to the synonym and the new target. |
| `.hdbrole`, `.hdbgrants` (JSON) | `object_privileges` (`name`, `schema`, `type`) reference tables, views and procedures; `schema_privileges`/`schema_roles` reference schemas. Roles themselves get no symbols. |
| `.hdbtabledata` (JSON) | `target_table` and the `import_columns` / `column_mappings` columns are references. |
| `.hdbcalculationview` (XML) | The view (`Calculation:scenario id`) is defined at its `id`. Data sources (`resourceUri`, or XS classic `columnObject schemaName/columnObjectName`) are locals referencing their relation; nodes (`calculationView`) and their `viewAttribute`/`calculatedViewAttribute`s are locals; `input node` (also `#node`) and `mapping target/source` reference nodes and columns; `formula`, `filter` and `joinAttribute` names reference the node's columns, and `$$IP$$` its parameters (`localVariables/variable`, locals). The `logicalModel` attributes, measures, calculated and restricted measures are the view's columns, with a `reference` relationship to the base-table column they are mapped from through the node graph. `$local` helper attributes are skipped. |
| `.hdbanalyticprivilege` (XML) | `securedModels/modelUri` reference the secured views. |
| `.hdbcds`, `.hdbdd` (legacy HANA CDS, best effort) | `entity` → table `"namespace::Context.Entity"` with its elements of built-in types as columns (`@Comment` is documentation); `view V as select from E { a, b as c }` → view with columns and lineage. See the gaps below. |
| `.hdinamespace` (JSON) | Not a document. `name` (and `"subfolder": "append"`) gives the namespace of CDS files without a `namespace` declaration. |
| `.hdiconfig` | Ignored (custom plugin suffix mappings are not honoured). |

**Placement of container objects.** HDI objects have no schema at design time: the container schema is chosen at
deploy time. They are placed in the default schema (`default`, or `--default-schema`), so `"acme::Orders"` is
``default/`acme::Orders`#``. Objects named with an explicit schema (`"SYS"."DUMMY"`, synonym targets, `.hdbgrants`)
keep that schema. The JSON/XML occurrences cover the string content (without the quotes); SQL quoted identifiers
include their quotes, as for the other dialects. Documents get the language `SQL`, `JSON`, `XML` or `CDS`.

## Occurrence roles

Besides `Definition`, references carry upstream's `ReadAccess` / `WriteAccess` on tables and columns, and the ScipSharp
[`OccurrenceRole`](../../ScipSharp/OccurrenceRoleExtensions.cs)s in `Occurrence.occurrence_roles` (see the
[root README](../../../README.md#occurrence-roles-beyond-upstream-scip)), which upstream consumers ignore. They are added to the
occurrences the binder records anyway; no occurrence is added for them (`Binder.Queries.cs`, `ResolveRoutineRef`).

| Role | On | From |
|---|---|---|
| `ReadAccess` | the table, view or other relation named in a `FROM` / `JOIN` of any query: `SELECT`, `WITH`, sub-queries, a cursor's query, `INSERT … SELECT`, the `FROM`/`USING` sources of `UPDATE` and `DELETE`, the `USING` source of `MERGE`, a view's or a materialized view's defining query, `CREATE TABLE … AS SELECT`; a SAP HANA calculation view's data sources and the relation of `CE_COLUMN_TABLE`-style functions | the source the binder adds |
| `WriteAccess` | the table `INSERT INTO`, `UPDATE`, `DELETE FROM` (the first `FROM` table without explicit targets, else the targets of `DELETE a FROM …`) and `MERGE INTO` change; the columns of an `INSERT` column list, of `UPDATE … SET col =` (also `ON CONFLICT DO UPDATE SET`, MySQL `INSERT … SET`) and of `MERGE`'s `UPDATE SET` / `INSERT (…)` | the target the binder adds |
| `Call` | the routine of a function call in any expression (also a table function in `FROM`, a column default, a check), of `CALL p(…)`, of T-SQL `EXEC p` and of a PL/SQL call statement `p(…);` | `ResolveRoutineRef` |

Not marked: DDL (`CREATE`/`ALTER`/`DROP`/`COMMENT ON`/`CREATE INDEX ON t`/`REFERENCES t`) and every other mention of a
table, including the table of `TRUNCATE`, `COPY t`, `GRANT`, `LOCK`, `ANALYZE` (one statement node that does not say which) and a `t.col` qualifier; a
CTE, an alias or a table variable (only the name of a relation gets an access role); the tables of a join that is itself the
target of an `UPDATE` (MySQL `UPDATE a JOIN b … SET`: which one is changed is not known, so all are read); a target named by
its alias (`DELETE a FROM t a JOIN …`, `UPDATE x … FROM t x`: the alias occurrence names a local); column reads (a column in a
select list, a condition or a value is not marked: the binder resolves the same names in DDL, constraints and index
definitions) and procedural variables. The routine of a trigger's `EXECUTE FUNCTION` (registered, not called), of `DROP`,
`ALTER` and `COMMENT ON` has no `Call`. `Instantiation`, `Raise`, `Catch`, `Submit` and `Include` are not set: SQL has no
object construction, `RAISERROR` / `THROW` / `SIGNAL` / `RAISE` name messages and SQLSTATEs rather than recorded symbols, and
exception handlers are not linked.

## Known gaps

- **No expression typing.** Overload resolution goes by argument count only. Field types flow only through names,
  aliases, struct literals (BigQuery `STRUCT(1 AS a)`, DuckDB `{'a': 1}`) and a few pass-through functions (`UNNEST`,
  `explode`, `element_at`, `ARRAY_AGG`, `COALESCE`, `ANY_VALUE`, ...): the fields of other computed values (`CAST(x AS
  ROW(…))`, `named_struct`, `struct_pack`, `OBJECT_CONSTRUCT`, typed `STRUCT<…>(…)` constructors, method calls on object
  types) are not resolved. Unnamed tuple elements (`t.1`) and MAP keys are not resolved.
- **Ambiguous unqualified columns** resolve to the first source in FROM order instead of being reported.
- **Search paths are per file.** `SET search_path` and `USE` apply from that point to the end of the file; session
  state does not carry over between files.
- **Dynamic SQL is not analysed:** `EXECUTE 'sql'`, `sp_executesql`, `EXECUTE IMMEDIATE`.
- **Unsupported statements and object kinds:**
  - `sp_rename` of indexes, constraints and routines only references the table. Synonyms to remote objects
    (`@dblink`, linked servers) resolve only to an unresolved target.
  - MySQL events, rules, policies and roles, and `GRANT` on routines. These produce no symbols.
- **PL/SQL nested blocks** share one variable scope per routine, so shadowing inside inner `DECLARE` blocks is not
  modelled.
- **Partial dbt support:** no Jinja evaluation, macros or `{{ this }}`, and every model goes into the default schema.
- **SAP HANA / HDI.**
  - Legacy CDS is a best-effort reader: no type resolution (elements of CDS types, structures, associations and
    compositions are not flattened into their generated columns, so the entity is opaque and such columns resolve
    as members of it), no `using` resolution beyond aliases, and view `where`/`group by` clauses, mixins and
    association paths are not resolved. Modern CAP CDS (`.cds`) is out of scope here.
  - Calculation views: hierarchies, restricted-column filters, variable mappings to other views, the `layout`, and
    the SQL of script-based views are not analysed; formula names are matched by name only.
  - `.hdbmigrationtable`, `.hdbstatistics`, `.hdbreptask`, `.hdbflowgraph`, `.hdbtextbundle` and other plugins are
    not read; `.hdiconfig` custom suffixes are ignored; roles are not modelled as symbols.
  - Dynamic SQL (`EXEC`, `EXECUTE IMMEDIATE`, `APPLY_FILTER`) is not analysed; `UNNEST(:arr) AS (…)` and table
    variable operators (`:lt.INSERT(…)`, `lt.col[i]`) resolve only the variable.
  - Overloads are not disambiguated (HANA has no overloading) and `"lib":"member"` calls inside expressions are not
    resolved (only `CALL`).
- **Newer dialects.**
  - BigQuery routine names are compared case-insensitively.
  - Semi-structured paths without a declared schema (`v:a.b`, `s.attrs.tags`, JSON operators) are not resolved below
    the column.
  - Snowflake stages, file formats, warehouses, tasks, pipes, alerts, policies and tags, Databricks widgets and
    volumes, ClickHouse settings profiles, and Materialize sources, sinks and connections get no symbols; `CREATE
    TASK`/`PIPE` index only their statement. JavaScript/Python/Java/Scala bodies are opaque.
  - BigQuery pipe syntax stages are bound against the `FROM` sources only (aliases introduced by `|> SELECT`/`EXTEND`
    are not tracked). Hive/Spark `TRANSFORM … USING 'script'`, `MATCH_RECOGNIZE` pattern variables and Trino
    table functions with descriptors are not analysed.
  - `USE DATABASE d` and `USE d.s` qualify names created after it in the same file (as T-SQL `USE` does).
  - Teradata macros are routines without a type check of `EXEC` arguments; BTEQ `.IF`/`.GOTO` flow is ignored.
    Informix SPL and Firebird PSQL bodies are parsed with the generic procedural parser (best effort). SOQL is not
    supported.
- **No per-object dialect switching.** A dialect is chosen per file, so a project that mixes dialects with different
  case folding may resolve inconsistently across files. Use `--dialect` in that case.

## Tests

The tests are in `tests/ScipSharp.Indexer.Sql.Tests`:

- **Unit tests:** lexer per dialect, statement splitting, case folding, alias, CTE and correlated-subquery resolution,
  overloads, forward references, migration ordering with `ALTER`/`RENAME`/`DROP`, dbt, the CLI, and dialect
  detection.
- **Snapshot tests:** golden snapshots of multi-dialect fixtures in `testdata/snapshots` (including `hana`: an HDI
  module with tables, a table type, a view, procedures, functions, synonyms, a sequence, an index, a constraint, a
  trigger, a role, grants, table data, a CDS file and a calculation view, plus an ad-hoc SQLScript file). To regenerate them, run
  `SCIP_UPDATE_SNAPSHOTS=1 dotnet test --project tests/ScipSharp.Indexer.Sql.Tests`.
- **Fields and objects** (`FieldTests`, `RenameAndPlSqlObjectTests`): STRUCT / ROW / Tuple / Nested / OBJECT fields,
  composite and object types, UNNEST / LATERAL VIEW / ARRAY JOIN, struct literals, semi-structured paths, BigQuery
  case-sensitive names, `sp_rename`, `CREATE TYPE BODY`, compound triggers, and pathological inputs (3,000-deep STRUCT
  nesting, 5,000-deep `ARRAY<…>`, 50,000-field structs, 20,000-part paths).
- **Lint check:** every fixture must produce a lint-clean index.
- **Robustness corpus:** about 1,080 files from the sqlfluff dialect fixtures (MIT) and the PostgreSQL regression
  tests (PostgreSQL Licence), plus about 165 HDI artefacts from SAP samples (`hana-opensap-cloud-2020` and a subset
  of `hana-shine-xsa`, both Apache-2.0). The test requires no errors and a lint-clean index. Origins are in
  `testdata/SOURCES.md`.
- **Newer dialects** (`DialectTests`, `DialectCorpusTests`): lexing, folding, detection and resolution per dialect,
  snapshot fixtures for Snowflake, BigQuery, Redshift, Databricks, Trino, DuckDB, ClickHouse, Db2 and Teradata, and
  about 1,680 sqlfluff fixtures of 21 dialects (athena, bigquery, clickhouse, databricks, db2, doris, duckdb, exasol,
  flink, greenplum, hive, impala, mariadb, materialize, redshift, snowflake, sparksql, starrocks, teradata, trino,
  vertica): no errors, lint-clean, a minimum share of resolved references per corpus, and project-level detection.
  A detection test checks that every file of the core dialects' corpora and snapshots is detected exactly as with
  the core dialects alone. Set `SCIP_SQL_CORPUS_STATS=<file>` to write per-corpus statistics.
- **Optional `sqlite3` cross-check:** compares the tables and columns that `sqlite3` creates with the definitions the
  indexer emits. It is skipped when `sqlite3` is not installed.

## Research references

- **[sqlglot](https://github.com/tobymao/sqlglot) (MIT):** the main design reference for column resolution (the
  `optimizer/scope.py` and `qualify_columns.py` modules), and its `dialects/*.py` modules for the newer dialects'
  identifier normalization, quote characters, string and comment syntaxes (read for the rules only; no code copied). Ideas taken from it include scope trees with
  sources and selected sources, attributing unqualified columns to the sole source, star expansion from a schema,
  and lineage from select-list aliases to source columns.
- **[sqlfluff](https://github.com/sqlfluff/sqlfluff) (MIT):** its per-dialect parser fixtures were the main corpus for
  lexer and parser robustness. Its dialect grammars were a checklist for keyword and statement coverage.
- **PostgreSQL [`src/test/regress/sql`](https://github.com/postgres/postgres/tree/master/src/test/regress/sql)
  (PostgreSQL Licence):** a corpus for DDL, `ALTER TABLE`, PL/pgSQL and triggers.
  [libpg_query](https://github.com/pganalyze/libpg_query) (BSD-3) was considered for exactness but rejected: it is
  native C and covers only PostgreSQL.
- **[ANTLR grammars-v4](https://github.com/antlr/grammars-v4)** (tsql, plsql, postgresql, mysql), JSqlParser and
  Calcite: grammar references for T-SQL and PL/SQL corner cases (batch-scoped procedures, package specs and bodies,
  `%TYPE`). No code was copied; JSqlParser is dual Apache-2.0/LGPL.
- **[tree-sitter-sql](https://github.com/DerekStride/tree-sitter-sql) (MIT), sqls and sql-language-server (MIT), and
  dbt-language-server:** their editor-oriented approach (tolerant parsing, alias-aware completion) confirmed the choice
  of a tolerant parser over a strict one. dbt-language-server showed how dbt `ref`/`source` resolution works.
- **[psql-scip](https://github.com/gnufood/psql-scip):** the only existing SCIP indexer for SQL found (Rust,
  PostgreSQL only, based on `pg_dump` schemas).
- **SAP HANA.** The SAP HANA SQL and SQLScript references and the HDI artefact references on help.sap.com (syntax
  only; no code). The SAP-samples projects `hana-opensap-cloud-2020` and `hana-shine-xsa` (Apache-2.0) as real-world
  HDI modules. sqlfluff, sqlglot and ANTLR grammars-v4 have no HANA dialect, and no open SQLScript parser or
  calculation-view reader was found to reuse. The JSON and XML readers here are small position-keeping scanners
  (System.Text.Json and XmlReader do not report UTF-16 offsets and stop at the first error).
- **Other public corpora (not vendored):** Microsoft sql-server-samples (MIT), Oracle db-sample-schemas (MIT), dbt
  jaffle_shop (Apache-2.0), Sakila (BSD) and Chinook (MIT) are good larger real-world inputs for manual runs.
