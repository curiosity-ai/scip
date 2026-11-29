using System.Collections.Immutable;
using ScipSharp.Indexer.Ui5.App;
using ScipSharp.Indexer.Ui5.Binding;
using ScipSharp.Indexer.Ui5.OData;
using ScipSharp.Indexer.Ui5.Text;
using ScipSharp.Indexer.Ui5.Xml;
using Kind = ScipSharp.SymbolInformation.Types.Kind;
using Suffix = ScipSharp.SymbolDescriptor.Types.Suffix;

namespace ScipSharp.Indexer.Ui5.Views;

/// <summary>
/// Emits the occurrences of one XML view or fragment: the view/fragment definition, control classes (from the XML
/// namespace + element name), aggregations (lower-case child elements) and properties/events/associations (attributes)
/// as members of the control class, element id definitions, controller and event handler references, used fragments
/// and views, <c>core:require</c> modules, and binding paths (i18n keys, manifest models, OData entity sets, properties
/// and navigation properties, with binding contexts flowing from aggregation/element bindings to child controls).
/// </summary>
internal sealed class ViewIndexer(Ui5Project project, ViewFile view, DocumentBuilder b)
{
    /// <summary>Event names for which a plain identifier value (<c>press="onPress"</c>) is a controller method.</summary>
    private static readonly HashSet<string> EventNames = new(StringComparer.Ordinal)
    {
        "press", "change", "liveChange", "search", "select", "selectionChange", "itemPress", "navButtonPress", "beforeOpen",
        "afterOpen", "beforeClose", "afterClose", "submit", "suggest", "valueHelpRequest", "tokenUpdate", "delete", "detailPress",
        "updateFinished", "updateStarted", "swipe", "tap", "cellClick", "rowSelectionChange", "sort", "filter", "beforeRebindTable",
        "initialise", "initialized", "open", "close", "toggle", "expand", "collapse", "navigate", "afterNavigate", "beforeNavigate",
        "confirm", "cancel", "finish", "complete", "uploadComplete", "typeMissmatch", "fileSizeExceed", "beforeExport", "dataReceived",
        "dataRequested", "loadItems", "linkPress", "titlePress", "headerPress", "stateChange", "valueStateChange", "itemSelected",
        "menuAction", "defaultAction", "action", "refresh", "selectionFinish", "tokenChange", "afterRendering", "beforeRendering",
        "modelContextChange", "validationError", "parseError", "formatError", "validationSuccess", "listClose", "itemClose",
        "sectionChange", "navigationChange", "stepActivate", "pageChanged", "itemDelete", "rowsUpdated", "dragStart", "drop",
    };

    private readonly AppInfo _app = view.App;

    private sealed record Context(
        string? ParentClass,
        bool ParentIsControl,
        ImmutableDictionary<string, EdmType?> BindingContexts,
        ImmutableDictionary<string, string> Requires);

    public void Emit()
    {
        var root = view.Root;
        var viewSymbol = project.ArtefactSymbol(view.Name, view.Kind, _app);
        b.Define(root.LocalNameStart, root.LocalNameEnd, viewSymbol, Kind.Class, $"{(view.Kind == ArtefactKind.View ? "XML view" : "XML fragment")} {view.Name}");
        XmlWalker.Walk(root, new Context(null, false, ImmutableDictionary<string, EdmType?>.Empty, ImmutableDictionary<string, string>.Empty.WithComparers(StringComparer.Ordinal)), Visit);
    }

    private string ViewSymbol => project.ArtefactSymbol(view.Name, view.Kind, _app);

    /// <summary>The controllers whose methods handlers in this document refer to.</summary>
    private IEnumerable<string> Controllers =>
        view.Kind == ArtefactKind.View
            ? view.ControllerName is { } c ? [c] : []
            : project.FragmentOwners.TryGetValue(view.Name, out var owners) ? owners.Order(StringComparer.Ordinal) : [];

