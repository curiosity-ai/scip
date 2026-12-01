namespace ScipSharp.Indexer.Go.Indexing;

using System.Security.Cryptography;
using System.Text;
using ScipSharp.Indexer.Go.Loading;
using ScipSharp.Indexer.Go.Syntax;
using ScipSharp.Indexer.Go.Types;
using Suffix = ScipSharp.SymbolDescriptor.Types.Suffix;

/// <summary>Per-file symbol registration and hover/signature documentation (port of <c>internal/document</c>).</summary>
internal sealed class DocumentBuilder(string relativePath, GoPackage pkg, PackageSymbols pkgSymbols)
{
    public string RelativePath { get; } = relativePath;

    public Occurrence? PackageOccurrence { get; set; }

    public GoPackage Pkg { get; } = pkg;

    public void SetSymbolInformation(int pos, SymbolInformation info) => pkgSymbols.Set(pos, info);

    public void SetNewSymbol(string symbol, Node? parent, Ident ident) => SetNewSymbolForPos(symbol, parent, ident, ident.Pos);

    public void SetNewSymbolForPos(string symbol, Node? parent, Ident? ident, int pos)
    {
        var displayName = "";
        var documentation = new List<string>();
        ScipSharp.Signature? sigDoc = null;
        GoObject? def = null;
        if (ident is not null)
        {
            displayName = ident.Name;
            if (Pkg.Info is { } info && info.Defs.TryGetValue(ident, out var d))
            {
                def = d;
            }

            if (def is not null)
            {
                var signature = TypeStringForObject(def);
                if (signature.Length > 0)
                {
                    sigDoc = new ScipSharp.Signature { Language = "go", Text = signature };
                }
            }

            var hover = ExtractHoverText(parent, ident);
            if (hover.Length > 0)
            {
                documentation.Add(hover);
            }

            if (parent is GenDecl { Doc: { } gdoc })
            {
                var blockDoc = CommentGroup.TextOf(gdoc).Trim();
                if (blockDoc.Length > 0 && (documentation.Count == 0 || documentation[0] != blockDoc))
                {
                    documentation.Add(blockDoc);
                }
            }
        }

        var si = new SymbolInformation
        {
            Symbol = symbol,
            Kind = GoSymbols.KindForObject(def),
            DisplayName = displayName,
            SignatureDocumentation = sigDoc,
        };
        si.Documentation.AddRange(documentation);
        pkgSymbols.Set(pos, si);
    }

    private static string TrimSpace(string s) => s.Trim(' ', '\t', '\n', '\r', '\v', '\f');

    private string ExtractHoverText(Node? parent, Node node)
    {
        switch (node)
        {
            case GoFile f:
                return f.Doc is not null ? TrimSpace(CommentGroup.TextOf(f.Doc)) : "package " + f.Name.Name;
            case FuncDecl fd:
                return TrimSpace(CommentGroup.TextOf(fd.Doc));
            case GenDecl gd:
                return TrimSpace(CommentGroup.TextOf(gd.Doc));
            case TypeSpec ts:
                {
                    var doc = TrimSpace(CommentGroup.TextOf(ts.Doc));
                    if (doc.Length == 0 && parent is not null)
                    {
                        doc = ExtractHoverText(null, parent);
                    }

                    return doc;
                }

            case ValueSpec vs:
                {
                    var doc = TrimSpace(CommentGroup.TextOf(vs.Doc) + "\n" + CommentGroup.TextOf(vs.Comment));
                    if (doc.Length == 0 && parent is not null)
                    {
                        doc = ExtractHoverText(null, parent);
                    }

                    return doc;
                }

            case Field fl:
                return TrimSpace(CommentGroup.TextOf(fl.Doc) + "\n" + CommentGroup.TextOf(fl.Comment));
            case Ident id:
                if (parent is GenDecl genDecl)
                {
                    foreach (var spec in genDecl.Specs)
                    {
                        switch (spec)
                        {
                            case TypeSpec ts when ReferenceEquals(ts.Name, id):
                                return ExtractHoverText(parent, ts);
                            case ValueSpec vs when vs.Names.Exists(n => ReferenceEquals(n, id)):
                                return ExtractHoverText(parent, vs);
                        }
                    }
                }

                if (parent is not null)
                {
                    return ExtractHoverText(null, parent);
                }

                break;
        }

        return "";
    }

    // ---- signatures (port of typeStringForObject) ----

