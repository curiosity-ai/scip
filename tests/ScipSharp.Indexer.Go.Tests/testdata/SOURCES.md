# Test data sources

| Path | Origin | Licence |
|---|---|---|
| `internal/testdata/snapshots/**` | [scip-go](https://github.com/sourcegraph/scip-go) `internal/testdata/snapshots` @ `e44a76b2dc575355d159e4a08568cb110442b056`, copied verbatim (inputs and golden outputs) | Apache-2.0, see `LICENSE` |
| `go.mod` | Written for this port: declares `module github.com/scip-code/scip-go` at the root so that the snapshot cases without their own `go.mod` (`alias`, `package-documentation`) resolve to the same enclosing module and package paths as in the upstream repository | Apache-2.0 |
| `LICENSE` | scip-go's licence file | Apache-2.0 |
| `corpus/chi/**` | [go-chi/chi](https://github.com/go-chi/chi) v5.1.0 (module `github.com/go-chi/chi/v5`, from the Go module proxy): the `.go` files of the root and `middleware/` packages, `go.mod` and `LICENSE` (examples, docs and `testdata/` omitted) | MIT, see `corpus/chi/LICENSE` |
| `corpus/chi.upstream.scip` | Index of `corpus/chi` produced by the real scip-go v0.2.10 (`.reference/scip-go` @ `e44a76b2`, built with Go 1.26.0) on linux/amd64 with `--module-version=v0 --go-version=go1.26` | derived from the above |

The upstream goldens were generated on macOS (e.g. `testdata/conflicting_test_symbols` contains a file constrained to
`!linux && !windows && !freebsd`), so the snapshot harness indexes with `GOOS=darwin GOARCH=arm64`. They were produced with Go 1.26's standard library;
the harness uses whichever GOROOT is installed (Go 1.24 in the development container) and still matches, since the cases only depend on
stable standard library APIs.