    private Context Visit(XmlElement e, Context ctx)
    {
        var ns = e.NamespaceUri;
        if (!ViewFile.IsUi5Namespace(ns))
        {
            // XHTML, SVG, template:* instructions and unknown namespaces: no UI5 classes, but bindings in attributes count.
            foreach (var a in e.Attributes)
            {
                if (a.NamespaceUri.Length == 0 && BindingParser.LooksLikeBinding(a.Value) && ns == ViewFile.TemplateNamespace)
                {
                    Bindings(a, ctx, out _);
                }
            }

            return ctx;
        }

        var local = e.LocalName;
        if (local.Length == 0)
        {
            return ctx;
        }

        // core:require applies to the element's own attributes too.
        var requires = ctx.Requires;
        foreach (var a in e.Attributes)
        {
            if (a.LocalName == "require" && a.NamespaceUri is ViewFile.CoreNamespace or ViewFile.TemplateNamespace)
            {
                requires = Require(a, requires);
            }
        }

        ctx = ctx with { Requires = requires };
        if (char.IsLower(local[0]))
        {
            // An aggregation of the parent control.
            if (ctx.ParentClass is { } parent)
            {
                b.Reference(e.LocalNameStart, e.LocalNameEnd, Ui5Project.MemberSymbol(parent, local, Suffix.Term), Kind.Property, "Aggregation " + local);
            }

            return ctx with { ParentIsControl = false };
        }

        var className = ns + "." + local;
        var classSymbol = project.ModuleSymbol(className, _app);
        b.Reference(e.LocalNameStart, e.LocalNameEnd, classSymbol, Kind.Class, "UI5 class " + className);
        var contexts = ctx.BindingContexts;
        foreach (var a in e.Attributes)
        {
            Attribute(e, a, className, classSymbol, ctx, ref contexts);
        }

        return ctx with { ParentClass = classSymbol, ParentIsControl = true, BindingContexts = contexts };
    }

    private void Attribute(XmlElement e, XmlAttribute a, string className, string classSymbol, Context ctx, ref ImmutableDictionary<string, EdmType?> contexts)
    {
        if (a.Name == "xmlns" || a.Name.StartsWith("xmlns:", StringComparison.Ordinal))
        {
            return;
        }

        if (a.Prefix.Length > 0)
        {
            // Custom data (app:key="value") and other namespaced attributes: only bindings in their values.
            if (a.NamespaceUri == ViewFile.CustomDataNamespace && BindingParser.LooksLikeBinding(a.Value))
            {
                Bindings(a, ctx, out _);
            }

            return;
        }

        var name = a.Name;
        switch (name)
        {
            case "id":
                if (a.Value.Length > 0 && !BindingParser.LooksLikeBinding(a.Value))
                {
                    var (s, en) = a.SourceRange(0, a.Value.Length);
                    b.Define(s, en, Ui5Project.MemberSymbol(ViewSymbol, a.Value, Suffix.Term), Kind.Field, $"Control id {a.Value} ({className})");
                }

                return;
            case "class":
                return;
            case "binding" or "objectBindings":
                if (Bindings(a, ctx, out var elementBound) && elementBound is { } elementContext)
                {
                    contexts = contexts.SetItem(elementContext.Model, elementContext.Type);
                }

                return;
        }

        b.Reference(a.LocalNameStart, a.NameEnd, Ui5Project.MemberSymbol(classSymbol, name, Suffix.Term), Kind.Property);
        var value = a.Value;
        if (name == "controllerName" && e == view.Root)
        {
            Artefact(a, value, ArtefactKind.Controller);
            return;
        }

        if (name == "viewName" && className is "sap.ui.core.mvc.View" or "sap.ui.core.mvc.XMLView" or "sap.ui.core.mvc.JSView")
        {
            Artefact(a, value.StartsWith("module:", StringComparison.Ordinal) ? value[7..] : value, ArtefactKind.View, value.StartsWith("module:", StringComparison.Ordinal) ? 7 : 0);
            return;
        }

        if (name == "fragmentName" && className == "sap.ui.core.Fragment")
        {
            Artefact(a, value, ArtefactKind.Fragment);
            return;
        }

        var trimmed = value.TrimStart();
        if (trimmed.Length > 0 && trimmed[0] != '{' && (trimmed[0] == '.' || trimmed.StartsWith("cmd:", StringComparison.Ordinal) || trimmed.StartsWith("$controller.", StringComparison.Ordinal)
            || EventNames.Contains(name) || LooksLikeQualifiedHandler(trimmed, ctx)))
        {
            // Event handlers; their arguments can contain bindings: .onPress($event, ${ID}).
            Handlers(a, ctx, name);
            if (BindingParser.LooksLikeBinding(value))
            {
                Bindings(a, ctx, out _);
            }

            return;
        }

        if (BindingParser.LooksLikeBinding(value) && Bindings(a, ctx, out var bound) && bound is { } aggregationContext)
        {
            contexts = contexts.SetItem(aggregationContext.Model, aggregationContext.Type);
        }
    }

