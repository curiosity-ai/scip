# Reference sources

Shallow clones (history stripped) of the upstream projects being ported. Read-only; workflows disabled (`*.disabled`).

| Folder | Repository | Commit |
|---|---|---|
| scip | https://github.com/scip-code/scip (local import of the original repo) | HEAD of this repo before the port (8fe5037) |
| scip-clang | https://github.com/sourcegraph/scip-clang.git | e56254f5af540e11179a85d34a7266d370061273 |
| scip-dart | https://github.com/Workiva/scip-dart.git | 0a59defff757c51bbddac59ebf03024c88b9495f |
| scip-go | https://github.com/sourcegraph/scip-go.git | e44a76b2dc575355d159e4a08568cb110442b056 |
| scip-dotnet | https://github.com/sourcegraph/scip-dotnet.git | c085bd3b15d755ba7815d38d97a068744cebfbd6 |
| scip-java | https://github.com/sourcegraph/scip-java.git | 9bc3d4c76537617ae79f84dad926ae3dfb8090e2 |
| scip-php | https://github.com/davidrjenni/scip-php.git | 71a5b117ec4c5dd2af302e363410e604e5df309e |
| scip-python | https://github.com/sourcegraph/scip-python.git | 51dd05f5c9d43d87471c2b3bf9f74a9256b627c7 |
| scip-ruby | https://github.com/sourcegraph/scip-ruby.git | 31e0d6bbda20f0efb392867d84d296fdcbc0a2fc |
| scip-typescript | https://github.com/sourcegraph/scip-typescript.git | 7f51391d9770c63be2449463c8eb89f98c9e1468 |
| rust-analyzer | https://github.com/rust-lang/rust-analyzer.git | 9c74e78e01d7cd31663f4ecf71e65b1cc4b9ccb8 |
| tesserae | https://github.com/curiosity-ai/tesserae.git | 9d1d68212004a5a80a0d8066ae735edb3fea35ed |  (reference for Curiosity's Azure DevOps NuGet pipeline conventions: `.azure-devops/build-nuget-h5.yml.disabled`)
| lean4 | https://github.com/leanprover/lean4.git (tag `v4.36.0`, latest stable release; sparse subset: `src/Lean/Parser/`, `src/Init/Prelude.lean`, `src/Init/Meta/Defs.lean`, the `src/Lean/Elab/` files on declarations, modifiers, `open`, inductives, structures and auto-bound implicits, `src/Lean/ResolveName.lean`) | 611c117bfaf7b7ae1cfcf246ce6fba31e8f509e9 |  (reference for the Lean indexer's lexer, command grammar and name resolution)
| tree-sitter-lean | https://github.com/Julian/tree-sitter-lean.git (generated `src/parser.c` and `src/grammar.json` removed) | eb87b4b1387e7962652075f5d1506119a8dfdea4 |  (cross-reference for Lean 4 command shapes; not used at runtime)
