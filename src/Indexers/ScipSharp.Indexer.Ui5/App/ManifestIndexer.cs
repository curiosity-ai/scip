using ScipSharp.Indexer.Ui5.Json;
using ScipSharp.Indexer.Ui5.OData;
using ScipSharp.Indexer.Ui5.Text;
using ScipSharp.Indexer.Ui5.Views;
using Kind = ScipSharp.SymbolInformation.Types.Kind;

namespace ScipSharp.Indexer.Ui5.App;

/// <summary>
/// Emits the occurrences of a <c>manifest.json</c> (app descriptor): the component (<c>sap.app/id</c>), data sources,
/// models, routes, targets and commands as definitions; references to views (root view, routing targets), components,
/// libraries, model data sources, route targets, i18n texts (<c>{{key}}</c>), controller extensions, fragments and
/// handlers named by module, and — for Fiori elements targets — the OData entity sets, navigation properties and
/// annotation terms named in <c>options/settings</c>.
/// </summary>
internal sealed class ManifestIndexer(Ui5Project project, AppInfo app, DocumentBuilder b)
{
    private const int MaxDepth = 256;

    public void Emit()
    {
        if (app.Manifest is not JsonObject root)
        {
            return;
        }

        var sapApp = root["sap.app"] as JsonObject;
        if (sapApp?["id"] is JsonString id)
        {
            Define(id, Ui5Project.ComponentSymbol(app), Kind.Class, $"UI5 component {app.Id}" + (app.Version.Length > 0 ? " " + app.Version : ""));
        }

        if (sapApp?["dataSources"] is JsonObject dataSources)
        {
            foreach (var m in dataSources.Members)
            {
                var ds = app.DataSources.GetValueOrDefault(m.Key.Value);
                Define(m.Key, Ui5Project.DescriptorSymbol(app, "dataSources", m.Key.Value), Kind.Field,
                    $"Data source {m.Key.Value}" + (ds is null ? "" : $" ({ds.Type}{(ds.Uri is null ? "" : ", " + ds.Uri)})"));
                if (((m.Value as JsonObject)?["settings"] as JsonObject)?["annotations"] is JsonArray annotations)
                {
                    foreach (var a in annotations.Items.OfType<JsonString>())
                    {
                        Reference(a, Ui5Project.DescriptorSymbol(app, "dataSources", a.Value), Kind.Field);
                    }
                }
            }
        }

        var sapUi5 = root["sap.ui5"] as JsonObject;
        if (sapUi5 is not null)
        {
            SapUi5(sapUi5);
        }

        Generic(root);
    }