    private static Func<Package, string> RelativeQualifier(Package? pkg) => other => ReferenceEquals(pkg, other) ? "" : other.Name;

    public static string TypeStringForObject(GoObject obj)
    {
        var qual = RelativeQualifier(obj.Pkg);
        switch (obj)
        {
            case PkgName pn:
                return "package " + pn.Name;
            case TypeName tn:
                return FormatTypeDeclaration(tn);
            case Var { IsField: true }:
                return "struct " + QuotedTagsToBacktick(TypeString.ObjectString(obj, qual));
            case Const c:
                return TypeString.ObjectString(c, qual) + " = " + (c.Val ?? ConstValue.Unknown);
        }

        return TypeString.ObjectString(obj, qual);
    }

    private static string FormatTypeDeclaration(TypeName obj)
    {
        if (obj.IsAlias && obj.Type is Alias alias)
        {
            var qual = RelativeQualifier(obj.Pkg);
            var lhs = obj.Name + FormatTypeParamList(alias.Origin.TypeParams);
            var rhs = alias.Rhs ?? Universe.Invalid;
            return rhs is Alias or Named
                ? $"type {lhs} = {TypeString.Of(rhs, qual)}"
                : $"type {lhs} = {ExpandTypeExpr(obj.Pkg, rhs)}";
        }

        return $"type {obj.Name} {ExpandTypeExpr(obj.Pkg, obj.Type.Underlying)}";
    }

    private static string FormatTypeParamList(List<TypeParam> tparams)
    {
        if (tparams.Count == 0)
        {
            return "";
        }

        var sb = new StringBuilder("[");
        for (var i = 0; i < tparams.Count; i++)
        {
            if (i > 0)
            {
                sb.Append(", ");
            }

            sb.Append(tparams[i].Obj.Name).Append(' ').Append(TypeString.Of(tparams[i].Bound, null));
        }

        return sb.Append(']').ToString();
    }

    private static string ExpandTypeExpr(Package? pkg, GoType t)
    {
        var qual = RelativeQualifier(pkg);
        if (t is Struct or Interface)
        {
            return GoFormat.ExpandType(t, qual);
        }

        return TypeString.Of(t, qual);
    }

    /// <summary>Port of <c>quotedTagsToBacktick</c>.</summary>
    private static string QuotedTagsToBacktick(string s)
    {
        var buf = new StringBuilder(s.Length);
        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] != '"')
            {
                buf.Append(s[i]);
                continue;
            }

            for (var j = i + 1; j < s.Length; j++)
            {
                if (s[j] == '\\')
                {
                    j++;
                    continue;
                }

                if (s[j] == '"')
                {
                    var quoted = s[i..(j + 1)];
                    var unquoted = ConstValue.Unquote(quoted);
                    if (unquoted is not null)
                    {
                        buf.Append('`').Append(unquoted).Append('`');
                    }
                    else
                    {
                        buf.Append(quoted);
                    }

                    i = j;
                    break;
                }
            }
        }

        return buf.ToString();
    }

    /// <summary>Port of <c>anonTypeKey</c>: a stable key for an anonymous struct or interface type.</summary>
    public static string AnonTypeKey(GoPackage pkg, Expr expr)
    {
        var typ = pkg.Info?.TypeOf(expr);
        if (typ is null)
        {
            return "";
        }

        var canon = TypeString.Of(typ, p => p.Path);
        var sum = SHA256.HashData(Encoding.UTF8.GetBytes(canon));
        return "$anon_" + Convert.ToHexStringLower(sum, 0, 8);
    }
}

/// <summary>A descriptor stack (port of <c>visitors.Scope</c>).</summary>
internal sealed class DescriptorScope
{
    private readonly List<SymbolDescriptor> _descriptors;

    public DescriptorScope(string pkgPath) => _descriptors = [GoSymbols.D(pkgPath, Suffix.Namespace)];

    public IReadOnlyList<SymbolDescriptor> Descriptors => _descriptors;

    public void Push(string name, Suffix suffix) => _descriptors.Add(GoSymbols.D(name, suffix));

    public void Pop() => _descriptors.RemoveAt(_descriptors.Count - 1);

    public string MakeSymbol(GoPackage pkg, string name, Suffix suffix) =>
        GoSymbols.FromDescriptors(pkg.Module, [.. _descriptors, GoSymbols.D(name, suffix)]);

    public string Current(GoPackage pkg) => GoSymbols.FromDescriptors(pkg.Module, _descriptors);
}
