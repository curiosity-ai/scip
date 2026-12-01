using System.Text.RegularExpressions;
using ScipSharp.Indexer.Ui5.App;
using ScipSharp.Indexer.Ui5.Controls;
using ScipSharp.Indexer.Ui5.Text;
using Kind = ScipSharp.SymbolInformation.Types.Kind;
using Suffix = ScipSharp.SymbolDescriptor.Types.Suffix;

namespace ScipSharp.Indexer.Ui5.Scripts;

/// <summary>A string literal in a script: its value, the offset of its first character, and the call it is the first argument of.</summary>
internal readonly record struct ScriptString(string Value, int Start, string? Callee);

/// <summary>A method-like definition found by the line scan.</summary>
internal readonly record struct ScriptMethod(string Name, int Start);

/// <summary>
/// A deliberately cheap look at controller and module sources (JavaScript/TypeScript): no parsing, only a line scan
/// for method-like definitions and a lexical scan of string literals. It provides the targets the XML views refer to
/// (controller classes and their handler methods) and the references scripts make into UI5 artefacts
/// (<c>byId("id")</c>, <c>navTo("route")</c>, <c>getModel("name")</c>, <c>getText("key")</c>, view/fragment names,
/// <c>sap/m/Button</c>-style module paths). Full JS/TS semantics are the TypeScript indexer's job.
/// </summary>
internal sealed partial class ScriptScanner
{
    private const int MaxLineLength = 4000;

    private static readonly HashSet<string> Keywords = new(StringComparer.Ordinal)
    {
        "if", "for", "while", "switch", "catch", "function", "return", "typeof", "new", "else", "do", "try", "with", "constructor",
        "super", "await", "yield", "delete", "void", "throw", "case", "default", "import", "export", "const", "let", "var", "class",
        "interface", "type", "enum", "namespace", "declare", "get", "set",
    };

    [GeneratedRegex(@"^\s*(?:(?:public|private|protected|static|async|override|readonly)\s+)*([A-Za-z_$][\w$]*)\s*(?:<[^>\n]*>)?\s*\([^)\n]*\)\s*(?::[^{=\n]+)?\{\s*$", RegexOptions.NonBacktracking)]
    private static partial Regex MethodShorthand();

    [GeneratedRegex(@"^\s*([A-Za-z_$][\w$]*)\s*:\s*(?:async\s+)?function\b", RegexOptions.NonBacktracking)]
    private static partial Regex ObjectFunction();

    [GeneratedRegex(@"^\s*(?:(?:public|private|protected|static|readonly)\s+)*([A-Za-z_$][\w$]*)\s*(?::[^=\n]+)?=\s*(?:async\s*)?(?:\([^)\n]*\)|[A-Za-z_$][\w$]*)\s*(?::[^=\n]+)?=>", RegexOptions.NonBacktracking)]
    private static partial Regex ArrowField();

    [GeneratedRegex(@"\bclass\s+([A-Za-z_$][\w$]*)\s+extends\b", RegexOptions.NonBacktracking)]
    private static partial Regex ClassDeclaration();

    [GeneratedRegex(@"^[A-Za-z_$][\w$.-]*(?:/[\w$.-]+)+$", RegexOptions.NonBacktracking)]
    private static partial Regex ModulePath();

    private ScriptScanner(string relativePath, string text, AppInfo app, string moduleName, bool isController)
    {
        RelativePath = relativePath;
        Source = new SourceText(text);
        App = app;
        ModuleName = moduleName;
        IsController = isController;
        Scan();
        Structure = ScriptStructure.Analyze(text, Language == "TypeScript");
        if (Structure.ClassNameRange is { } cls)
        {
            Declaration = cls;
        }
    }

    /// <summary>The structural reading of the script (main container, members, imports, custom control metadata).</summary>
    public ScriptStructure Structure { get; }

    /// <summary>The TypeScript indexer's symbol of the main class, when the script is a top-level class.</summary>
    public string? TypeScriptClassSymbol { get; private set; }

    /// <summary>The members whose definitions this document emits: the main container's, else the line scan's methods.</summary>
    private IEnumerable<(string Name, int Start, int End, bool IsFunction)> OwnMembers =>
        Structure.Members.Count > 0
            ? Structure.Members.Select(m => (m.Name, m.Start, m.End, m.IsFunction || m.Shape is MemberShape.ClassMethod or MemberShape.ObjectMethod))
            : Methods.Select(m => (m.Name, m.Start, m.Start + m.Name.Length, true));