    /// <summary><c>Alias.method</c> with a required alias, or a fully qualified <c>my.app.Module.method</c> of a known module.</summary>
    private bool LooksLikeQualifiedHandler(string value, Context ctx)
    {
        var v = value.Trim();
        var dot = v.IndexOf('.', StringComparison.Ordinal);
        if (dot <= 0 || v.Contains(' ', StringComparison.Ordinal))
        {
            return false;
        }

        if (ctx.Requires.ContainsKey(v[..dot]))
        {
            return true;
        }

        var last = v.LastIndexOf('.');
        return project.Artefacts.TryGetValue(v[..last], out var kind) && kind is ArtefactKind.Controller or ArtefactKind.Module;
    }

    /// <summary>A view/fragment/controller name as an attribute value.</summary>
    private void Artefact(XmlAttribute a, string name, ArtefactKind kind, int offset = 0)
    {
        var trimmed = name.Trim();
        if (trimmed.Length == 0 || BindingParser.LooksLikeBinding(trimmed))
        {
            return;
        }

        var start = offset + name.IndexOf(trimmed[0], StringComparison.Ordinal);
        var (s, e) = a.SourceRange(start, start + trimmed.Length);
        b.Reference(s, e, project.ArtefactSymbol(trimmed, kind, _app), Kind.Class, $"{kind} {trimmed}");
    }

    /// <summary><c>core:require="{Alias: 'my/app/Module'}"</c>: references the modules and returns the new alias scope.</summary>
    private ImmutableDictionary<string, string> Require(XmlAttribute a, ImmutableDictionary<string, string> requires)
    {
        if (JsLiteral.ParseAll(a.Value) is not JsObject o)
        {
            return requires;
        }

        foreach (var m in o.Members)
        {
            if (m.Value is JsString module && module.Value.Length > 0)
            {
                var (s, e) = a.SourceRange(module.Offset(0), module.Offset(module.Value.Length - 1) + 1);
                b.Reference(s, e, project.ModuleSymbol(module.Value, _app), Kind.Module, "Module " + module.Value);
                requires = requires.SetItem(m.Key, module.Value);
            }
        }

        return requires;
    }

    /// <summary>
    /// Parses the bindings of a value and references what they resolve to. Returns true with <paramref name="context"/>
    /// set when a single main path resolved to an entity type, which becomes the binding context of child controls.
    /// </summary>
    private bool Bindings(XmlAttribute a, Context ctx, out (string Model, EdmType? Type)? context)
    {
        context = null;
        var result = BindingParser.Parse(a.Value);
        var groupTypes = new Dictionary<int, EdmType?>();
        var groupModels = new Dictionary<int, string>();
        foreach (var p in result.Paths)
        {
            if (p.Role == PathRole.Value)
            {
                var model = p.Model ?? "";
                var type = ResolvePath(a, p, ctx);
                groupTypes[p.Group] = type;
                groupModels[p.Group] = model;
                if (p.Main && type is not null)
                {
                    context = (model, type);
                }

                continue;
            }

            if (groupTypes.GetValueOrDefault(p.Group) is { } baseType && ServiceFor(groupModels.GetValueOrDefault(p.Group)) is { } service)
            {
                ODataPaths.Resolve(service, project.Edm, b, a, p.Start, p.Path, baseType);
            }
        }

        foreach (var f in result.Functions)
        {
            if (f.Role == FunctionRole.Type)
            {
                TypeName(a, f.Name, f.Start, ctx);
            }
            else
            {
                Function(a, f.Name, f.Start, ctx, isEvent: f.Role == FunctionRole.EventHandler);
            }
        }

        return context is not null;
    }