    private void SapUi5(JsonObject sapUi5)
    {
        if ((sapUi5["dependencies"] as JsonObject)?["libs"] is JsonObject libs)
        {
            foreach (var lib in libs.Members)
            {
                var name = lib.Key.Value;
                Reference(lib.Key, Symbols.Format(ScipPackage.Ui5(name), Symbols.Module(Symbols.ToModulePath(name) + "/library")), Kind.Library, "UI5 library " + name);
            }
        }

        if ((sapUi5["dependencies"] as JsonObject)?["components"] is JsonObject components)
        {
            foreach (var c in components.Members)
            {
                Reference(c.Key, project.ModuleSymbol(c.Key.Value + ".Component", app), Kind.Class, "UI5 component " + c.Key.Value);
            }
        }

        if (sapUi5["models"] is JsonObject models)
        {
            foreach (var m in models.Members)
            {
                if (m.Key.Value.Length > 0)
                {
                    Define(m.Key, Ui5Project.DescriptorSymbol(app, "models", m.Key.Value), Kind.Field, "Model " + m.Key.Value);
                }

                if (m.Value is JsonObject model)
                {
                    if (model["dataSource"] is JsonString ds)
                    {
                        Reference(ds, Ui5Project.DescriptorSymbol(app, "dataSources", ds.Value), Kind.Field);
                    }

                    if (model["type"] is JsonString type)
                    {
                        Reference(type, project.ModuleSymbol(type.Value, app), Kind.Class, "UI5 class " + type.Value);
                    }
                }
            }
        }

        switch (sapUi5["rootView"])
        {
            case JsonString s:
                Reference(s, project.ViewSymbol(s.Value, app), Kind.Class);
                break;
            case JsonObject o when o["viewName"] is JsonString s:
                Reference(s, project.ViewSymbol(s.Value.StartsWith("module:", StringComparison.Ordinal) ? s.Value[7..] : s.Value, app), Kind.Class);
                break;
        }

        if (sapUi5["commands"] is JsonObject commands)
        {
            foreach (var c in commands.Members)
            {
                Define(c.Key, Ui5Project.DescriptorSymbol(app, "commands", c.Key.Value), Kind.Event, "Command " + c.Key.Value);
            }
        }

        if (((sapUi5["extends"] as JsonObject)?["extensions"] as JsonObject)?["sap.ui.controllerExtensions"] is JsonObject extensions)
        {
            foreach (var ext in extensions.Members)
            {
                // "sap.fe.templates.ObjectPage.ObjectPageController#my.app::ObjectPage": the controller, optionally for one view id.
                var name = ext.Key.Value.Split('#')[0];
                if (name.Length > 0)
                {
                    var (s, e) = ext.Key.Text.SourceRange(0, name.Length);
                    b.Reference(s, e, project.ModuleSymbol(name, app), Kind.Class, "Controller " + name);
                }

                if ((ext.Value as JsonObject)?["controllerName"] is JsonString cn)
                {
                    Reference(cn, project.ModuleSymbol(cn.Value, app), Kind.Class, "Controller " + cn.Value);
                }
            }
        }

        if (sapUi5["routing"] is JsonObject routing)
        {
            Routing(routing);
        }
    }

    private void Routing(JsonObject routing)
    {
        var config = routing["config"] as JsonObject;
        var configPath = Str(config, "viewPath") ?? Str(config, "path");
        if (config?["routerClass"] is JsonString routerClass && routerClass.Value.Contains('.', StringComparison.Ordinal))
        {
            Reference(routerClass, project.ModuleSymbol(routerClass.Value, app), Kind.Class, "UI5 class " + routerClass.Value);
        }

        if (config?["controlId"] is JsonString controlId)
        {
            ControlId(controlId);
        }

        void Route(JsonObject r, JsonString? nameNode)
        {
            if (nameNode is not null)
            {
                Define(nameNode, Ui5Project.DescriptorSymbol(app, "routes", nameNode.Value), Kind.Event, $"Route {nameNode.Value}" + (Str(r, "pattern") is { } p ? $" (pattern \"{p}\")" : ""));
            }

            switch (r["target"])
            {
                case JsonString t:
                    Reference(t, Ui5Project.DescriptorSymbol(app, "targets", t.Value), Kind.Field);
                    break;
                case JsonArray ts:
                    foreach (var t in ts.Items.OfType<JsonString>())
                    {
                        Reference(t, Ui5Project.DescriptorSymbol(app, "targets", t.Value), Kind.Field);
                    }

                    break;
                case JsonObject to:
                    foreach (var t in to.Members)
                    {
                        if (t.Value is JsonObject tobj && tobj["name"] is JsonString tn)
                        {
                            Reference(tn, Ui5Project.DescriptorSymbol(app, "targets", tn.Value), Kind.Field);
                        }
                    }

                    break;
            }
        }

        switch (routing["routes"])
        {
            case JsonArray routes:
                foreach (var r in routes.Items.OfType<JsonObject>())
                {
                    Route(r, r["name"] as JsonString);
                }

                break;
            case JsonObject routes:
                foreach (var m in routes.Members)
                {
                    if (m.Value is JsonObject r)
                    {
                        Route(r, r["name"] as JsonString ?? m.Key);
                    }
                }

                break;
        }

        if (routing["targets"] is not JsonObject targets)
        {
            return;
        }

        foreach (var t in targets.Members)
        {
            Define(t.Key, Ui5Project.DescriptorSymbol(app, "targets", t.Key.Value), Kind.Field, "Routing target " + t.Key.Value);
            if (t.Value is not JsonObject target)
            {
                continue;
            }

            var type = Str(target, "type") ?? Str(config, "type") ?? "View";
            var path = Str(target, "viewPath") ?? Str(target, "path") ?? configPath;
            if ((target["viewName"] ?? target["name"]) is JsonString viewName)
            {
                if (type == "Component")
                {
                    Reference(viewName, project.ModuleSymbol(viewName.Value + ".Component", app), Kind.Class, "UI5 component " + viewName.Value);
                }
                else
                {
                    var full = viewName.Value.StartsWith("module:", StringComparison.Ordinal) ? viewName.Value[7..]
                        : path is { Length: > 0 } ? path + "." + viewName.Value : viewName.Value;
                    Reference(viewName, project.ViewSymbol(full, app), Kind.Class);
                }
            }

            if (target["parent"] is JsonString parent)
            {
                Reference(parent, Ui5Project.DescriptorSymbol(app, "targets", parent.Value), Kind.Field);
            }

            if (target["controlId"] is JsonString targetControlId)
            {
                ControlId(targetControlId);
            }

            if ((target["options"] as JsonObject)?["settings"] is JsonObject settings)
            {
                FioriElementsSettings(settings);
            }
        }
    }

