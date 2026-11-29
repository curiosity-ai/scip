# Third-party notices

The code under `Language/` is a C# port of the core of abaplint (the ABAP lexer, parser and syntax check), an MIT
licensed project by Lars Hvam. Ported files carry a header comment naming the upstream file they were ported from.
The test cases in `tests/ScipSharp.Indexer.Abap.Tests/Data` were extracted from abaplint's test suite.

## abaplint

- Source: https://github.com/abaplint/abaplint (packages/core), ported from commit f53d1ac (@abaplint/core 2.120.80)
- The CDS lexer and parser (`Language/Cds`, from `packages/core/src/cds`), the BDEF parser (`Language/Bdef`, from
  `packages/core/src/bdef`) and the objects `DataDefinition`, `CDSMetadataExtension`, `BehaviorDefinition`,
  `ServiceDefinition` and `ServiceBinding` were ported from commit 40dce2c2abe819018e4fe1a1306c7c5d71fbab92
  (@abaplint/core 2.120.126). Their test cases (`Data/cds-parser-tests.json`, `Data/bdef-parser-tests.json`,
  `CdsParserTests.cs`, `DataDefinitionTests.cs`) come from `packages/core/test/cds`, `test/bdef` and `test/objects` of
  that commit.

```text
The MIT License (MIT)

Copyright (c) 2015 Lars Hvam

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## SAP samples (test fixtures only)

`tests/ScipSharp.Indexer.Abap.Tests/testdata/rap100` and `testdata/refscen-flight` are unchanged copies of parts of
https://github.com/SAP-samples/abap-platform-rap100 and https://github.com/SAP-samples/abap-platform-refscen-flight,
Copyright SAP SE or an SAP affiliate company and contributors, licensed under the Apache License 2.0 (a copy is in each
folder as `LICENSE`). Origins and commits are listed in `testdata/SOURCES.md`. They are not part of the indexer package.