    /// <summary>The class name of a custom control declared by this script (<c>extend("name"</c>, or the module name of a TS class).</summary>
    private string ControlClassName => Structure.ExtendName ?? ModuleName;

    public string RelativePath { get; }

    public SourceText Source { get; }

    public AppInfo App { get; }

    /// <summary>Dotted module name; for <c>X.controller.js</c> the controller name (<c>my.app.controller.X</c>).</summary>
    public string ModuleName { get; }

    public bool IsController { get; }

    public List<ScriptMethod> Methods { get; } = [];

    public List<ScriptString> Strings { get; } = [];

    /// <summary>Where the module/controller is declared (<c>.extend("name"</c> literal or TS class name), if found.</summary>
    public (int Start, int End)? Declaration { get; private set; }

    public string Language => RelativePath.EndsWith(".ts", StringComparison.OrdinalIgnoreCase) ? "TypeScript" : "JavaScript";

    public static ScriptScanner? TryLoad(string relativePath, string text, AppInfo app)
    {
        var rel = app.RelativeToRoot(relativePath);
        if (rel is null || app.Id.Length == 0)
        {
            return null;
        }

        var isController = rel.EndsWith(".controller.ts", StringComparison.OrdinalIgnoreCase) || rel.EndsWith(".controller.js", StringComparison.OrdinalIgnoreCase);
        var ext = isController ? rel[^14..] : rel[rel.LastIndexOf('.')..];
        var moduleName = app.ModuleName(rel, ext);
        return new ScriptScanner(relativePath, text, app, moduleName, isController);
    }

    private void Scan()
    {
        var text = Source.Text;
        for (var line = 0; line < Source.LineCount; line++)
        {
            var start = LineStart(line);
            var end = line + 1 < Source.LineCount ? LineStart(line + 1) : text.Length;
            if (end - start > MaxLineLength)
            {
                continue;
            }

            var lineText = text[start..end].TrimEnd('\r', '\n');
            foreach (var regex in (ReadOnlySpan<Regex>)[MethodShorthand(), ObjectFunction(), ArrowField()])
            {
                var m = regex.Match(lineText);
                if (m.Success && !Keywords.Contains(m.Groups[1].Value))
                {
                    Methods.Add(new ScriptMethod(m.Groups[1].Value, start + m.Groups[1].Index));
                    break;
                }
            }

            if (Declaration is null && ClassDeclaration().Match(lineText) is { Success: true } cls)
            {
                Declaration = (start + cls.Groups[1].Index, start + cls.Groups[1].Index + cls.Groups[1].Length);
            }
        }

        ScanStrings(text);
        if (Declaration is null)
        {
            foreach (var s in Strings)
            {
                if (s.Callee == "extend" && s.Value == ModuleName)
                {
                    Declaration = (s.Start, s.Start + s.Value.Length);
                    break;
                }
            }
        }

        if (Declaration is null && text.IndexOf("sap.ui.define", StringComparison.Ordinal) is var define and >= 0)
        {
            // A plain AMD module: the module is "declared" by its sap.ui.define call.
            Declaration = (define + 7, define + 13);
        }
    }

    private int LineStart(int line) => Source.LineStart(line);

    /// <summary>Collects string literals (skipping comments; template literals without substitutions only).</summary>
    private void ScanStrings(string text)
    {
        var i = 0;
        var n = text.Length;
        while (i < n)
        {
            var c = text[i];
            if (c == '/' && i + 1 < n && text[i + 1] == '/')
            {
                var nl = text.IndexOf('\n', i);
                i = nl < 0 ? n : nl;
                continue;
            }

            if (c == '/' && i + 1 < n && text[i + 1] == '*')
            {
                var close = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
                i = close < 0 ? n : close + 2;
                continue;
            }

            if (c is not ('\'' or '"' or '`'))
            {
                i++;
                continue;
            }

            var start = i + 1;
            var j = start;
            var escaped = false;
            while (j < n && text[j] != c && (c == '`' || text[j] != '\n'))
            {
                if (text[j] == '\\')
                {
                    escaped = true;
                    j++;
                }
                else if (c == '`' && text[j] == '$' && j + 1 < n && text[j + 1] == '{')
                {
                    escaped = true;
                }

                j++;
            }

            if (j < n && text[j] == c && !escaped && j - start <= 300)
            {
                Strings.Add(new ScriptString(text[start..j], start, Callee(text, i)));
            }

            i = Math.Min(n, j + 1);
        }
    }

