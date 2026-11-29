# Test data sources

| Directory | Origin | Commit | Licence |
|---|---|---|---|
| `snapshots/input/**` | Written for this project | — | Same as this repository |
| `corpus/sqlfluff/{ansi,postgres,tsql,mysql,sqlite,oracle}/*.sql` | https://github.com/sqlfluff/sqlfluff — `test/fixtures/dialects/<dialect>/*.sql` (unmodified) | `63fd396b5c0af320810724bbc4a5d3327d033093` | MIT (see `corpus/sqlfluff/LICENSE.md`) |
| `corpus/sqlfluff/{athena,bigquery,clickhouse,databricks,db2,doris,duckdb,exasol,flink,greenplum,hive,impala,mariadb,materialize,redshift,snowflake,sparksql,starrocks,teradata,trino,vertica}/*.sql` | https://github.com/sqlfluff/sqlfluff — `test/fixtures/dialects/<dialect>/*.sql` (unmodified; the `.yml` parse trees left out) | `63fd396b5c0af320810724bbc4a5d3327d033093` (the same commit as above) | MIT (see `corpus/sqlfluff/LICENSE.md`) |
| `corpus/postgres-regress/*.sql` | https://github.com/postgres/postgres — `src/test/regress/sql/{alter_table,create_table,create_view,foreign_key,plpgsql,triggers,with}.sql` (unmodified) | `ca6c0383754bd1907c5b8fb3d08dd2ce2d148702` | PostgreSQL Licence (see `corpus/postgres-regress/COPYRIGHT`) |
| `corpus/hana-opensap-cloud-2020/db/{src,cfg}/**` (`.hdb*`, `.hdiconfig`, `.hdinamespace` only) | https://github.com/SAP-samples/hana-opensap-cloud-2020 — `db/src`, `db/cfg` (unmodified; CSV, `.properties` and `.txt` files left out) | `14e8806927f1fc17ececdcdb05f11fea488acd2c` | Apache-2.0, © 2024 SAP SE or an SAP affiliate company and hana-opensap-cloud-2020 contributors (see `corpus/hana-opensap-cloud-2020/LICENSE`; REUSE.toml: `**` Apache-2.0) |
| `corpus/hana-shine-xsa/src/**` | https://github.com/SAP-samples/hana-shine-xsa — `core-db/src/data/*.hdbcds`, `core-db/src/{procedures,functions,sequences,synonyms,libraries}/**`, five calculation views from `core-db/src/models`, and the `.hdinamespace` files (unmodified) | `0cfd539e629edee37942ee3acc54de25f811c9d3` | Apache-2.0, © 2020 SAP SE or an SAP affiliate company and hana-shine-xsa contributors (see `corpus/hana-shine-xsa/LICENSE`; `.reuse/dep5`: `Files: *` Apache-2.0) |

The corpus files are only used by the robustness tests (`CorpusTests`, `DialectCorpusTests`): every file must index without errors and the
resulting index must be lint-clean. Their output is not snapshotted.

Rejected: SAP samples under the SAP Sample Code License or the SAP Developer License (and any repository whose
`LICENSE` file is not a permissive open-source licence, whatever GitHub's licence badge says) are not vendored.
