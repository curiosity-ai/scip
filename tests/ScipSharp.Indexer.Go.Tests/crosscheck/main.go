// Command crosscheck type-checks standard library packages from source with go/types and prints, for every
// identifier with a definition or use, the object it denotes. ScipSharp.Indexer.Go.Tests compares this with the
// native C# checker. Test-only: the indexer never runs Go.
//
// Usage: go run main.go <goroot/src> <import path>...
//
// Output (tab separated): file:line:col  D|U  kind  pkgpath  name  objfile:line:col
package main

import (
	"bufio"
	"fmt"
	"go/ast"
	"go/build"
	"go/importer"
	"go/parser"
	"go/token"
	"go/types"
	"os"
	"path/filepath"
	"strings"
)

func main() {
	src := os.Args[1]
	if real, err := filepath.EvalSymlinks(src); err == nil {
		src = real
	}
	fset := token.NewFileSet()
	imp := importer.ForCompiler(fset, "source", nil)
	out := bufio.NewWriter(os.Stdout)
	defer out.Flush()
	ctxt := build.Default
	ctxt.CgoEnabled = false
	for _, path := range os.Args[2:] {
		bp, err := ctxt.Import(path, src, 0)
		if err != nil {
			fmt.Fprintln(os.Stderr, err)
			continue
		}
		var files []*ast.File
		for _, name := range bp.GoFiles {
			f, err := parser.ParseFile(fset, filepath.Join(bp.Dir, name), nil, parser.ParseComments)
			if err != nil {
				fmt.Fprintln(os.Stderr, err)
				continue
			}
			files = append(files, f)
		}
		info := &types.Info{Defs: map[*ast.Ident]types.Object{}, Uses: map[*ast.Ident]types.Object{}}
		conf := types.Config{Importer: imp, Error: func(error) {}}
		conf.Check(path, fset, files, info)
		emit := func(tag string, m map[*ast.Ident]types.Object) {
			for id, obj := range m {
				if obj == nil {
					continue
				}
				pos := fset.Position(id.Pos())
				fmt.Fprintf(out, "%s:%d:%d\t%s\t%s\t%s\t%s\t%s\n", rel(src, pos.Filename), pos.Line, pos.Column,
					tag, kind(obj), pkgPath(obj), obj.Name(), objPos(fset, src, obj))
			}
		}
		emit("D", info.Defs)
		emit("U", info.Uses)
		// Types of defined variables and constants (what scip-go shows in signatures of locals).
		for id, obj := range info.Defs {
			switch obj.(type) {
			case *types.Var, *types.Const:
				pos := fset.Position(id.Pos())
				fmt.Fprintf(out, "%s:%d:%d\tT\t%s\n", rel(src, pos.Filename), pos.Line, pos.Column,
					types.TypeString(obj.Type(), func(p *types.Package) string { return p.Path() }))
			}
		}
	}
}

func rel(src, file string) string {
	if real, err := filepath.EvalSymlinks(file); err == nil {
		file = real
	}
	r, err := filepath.Rel(src, file)
	if err != nil {
		return file
	}
	return filepath.ToSlash(r)
}

func kind(obj types.Object) string {
	t := fmt.Sprintf("%T", obj)
	return strings.TrimPrefix(t, "*types.")
}

func pkgPath(obj types.Object) string {
	if obj.Pkg() == nil {
		return "-"
	}
	return obj.Pkg().Path()
}

func objPos(fset *token.FileSet, src string, obj types.Object) string {
	if !obj.Pos().IsValid() {
		return "-"
	}
	p := fset.Position(obj.Pos())
	return fmt.Sprintf("%s:%d:%d", rel(src, p.Filename), p.Line, p.Column)
}