    private EdmxDocument? ServiceFor(string? model) => project.ServiceOf(_app, model);

    private EdmType? ResolvePath(XmlAttribute a, BindingPath p, Context ctx)
    {
        var modelName = p.Model ?? "";
        var model = _app.Model(modelName);
        if (model is null)
        {
            return null;
        }

        if (p.Model is not null && p.ModelStart >= 0 && model.Declared)
        {
            var (ms, me) = a.SourceRange(p.ModelStart, p.ModelStart + p.Model.Length);
            b.Reference(ms, me, Ui5Project.DescriptorSymbol(_app, "models", modelName), Kind.Field, "Model " + modelName);
        }

        if (model.IsResourceModel && model.BundleName is { } bundle)
        {
            var key = p.Path.TrimStart('/');
            if (key.Length > 0 && !key.Contains('{', StringComparison.Ordinal))
            {
                var start = p.Start + (p.Path.Length - key.Length);
                var (ks, ke) = a.SourceRange(start, start + key.Length);
                b.Reference(ks, ke, project.I18nSymbol(bundle, key, _app), Kind.Key, "i18n text " + key);
            }

            return null;
        }

        if (ServiceFor(modelName) is not { } service)
        {
            return null;
        }

        var contextType = ctx.BindingContexts.GetValueOrDefault(modelName);
        return ODataPaths.Resolve(service, project.Edm, b, a, p.Start, p.Path, p.Path.StartsWith('/') ? null : contextType);
    }

    /// <summary><c>type: 'sap.ui.model.type.Currency'</c> or a <c>core:require</c>d alias.</summary>
    private void TypeName(XmlAttribute a, string name, int start, Context ctx)
    {
        var module = ctx.Requires.TryGetValue(name, out var required) ? required : name.Contains('.', StringComparison.Ordinal) ? name : null;
        if (module is null)
        {
            return;
        }

        var (s, e) = a.SourceRange(start, start + name.Length);
        b.Reference(s, e, project.ModuleSymbol(module, _app), Kind.Class, "UI5 type " + module.Replace('/', '.'));
    }

    /// <summary>Event handlers: <c>.onPress</c>, <c>.onPress($event, 'x'); .other</c>, <c>cmd:Save</c>, <c>Alias.method</c>, ...</summary>
    private void Handlers(XmlAttribute a, Context ctx, string attributeName)
    {
        var v = a.Value;
        var i = 0;
        while (i < v.Length)
        {
            // Handlers are separated by ';' outside parentheses and quotes.
            var depth = 0;
            char quote = '\0';
            var end = i;
            for (; end < v.Length; end++)
            {
                var c = v[end];
                if (quote != '\0')
                {
                    if (c == quote)
                    {
                        quote = '\0';
                    }
                }
                else if (c is '\'' or '"')
                {
                    quote = c;
                }
                else if (c == '(')
                {
                    depth++;
                }
                else if (c == ')')
                {
                    depth = Math.Max(0, depth - 1);
                }
                else if (c == ';' && depth == 0)
                {
                    break;
                }
            }

            var start = i;
            while (start < end && char.IsWhiteSpace(v[start]))
            {
                start++;
            }

            var paren = v.IndexOf('(', start, end - start);
            var nameEnd = paren >= 0 ? paren : end;
            while (nameEnd > start && char.IsWhiteSpace(v[nameEnd - 1]))
            {
                nameEnd--;
            }

            if (nameEnd > start)
            {
                Function(a, v[start..nameEnd], start, ctx, isEvent: true, attributeName);
            }

            i = end + 1;
        }
    }

