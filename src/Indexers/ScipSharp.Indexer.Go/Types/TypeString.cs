using System.Text;

namespace ScipSharp.Indexer.Go.Types;

/// <summary>Port of <c>go/types/typestring.go</c> and <c>ObjectString</c>.</summary>
internal static class TypeString
{
    public static string Of(GoType? t, Func<Package, string>? qf)
    {
        var w = new Writer(new StringBuilder(), qf);
        w.Type(t);
        return w.Buf.ToString();
    }

    public static string SignatureString(Signature sig, Func<Package, string>? qf)
    {
        var w = new Writer(new StringBuilder(), qf);
        w.Signature(sig);
        return w.Buf.ToString();
    }

    public static string PackagePrefix(Package? pkg, Func<Package, string>? qf)
    {
        if (pkg is null)
        {
            return "";
        }

        var s = qf is not null ? qf(pkg) : pkg.Path;
        return s.Length > 0 ? s + "." : s;
    }

    public static string ObjectString(GoObject obj, Func<Package, string>? qf)
    {
        var buf = new StringBuilder();
        TypeName? tname = null;
        GoType? typ = obj.Type;
        switch (obj)
        {
            case PkgName pn:
                buf.Append("package ").Append(pn.Name);
                if (pn.Imported.Path.Length > 0 && pn.Imported.Path != pn.Name)
                {
                    buf.Append(" (").Append(ConstValue.Quote(pn.Imported.Path)).Append(')');
                }

                return buf.ToString();
            case Const:
                buf.Append("const");
                break;
            case TypeName tn:
                tname = tn;
                buf.Append("type");
                if (TypeUtil.IsTypeParam(typ))
                {
                    buf.Append(" parameter");
                }

                break;
            case Var v:
                buf.Append(v.IsField ? "field" : "var");
                break;
            case Func f:
                buf.Append("func ");
                WriteFuncName(buf, f, qf);
                if (f.Type is Signature sig)
                {
                    buf.Append(SignatureString(sig, qf));
                }

                return buf.ToString();
            case Label:
                buf.Append("label");
                typ = null;
                break;
            case Builtin:
                buf.Append("builtin");
                typ = null;
                break;
            case Nil:
                return "nil";
        }

        buf.Append(' ');
        if (obj.Pkg is not null && ReferenceEquals(obj.Pkg.Scope.Lookup(obj.Name), obj))
        {
            buf.Append(PackagePrefix(obj.Pkg, qf));
        }

        buf.Append(obj.Name);
        if (typ is null)
        {
            return buf.ToString();
        }

        if (tname is not null)
        {
            switch (typ)
            {
                case Basic:
                    return buf.ToString();
                case Named { TypeParams.Count: > 0 } n:
                    {
                        var w = new Writer(buf, qf);
                        w.TParamList(n.TypeParams);
                        break;
                    }

                case Alias { TypeParams.Count: > 0 } a:
                    {
                        var w = new Writer(buf, qf);
                        w.TParamList(a.TypeParams);
                        break;
                    }
            }

            if (tname.IsAlias)
            {
                buf.Append(" =");
                if (typ is Alias alias)
                {
                    typ = alias.Rhs;
                }
            }
            else if (typ is TypeParam tp)
            {
                typ = tp.Bound;
            }
            else
            {
                typ = typ.Underlying;
            }
        }

        if (obj.Name == "any" && ReferenceEquals(obj.Parent, Universe.Scope))
        {
            typ = new Interface();
        }

        buf.Append(' ');
        new Writer(buf, qf).Type(typ);
        return buf.ToString();
    }

    private static void WriteFuncName(StringBuilder buf, Func f, Func<Package, string>? qf)
    {
        if (f.Type is Signature sig)
        {
            if (sig.Recv is { } recv)
            {
                buf.Append('(');
                if (recv.Type is Interface)
                {
                    buf.Append("interface");
                }
                else
                {
                    buf.Append(Of(recv.Type, qf));
                }

                buf.Append(").");
            }
            else if (f.Pkg is not null)
            {
                buf.Append(PackagePrefix(f.Pkg, qf));
            }
        }

        buf.Append(f.Name);
    }

