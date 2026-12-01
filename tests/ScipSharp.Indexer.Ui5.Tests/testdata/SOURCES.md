# Test data sources

## `snapshots/input/shop`

Written for this project (no third-party content): a small freestyle UI5 app with a manifest, three views, a fragment,
i18n bundles, OData V4 metadata, an annotation document, controller/module scripts, a JS and a TS custom control and a
`package.json` (TypeScript-indexer package naming). Same licence as the repository.

## `linking/tricky`

Written for this project: controllers whose object-literal property numbering and class members exercise the linking
with the TypeScript indexer (`CrossIndexerTests`). Same licence as the repository.

## `corpus/` — real-world samples (Apache-2.0)

Copied unmodified from the following repositories (only the `webapp` files the indexer reads: `*.xml`, `*.json`,
`*.properties`, `*.js`, `*.ts`; tests, mock data, flexibility changes and `WEB-INF` were left out). Each directory
contains the repository's `LICENSE` (Apache License 2.0); the repositories declare `SPDX-License-Identifier =
"Apache-2.0"` for `**` in their `REUSE.toml`.

| Directory | Repository | Commit | Path |
|---|---|---|---|
| `corpus/ui5-typescript-walkthrough` | https://github.com/SAP-samples/ui5-typescript-walkthrough (now UI5/tutorials) | `42bb4abb536ba16e9ba8eaa406e2595687d080b8` | `packages/walkthrough/steps/38/webapp` |
| `corpus/openui5-sample-app` | https://github.com/SAP-samples/openui5-sample-app (now UI5/sample-app) | `bdd1ca933b3505e1ba8e4ae48d9d61b3cfb6e63a` | `webapp` |
| `corpus/fiori-tools-samples/products-review` | https://github.com/SAP-samples/fiori-tools-samples | `152f387b8fea3bfdbb0e9b08ff824a9c9cb13797` | `V2/apps/products-review/webapp` |
| `corpus/fiori-tools-samples/travel` | https://github.com/SAP-samples/fiori-tools-samples | `152f387b8fea3bfdbb0e9b08ff824a9c9cb13797` | `V4/apps/travel/webapp` |
| `corpus/fiori-elements-feature-showcase` | https://github.com/SAP-samples/fiori-elements-feature-showcase | `ecbb43c7a152a57e454758675d100129375c5855` | `app/listreport-objectpage/webapp` |
| `corpus/cap-sflight` | https://github.com/SAP-samples/cap-sflight | `91ebcaec1532f55a3a11fbe2515fc188165a30e2` | `app/travel_processor/webapp` |

Copyright of the copied files: SAP SE or an SAP affiliate company and the respective contributors.

Note on SAP-samples/cap-sflight: its `package.json` still carries `"license": "SAP SAMPLE CODE LICENSE"`, but the
repository's `LICENSE`, `LICENSES/Apache-2.0.txt`, `REUSE.toml` (`path = "**"`, `SPDX-License-Identifier = "Apache-2.0"`)
and README all license the project under Apache-2.0 (checked at commit `91ebcaec1532f55a3a11fbe2515fc188165a30e2`); the
`package.json` field is stale npm metadata.