    /// <summary>The container control of routing targets: an element id of the root view.</summary>
    private void ControlId(JsonString controlId)
    {
        if (app.RootView is { } rootView && project.Ids.TryGetValue(rootView, out var ids) && ids.Contains(controlId.Value))
        {
            Reference(controlId, Ui5Project.MemberSymbol(project.ViewSymbol(rootView, app), controlId.Value, SymbolDescriptor.Types.Suffix.Term), Kind.Field);
        }
    }

    /// <summary>Fiori elements page settings: <c>entitySet</c>/<c>contextPath</c>, <c>navigation</c> and <c>controlConfiguration</c>.</summary>
    private void FioriElementsSettings(JsonObject settings)
    {
        var service = project.ServiceOf(app, "");
        EdmType? pageType = null;
        if (service is not null)
        {
            if (settings["entitySet"] is JsonString es)
            {
                pageType = ResolveEntitySet(service, es);
            }

            if (settings["contextPath"] is JsonString cp)
            {
                pageType = ODataPaths.Resolve(service, project.Edm, b, cp.Text, 0, cp.Value, null) ?? pageType;
            }
        }

        if (settings["navigation"] is JsonObject navigation)
        {
            foreach (var nav in navigation.Members)
            {
                if (service is not null && pageType is not null)
                {
                    ODataPaths.Resolve(service, project.Edm, b, nav.Key.Text, 0, nav.Key.Value, pageType);
                }

                if (((nav.Value as JsonObject)?["detail"] as JsonObject)?["route"] is JsonString route)
                {
                    Reference(route, Ui5Project.DescriptorSymbol(app, "routes", route.Value), Kind.Event);
                }
            }
        }

        if (settings["controlConfiguration"] is JsonObject controls && service is not null)
        {
            foreach (var c in controls.Members)
            {
                AnnotationKey(service, c.Key, pageType);
            }
        }
    }

    private EdmType? ResolveEntitySet(EdmxDocument service, JsonString es)
    {
        if (service.FindEntitySet(project.Edm, es.Value) is not { } found)
        {
            return null;
        }

        Reference(es, ODataSymbols.Member(found.Container, es.Value), Kind.Field);
        return project.Edm.Type(found.Set.EntityType);
    }