    /// <summary>The name of the function whose first argument starts at <paramref name="quote"/> (<c>byId(</c> → <c>byId</c>).</summary>
    private static string? Callee(string text, int quote)
    {
        var k = quote - 1;
        var limit = Math.Max(0, quote - 64);
        while (k >= limit && char.IsWhiteSpace(text[k]))
        {
            k--;
        }

        if (k < limit || text[k] != '(')
        {
            return null;
        }

        k--;
        while (k >= limit && char.IsWhiteSpace(text[k]))
        {
            k--;
        }

        var end = k + 1;
        while (k >= limit && (char.IsLetterOrDigit(text[k]) || text[k] is '_' or '$'))
        {
            k--;
        }

        return end > k + 1 ? text[(k + 1)..end] : null;
    }

    /// <summary>Registers the module, its methods and the fragments a controller uses in the project.</summary>
    public void Register(Ui5Project project)
    {
        project.Artefacts.TryAdd(ModuleName, IsController ? ArtefactKind.Controller : ArtefactKind.Module);
        if (!project.ModuleMembers.TryGetValue(ModuleName, out var members))
        {
            members = new HashSet<string>(StringComparer.Ordinal);
            project.ModuleMembers[ModuleName] = members;
        }

        foreach (var m in OwnMembers)
        {
            members.Add(m.Name);
        }

        if (project.TypeScript is { } ts)
        {
            var file = ts.FileSymbol(RelativePath);
            if (Structure.ClassName is { } className)
            {
                TypeScriptClassSymbol = TypeScriptSymbols.Format(file, (className, Suffix.Type));
            }

            foreach (var m in Structure.Members)
            {
                if (TypeScriptSymbols.MemberSymbol(file, Structure.ClassName, m) is { } symbol)
                {
                    project.LinkedMembers.TryAdd((ModuleName, m.Name), symbol);
                }
            }
        }

        if (Structure.Metadata is { } metadata)
        {
            project.Controls.AddCustom(CustomControl(metadata));
        }
    }

    private Ui5Class CustomControl(CustomMetadata metadata)
    {
        var description = $"Custom control {ControlClassName} ({RelativePath})";
        var control = new Ui5Class(ControlClassName, App.Id, Structure.BaseClassName() ?? "", metadata.DefaultAggregation, false, description);
        foreach (var m in metadata.Members)
        {
            var kind = m.Section switch
            {
                "properties" => MemberKind.Property,
                "events" => MemberKind.Event,
                "aggregations" => MemberKind.Aggregation,
                _ => MemberKind.Association,
            };
            control.Members.TryAdd(m.Name, new Ui5Member(m.Name, kind, kind == MemberKind.Event ? "" : m.Type, m.Multiple, m.Deprecated, "", control, m.Start));
        }

        return control;
    }

    /// <summary>Records fragments named in a controller as used by it (so that handlers in the fragment resolve to it).</summary>
    public void RegisterFragmentOwners(Ui5Project project)
    {
        if (!IsController)
        {
            return;
        }

        foreach (var s in Strings)
        {
            if (project.Artefacts.TryGetValue(s.Value, out var kind) && kind == ArtefactKind.Fragment)
            {
                if (!project.FragmentOwners.TryGetValue(s.Value, out var owners))
                {
                    owners = new HashSet<string>(StringComparer.Ordinal);
                    project.FragmentOwners[s.Value] = owners;
                }

                owners.Add(ModuleName);
            }
        }
    }

    public void Emit(Ui5Project project, DocumentBuilder b)
    {
        var moduleSymbol = project.ModuleSymbol(ModuleName, App);
        if (Declaration is { } decl)
        {
            b.Define(decl.Start, decl.End, moduleSymbol, Kind.Class, (IsController ? "Controller " : "Module ") + ModuleName);
            if (TypeScriptClassSymbol is { } tsClass && Structure.ClassNameRange == decl)
            {
                // The same class as the TypeScript indexer names it; the UI5 controller symbol points to it.
                b.Define(decl.Start, decl.End, tsClass, Kind.Class, $"Class {Structure.ClassName} ({RelativePath})");
                b.Relate(moduleSymbol, tsClass, isReference: true, isDefinition: true);
            }
        }

        var seenMethods = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (name, start, end, isFunction) in OwnMembers)
        {
            if (!seenMethods.Add(name))
            {
                continue;
            }

            var kind = isFunction ? Kind.Method : Kind.Property;
            var documentation = $"{(isFunction ? "Method" : "Member")} {name} of {ModuleName}";
            if (project.LinkedMembers.TryGetValue((ModuleName, name), out var tsSymbol))
            {
                b.Define(start, end, tsSymbol, kind, documentation, displayName: name);
            }
            else
            {
                b.Define(start, end, Ui5Project.MemberSymbol(moduleSymbol, name, isFunction ? Suffix.Method : Suffix.Term), kind, documentation);
            }
        }