    /// <summary>Resolves a handler/formatter/factory name to a controller method, a required module's function or a command.</summary>
    private void Function(XmlAttribute a, string name, int start, Context ctx, bool isEvent, string? attributeName = null)
    {
        if (name.EndsWith(".bind", StringComparison.Ordinal))
        {
            name = name[..^5];
        }

        var paren = name.IndexOf('(', StringComparison.Ordinal);
        if (paren >= 0)
        {
            name = name[..paren];
        }

        name = name.TrimEnd();
        if (name.Length == 0)
        {
            return;
        }

        if (name.StartsWith("cmd:", StringComparison.Ordinal))
        {
            var command = name[4..];
            if (command.Length > 0)
            {
                Ref(a, start + 4, start + name.Length, Ui5Project.DescriptorSymbol(_app, "commands", command), Kind.Event, "Command " + command);
            }

            return;
        }

        var offset = 0;
        if (name.StartsWith("$controller.", StringComparison.Ordinal))
        {
            offset = "$controller.".Length;
        }
        else if (name.StartsWith('.'))
        {
            offset = 1;
        }

        if (offset > 0)
        {
            var rest = name[offset..];
            if (rest.StartsWith("extension.", StringComparison.Ordinal) && rest.LastIndexOf('.') is var last and > 10)
            {
                // `.extension.my.app.ext.Controller.method`: a method of a controller extension module.
                var module = rest[10..last];
                var method = rest[(last + 1)..];
                Ref(a, start + offset + 10, start + offset + last, project.ModuleSymbol(module, _app), Kind.Class, "Controller extension " + module);
                Ref(a, start + offset + last + 1, start + name.Length, Ui5Project.MemberSymbol(project.ModuleSymbol(module, _app), method, Suffix.Method), Kind.Method);
                return;
            }

            var dot = rest.IndexOf('.', StringComparison.Ordinal);
            var member = dot < 0 ? rest : rest[..dot];
            foreach (var controller in Controllers)
            {
                var symbol = Ui5Project.MemberSymbol(project.ModuleSymbol(controller, _app), member, dot < 0 ? Suffix.Method : Suffix.Term);
                Ref(a, start + offset, start + offset + member.Length, symbol, dot < 0 ? Kind.Method : Kind.Field, $"Member {member} of controller {controller}");
            }

            return;
        }

        var firstDot = name.IndexOf('.', StringComparison.Ordinal);
        if (firstDot > 0 && ctx.Requires.TryGetValue(name[..firstDot], out var required))
        {
            var rest = name[(firstDot + 1)..];
            var memberEnd = rest.IndexOf('.', StringComparison.Ordinal);
            var member = memberEnd < 0 ? rest : rest[..memberEnd];
            var moduleSymbol = project.ModuleSymbol(required, _app);
            Ref(a, start, start + firstDot, moduleSymbol, Kind.Module, "Module " + required);
            Ref(a, start + firstDot + 1, start + firstDot + 1 + member.Length, Ui5Project.MemberSymbol(moduleSymbol, member, Suffix.Method), Kind.Method);
            return;
        }

        var lastDot = name.LastIndexOf('.');
        if (lastDot > 0)
        {
            var module = name[..lastDot];
            if (project.Artefacts.ContainsKey(module) || module.Contains('.', StringComparison.Ordinal))
            {
                var moduleSymbol = project.ModuleSymbol(module, _app);
                Ref(a, start, start + lastDot, moduleSymbol, Kind.Module, "Module " + module);
                Ref(a, start + lastDot + 1, start + name.Length, Ui5Project.MemberSymbol(moduleSymbol, name[(lastDot + 1)..], Suffix.Method), Kind.Method);
            }

            return;
        }

        if (!JsLiteral.IsIdentStart(name[0]) || !name.All(JsLiteral.IsIdentPart))
        {
            return;
        }

        foreach (var controller in Controllers)
        {
            var isKnownMethod = project.ModuleMembers.TryGetValue(controller, out var members) && members.Contains(name);
            if (isEvent && (attributeName is null || EventNames.Contains(attributeName) || isKnownMethod) || !isEvent)
            {
                Ref(a, start, start + name.Length, Ui5Project.MemberSymbol(project.ModuleSymbol(controller, _app), name, Suffix.Method), Kind.Method, $"Method {name} of controller {controller}");
            }
        }
    }

    private void Ref(MappedText text, int start, int end, string symbol, Kind kind, string documentation = "")
    {
        if (end <= start)
        {
            return;
        }

        var (s, e) = text.SourceRange(start, end);
        b.Reference(s, e, symbol, kind, documentation);
    }
}