    /// <summary><c>"to_Booking/@com.sap.vocabularies.UI.v1.LineItem#Q"</c>: navigation path plus annotation term.</summary>
    private void AnnotationKey(EdmxDocument service, JsonString key, EdmType? pageType)
    {
        var v = key.Value;
        var at = v.IndexOf('@', StringComparison.Ordinal);
        if (at < 0)
        {
            return;
        }

        var type = pageType;
        if (at > 0 && pageType is not null)
        {
            type = ODataPaths.Resolve(service, project.Edm, b, key.Text, 0, v[..(at - 1)], pageType);
        }

        var hash = v.IndexOf('#', at);
        var termName = hash < 0 ? v[(at + 1)..] : v[(at + 1)..hash];
        if (service.Resolve(termName) is not { } term)
        {
            return;
        }

        var (s, e) = key.Text.SourceRange(at + 1, at + 1 + termName.Length);
        b.Reference(s, e, ODataSymbols.Term(term), Kind.Property, "Term " + term);
        if (type is not null)
        {
            var (fs, fe) = key.Text.SourceRange(at, v.Length);
            b.Reference(fs, fe, ODataSymbols.Annotation(ODataSymbols.Type(type.Name), term, hash < 0 ? null : v[(hash + 1)..]), Kind.Property);
        }
    }

    /// <summary>
    /// Every string of the descriptor: <c>{{key}}</c> i18n texts, and names of views, fragments, controllers and
    /// module functions (<c>my.app.ext.Handler.onPress</c>) that exist in the project.
    /// </summary>
    private void Generic(JsonNode root)
    {
        var stack = new Stack<(JsonNode Node, int Depth)>();
        stack.Push((root, 0));
        while (stack.Count > 0)
        {
            var (node, depth) = stack.Pop();
            if (depth > MaxDepth)
            {
                continue;
            }

            switch (node)
            {
                case JsonObject o:
                    for (var i = o.Members.Count - 1; i >= 0; i--)
                    {
                        stack.Push((o.Members[i].Value, depth + 1));
                    }

                    break;
                case JsonArray a:
                    for (var i = a.Items.Count - 1; i >= 0; i--)
                    {
                        stack.Push((a.Items[i], depth + 1));
                    }

                    break;
                case JsonString s:
                    GenericString(s);
                    break;
            }
        }
    }

    private void GenericString(JsonString s)
    {
        var v = s.Value;
        var i = 0;
        while ((i = v.IndexOf("{{", i, StringComparison.Ordinal)) >= 0)
        {
            var end = v.IndexOf("}}", i + 2, StringComparison.Ordinal);
            if (end < 0)
            {
                break;
            }

            var key = v[(i + 2)..end];
            if (key.Length > 0 && !key.Contains('{', StringComparison.Ordinal))
            {
                var (ks, ke) = s.Text.SourceRange(i + 2, end);
                b.Reference(ks, ke, project.I18nSymbol(app.I18nBundle, key, app), Kind.Key, "i18n text " + key);
            }

            i = end + 2;
        }

        if (v.Length == 0 || v.Length > 300 || !v.Contains('.', StringComparison.Ordinal) || v.Contains(' ', StringComparison.Ordinal))
        {
            return;
        }

        if (project.Artefacts.TryGetValue(v, out var kind))
        {
            Reference(s, project.ArtefactSymbol(v, kind, app), Kind.Class, $"{kind} {v}");
            return;
        }

        var last = v.LastIndexOf('.');
        if (last > 0 && project.Artefacts.TryGetValue(v[..last], out var moduleKind) && moduleKind is ArtefactKind.Controller or ArtefactKind.Module)
        {
            var module = project.ModuleSymbol(v[..last], app);
            var (ms, me) = s.Text.SourceRange(0, last);
            b.Reference(ms, me, module, Kind.Class);
            var (fs, fe) = s.Text.SourceRange(last + 1, v.Length);
            b.Reference(fs, fe, Ui5Project.MemberSymbol(module, v[(last + 1)..], SymbolDescriptor.Types.Suffix.Method), Kind.Method);
        }
    }

    private static string? Str(JsonObject? o, string key) => (o?[key] as JsonString)?.Value;

    private void Define(JsonString node, string symbol, Kind kind, string documentation)
    {
        var (s, e) = node.Text.SourceRange(0, node.Value.Length);
        b.Define(s, e, symbol, kind, documentation);
    }

    private void Reference(JsonString node, string symbol, Kind kind, string documentation = "")
    {
        if (node.Value.Length == 0)
        {
            return;
        }

        var (s, e) = node.Text.SourceRange(0, node.Value.Length);
        b.Reference(s, e, symbol, kind, documentation);
    }
}
