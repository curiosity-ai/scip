# Third-party notices

## The Go programming language (BSD-3-Clause)

`Syntax/` (scanner, parser, AST, `CommentGroup.Text`), `Types/` (scopes, objects, constants, type strings, identity,
type sets, lookup, method sets, instantiation, sizes and the checker itself), `Loading/BuildContext.cs` (build
constraints, `go/build`'s file name rules) and the `text/tabwriter` / `go/printer` subset in `Indexing/GoFormat.cs` are
C# ports of logic from the Go standard library packages `go/scanner`, `go/parser`, `go/ast`, `go/types`,
`go/constant`, `go/build`, `go/build/constraint`, `go/printer`, `text/tabwriter` and `strconv` (Go 1.24). The module
helpers in `Loading/GoMod.cs` follow `golang.org/x/mod` (`modfile`, `module`), which carries the same licence.

- Source: https://go.dev/src (go1.24.7)

```text
Copyright 2009 The Go Authors.

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are
met:

   * Redistributions of source code must retain the above copyright
notice, this list of conditions and the following disclaimer.
   * Redistributions in binary form must reproduce the above
copyright notice, this list of conditions and the following disclaimer
in the documentation and/or other materials provided with the
distribution.
   * Neither the name of Google LLC nor the names of its
contributors may be used to endorse or promote products derived from
this software without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS
"AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT
LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR
A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT
OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL,
SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT
LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE,
DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY
THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
(INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
```

## scip-go (Apache-2.0)

`Indexing/` (visitors, symbol composition, documentation, implementations, the indexing pipeline) and the package
loading rules in `Loading/Loader.cs` (module normalization, test variants) are a port of
[scip-go](https://github.com/sourcegraph/scip-go) at commit `e44a76b2dc575355d159e4a08568cb110442b056`
(`.reference/scip-go`), licensed under the Apache License 2.0 like this repository. The snapshot test fixtures in
`tests/ScipSharp.Indexer.Go.Tests/testdata/internal/testdata/snapshots` are copied from it (see the `SOURCES.md` and
`LICENSE` there).
