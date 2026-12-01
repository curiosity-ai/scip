# Test data sources

| Path | Origin | Licence |
|---|---|---|
| `internal/testdata/snapshots/**` | [scip-go](https://github.com/sourcegraph/scip-go) `internal/testdata/snapshots` @ `e44a76b2dc575355d159e4a08568cb110442b056`, copied verbatim (inputs and golden outputs) | Apache-2.0, see `LICENSE` |
| `go.mod` | Written for this port: declares `module github.com/scip-code/scip-go` at the root so that the snapshot cases without their own `go.mod` (`alias`, `package-documentation`) resolve to the same enclosing module and package paths as in the upstream repository | Apache-2.0 |
| `LICENSE` | scip-go's licence file | Apache-2.0 |

The upstream goldens were generated on macOS (e.g. `testdata/conflicting_test_symbols` contains a file constrained to
`!linux && !windows && !freebsd`), so the snapshot harness indexes with `GOOS=darwin GOARCH=arm64`, and with Go 1.26's
standard library (only the set of standard library interfaces implemented by local types depends on that).