        if (Structure.Metadata is { } metadata && project.Controls.IsCustom(ControlClassName) && project.Controls.Class(ControlClassName) is { } control)
        {
            var controlSymbol = project.ModuleSymbol(ControlClassName, App);
            foreach (var m in metadata.Members)
            {
                if (control.Members.TryGetValue(m.Name, out var member) && member.Start == m.Start)
                {
                    b.Define(m.Start, m.End, Ui5Project.MemberSymbol(controlSymbol, m.Name, Suffix.Term), Ui5Project.MemberKindOf(member.Kind), member.Documentation);
                }
            }
        }

        var i18nBundle = App.Model("i18n")?.BundleName ?? App.I18nBundle;
        var ownViews = IsController ? ViewsOf(project).ToList() : [];
        foreach (var s in Strings)
        {
            var (start, end) = (s.Start, s.Start + s.Value.Length);
            if (s.Value.Length == 0 || Declaration?.Start == start)
            {
                continue;
            }

            switch (s.Callee)
            {
                case "byId" when IsController:
                    foreach (var owner in ownViews)
                    {
                        if (project.Ids.TryGetValue(owner.Name, out var ids) && ids.Contains(s.Value))
                        {
                            b.Reference(start, end, Ui5Project.MemberSymbol(project.ArtefactSymbol(owner.Name, owner.Kind, App), s.Value, Suffix.Term), Kind.Field);
                        }
                    }

                    continue;
                case "navTo" or "getRoute" when App.Routes.Contains(s.Value):
                    b.Reference(start, end, Ui5Project.DescriptorSymbol(App, "routes", s.Value), Kind.Event);
                    continue;
                case "getTarget" or "display" when App.Targets.Contains(s.Value):
                    b.Reference(start, end, Ui5Project.DescriptorSymbol(App, "targets", s.Value), Kind.Field);
                    continue;
                case "getModel" when App.Model(s.Value) is { Declared: true }:
                    b.Reference(start, end, Ui5Project.DescriptorSymbol(App, "models", s.Value), Kind.Field);
                    continue;
                case "getText" when project.I18nKeys.TryGetValue(i18nBundle, out var keys) && keys.Contains(s.Value):
                    b.Reference(start, end, project.I18nSymbol(i18nBundle, s.Value, App), Kind.Key);
                    continue;
            }

            if (project.Artefacts.TryGetValue(s.Value, out var kind) && s.Value.Contains('.', StringComparison.Ordinal))
            {
                b.Reference(start, end, project.ArtefactSymbol(s.Value, kind, App), Kind.Class, $"{kind} {s.Value}");
            }
            else if (s.Value.Contains('/', StringComparison.Ordinal) && ModulePath().IsMatch(s.Value) && IsUi5Module(project, s.Value))
            {
                b.Reference(start, end, project.ModuleSymbol(s.Value, App), Kind.Module, "Module " + s.Value);
            }
        }
    }

    /// <summary>Module paths of UI5 libraries (<c>sap/...</c>) and of the project's components.</summary>
    private static bool IsUi5Module(Ui5Project project, string path)
    {
        if (path.StartsWith("sap/", StringComparison.Ordinal))
        {
            return true;
        }

        var dotted = path.Replace('/', '.');
        return project.Apps.Any(a => a.Id.Length > 0 && dotted.StartsWith(a.Id + ".", StringComparison.Ordinal));
    }

    /// <summary>Views using this controller and fragments it owns.</summary>
    private IEnumerable<(string Name, ArtefactKind Kind)> ViewsOf(Ui5Project project)
    {
        foreach (var (view, controller) in project.ViewControllers)
        {
            if (controller == ModuleName)
            {
                yield return (view, ArtefactKind.View);
            }
        }

        foreach (var (fragment, owners) in project.FragmentOwners)
        {
            if (owners.Contains(ModuleName))
            {
                yield return (fragment, ArtefactKind.Fragment);
            }
        }
    }
}