    internal sealed class Writer(StringBuilder buf, Func<Package, string>? qf)
    {
        private readonly HashSet<GoType> _seen = new(ReferenceEqualityComparer.Instance);
        private int _depth;

        public StringBuilder Buf { get; } = buf;

        public bool ParamNames { get; init; } = true;

        private void Byte(char b)
        {
            Buf.Append(b);
            if (b is ',' or ';')
            {
                Buf.Append(' ');
            }
        }

        private void Error(string msg) => Buf.Append('<').Append(msg).Append('>');

        public void Type(GoType? typ)
        {
            if (typ is null)
            {
                Error("nil");
                return;
            }

            if (!_seen.Add(typ) || _depth > 200)
            {
                Error("cycle to " + (typ is Named n0 ? n0.Obj.Name : "type"));
                return;
            }

            _depth++;
            try
            {
                WriteType(typ);
            }
            finally
            {
                _depth--;
                _seen.Remove(typ);
            }
        }

        private void WriteType(GoType typ)
        {
            switch (typ)
            {
                case Basic b:
                    if (b.Kind == BasicKind.UnsafePointer)
                    {
                        TypeNameStr(Universe.UnsafePointerObj);
                        break;
                    }

                    Buf.Append(b.Name);
                    break;
                case ArrayT a:
                    Buf.Append('[').Append(a.Len < 0 ? "?" : a.Len.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append(']');
                    Type(a.Elem);
                    break;
                case Slice s:
                    Buf.Append("[]");
                    Type(s.Elem);
                    break;
                case Struct st:
                    Buf.Append("struct{");
                    for (var i = 0; i < st.Fields.Count; i++)
                    {
                        var f = st.Fields[i];
                        if (i > 0)
                        {
                            Byte(';');
                        }

                        if (!f.Embedded)
                        {
                            Buf.Append(f.Name).Append(' ');
                        }

                        Type(f.Type);
                        var tag = st.Tag(i);
                        if (tag.Length > 0)
                        {
                            Buf.Append(' ').Append(ConstValue.Quote(tag));
                        }
                    }

                    Buf.Append('}');
                    break;
                case Pointer p:
                    Buf.Append('*');
                    Type(p.Elem);
                    break;
                case Tuple t:
                    WriteTuple(t, false);
                    break;
                case Signature sig:
                    Buf.Append("func");
                    Signature(sig);
                    break;
                case Union u:
                    if (u.Terms.Count == 0)
                    {
                        Error("empty union");
                        break;
                    }

                    for (var i = 0; i < u.Terms.Count; i++)
                    {
                        if (i > 0)
                        {
                            Buf.Append(" | ");
                        }

                        if (u.Terms[i].Tilde)
                        {
                            Buf.Append('~');
                        }

                        Type(u.Terms[i].Type);
                    }

                    break;
                case Interface it:
                    if (ReferenceEquals(it, Universe.EmptyInterface))
                    {
                        Buf.Append("any");
                        break;
                    }

                    if (ReferenceEquals(it, Universe.ComparableType.Underlying))
                    {
                        Buf.Append("interface{comparable}");
                        break;
                    }

                    if (it.Implicit)
                    {
                        if (it.Methods.Count == 0 && it.Embeddeds.Count == 1)
                        {
                            Type(it.Embeddeds[0]);
                            break;
                        }

                        Buf.Append("/* implicit */ ");
                    }

                    Buf.Append("interface{");
                    var first = true;
                    foreach (var m in it.Methods)
                    {
                        if (!first)
                        {
                            Byte(';');
                        }

                        first = false;
                        Buf.Append(m.Name);
                        if (m.Type is Signature ms)
                        {
                            Signature(ms);
                        }
                    }

                    foreach (var e in it.Embeddeds)
                    {
                        if (!first)
                        {
                            Byte(';');
                        }

                        first = false;
                        Type(e);
                    }

                    Buf.Append('}');
                    break;
                case MapT m:
                    Buf.Append("map[");
                    Type(m.Key);
                    Buf.Append(']');
                    Type(m.Elem);
                    break;
                case ChanT c:
                    {
                        var parens = false;
                        switch (c.Dir)
                        {
                            case ChanDirection.SendRecv:
                                Buf.Append("chan ");
                                parens = c.Elem is ChanT { Dir: ChanDirection.RecvOnly };
                                break;
                            case ChanDirection.SendOnly:
                                Buf.Append("chan<- ");
                                break;
                            default:
                                Buf.Append("<-chan ");
                                break;
                        }

                        if (parens)
                        {
                            Buf.Append('(');
                        }

                        Type(c.Elem);
                        if (parens)
                        {
                            Buf.Append(')');
                        }

                        break;
                    }

                case Named n:
                    TypeNameStr(n.Obj);
                    if (n.IsInstance)
                    {
                        TypeList(n.TypeArgs);
                    }
                    else if (n.TypeParams.Count > 0)
                    {
                        TParamList(n.TypeParams);
                    }

                    break;
                case TypeParam tp:
                    Buf.Append(tp.Obj.Name);
                    if (Universe.Lookup(tp.Obj.Name) is not null)
                    {
                        Buf.Append("/* type parameter */");
                    }

                    break;
                case Alias al:
                    TypeNameStr(al.Obj);
                    if (al.TypeArgs.Count > 0)
                    {
                        TypeList(al.TypeArgs);
                    }
                    else if (al.TypeParams.Count > 0)
                    {
                        TParamList(al.TypeParams);
                    }

                    break;
                default:
                    Buf.Append(typ.GetType().Name);
                    break;
            }
        }

        private void TypeList(List<GoType> list)
        {
            Buf.Append('[');
            for (var i = 0; i < list.Count; i++)
            {
                if (i > 0)
                {
                    Byte(',');
                }

                Type(list[i]);
            }

            Buf.Append(']');
        }

        public void TParamList(List<TypeParam> list)
        {
            Buf.Append('[');
            GoType? prev = null;
            for (var i = 0; i < list.Count; i++)
            {
                var tpar = list[i];
                if (i > 0)
                {
                    if (!ReferenceEquals(tpar.Bound, prev))
                    {
                        Buf.Append(' ');
                        Type(prev);
                    }

                    Byte(',');
                }

                prev = tpar.Bound;
                Type(tpar);
            }

            if (prev is not null)
            {
                Buf.Append(' ');
                Type(prev);
            }

            Buf.Append(']');
        }

        private void TypeNameStr(TypeName obj)
        {
            Buf.Append(PackagePrefix(obj.Pkg, qf));
            Buf.Append(obj.Name);
        }

        private void WriteTuple(Tuple tup, bool variadic)
        {
            Buf.Append('(');
            for (var i = 0; i < tup.Vars.Count; i++)
            {
                var v = tup.Vars[i];
                if (i > 0)
                {
                    Byte(',');
                }

                if (v.Name.Length > 0 && ParamNames)
                {
                    Buf.Append(v.Name).Append(' ');
                }

                var typ = v.Type;
                if (variadic && i == tup.Vars.Count - 1)
                {
                    if (typ is Slice s)
                    {
                        Buf.Append("...");
                        typ = s.Elem;
                    }
                    else
                    {
                        Type(typ);
                        Buf.Append("...");
                        continue;
                    }
                }

                Type(typ);
            }

            Buf.Append(')');
        }

        public void Signature(Signature sig)
        {
            if (sig.TypeParams.Count > 0)
            {
                TParamList(sig.TypeParams);
            }

            WriteTuple(sig.Params, sig.Variadic);
            var n = sig.Results.Len;
            if (n == 0)
            {
                return;
            }

            Buf.Append(' ');
            if (n == 1 && sig.Results[0].Name.Length == 0)
            {
                Type(sig.Results[0].Type);
                return;
            }

            WriteTuple(sig.Results, false);
        }
    }
}
