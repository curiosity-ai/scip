using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Kind = ScipSharp.SymbolInformation.Types.Kind;

namespace ScipSharp.Indexer.DotNet.Xaml;

/// <summary>
/// Emits the occurrences of one XAML file. Every symbol that has a Roslyn counterpart goes through
/// <see cref="ScipDocumentIndexer"/>, so it is spelled exactly as in the C# documents:
/// <list type="bullet">
/// <item><c>x:Class</c>: a definition of the (partial) code-behind class, as each C# partial declaration is; the
/// <c>x:Class</c> attribute name defines the generated <c>InitializeComponent</c>.</item>
/// <item><c>x:Name</c>/<c>Name</c>: a definition of the generated field (<see cref="XamlProject"/> adds it to the
/// compilation when the XAML build tasks have not); names inside templates and on the root are document-local.</item>
/// <item>element names, property elements, attributes (attached ones too), event handlers, markup extensions,
/// <c>x:Type</c>, <c>x:Static</c>, <c>TargetType</c>, <c>Setter Property</c>, Avalonia selectors, binding paths
/// (<c>{Binding}</c> against <c>x:DataType</c>/<c>d:DataContext</c>/<c>Design.DataContext</c>, <c>{x:Bind}</c> against the
/// code-behind class), <c>ElementName</c>: references.</item>
/// <item><c>x:Key</c> and <c>StaticResource</c>/<c>DynamicResource</c>/<c>ThemeResource</c>: definitions and references of
/// resource-key symbols (<see cref="XamlResources"/>).</item>
/// </list>
/// </summary>
internal sealed class XamlFileIndexer
{
    private readonly XamlAnalysis _analysis;
    private readonly ScipDocumentIndexer _indexer;
    private readonly XamlResources _resources;
    private readonly Func<ISymbol, bool> _isGenerated;
    private readonly XamlDocument _document;
    private readonly Dictionary<string, (ISymbol? Symbol, string? Local, XamlType? Type)> _names = new(StringComparer.Ordinal);
    private readonly HashSet<string> _described = new(StringComparer.Ordinal);
    private readonly Dictionary<XamlElement, string?> _targetNames = new(ReferenceEqualityComparer.Instance);

    public XamlFileIndexer(XamlAnalysis analysis, ScipDocumentIndexer indexer, XamlResources resources, Func<ISymbol, bool> isGenerated)
    {
        _analysis = analysis;
        _indexer = indexer;
        _resources = resources;
        _isGenerated = isGenerated;
        _document = analysis.File.Document;
    }

    private XamlTypeResolver Resolver => _analysis.Resolver;

    private INamedTypeSymbol? ClassType => _analysis.ClassType;

    public void Index()
    {
        foreach (var named in _analysis.Names)
        {
            if (_names.ContainsKey(named.Name))
            {
                continue;
            }

            ISymbol? field = null;
            if (named.GeneratesField && ClassType is not null)
            {
                field = ClassType.GetMembers(named.Name).FirstOrDefault(m => m is IFieldSymbol or IPropertySymbol);
            }

            _names[named.Name] = field is not null ? (field, null, named.Type) : (null, _indexer.NewLocal().Value, named.Type);
        }

        // Document order, iteratively (elements may nest arbitrarily deep).
        var stack = new Stack<XamlElement>();
        for (var i = _document.Roots.Count - 1; i >= 0; i--)
        {
            stack.Push(_document.Roots[i]);
        }

        while (stack.Count > 0)
        {
            var element = stack.Pop();
            if (_analysis.Infos.TryGetValue(element, out var info))
            {
                IndexElement(element, info);
            }

            for (var i = element.Children.Count - 1; i >= 0; i--)
            {
                stack.Push(element.Children[i]);
            }
        }
    }

    private void IndexElement(XamlElement element, XamlElementInfo info)
    {
        var name = element.Name;
        if (element.IsPropertyElement)
        {
            var dot = name.LocalName.LastIndexOf('.');
            var owner = name.LocalName[..dot];
            var property = name.LocalName[(dot + 1)..];
            foreach (var start in TagStarts(element))
            {
                Type(info.Type, start, owner.Length);
                Member(info.Type, property, start + dot + 1, attached: info.Type?.Symbol is { } o && info.ObjectType?.Symbol is { } t && !IsSameOrBase(t, o), handler: null);
            }
        }
        else
        {
            foreach (var start in TagStarts(element))
            {
                Type(info.Type, start, name.LocalName.Length);
            }
        }

        foreach (var attribute in element.Attributes)
        {
            IndexAttribute(element, info, attribute);
        }
    }

    /// <summary>The offsets of the local name in the start tag and (when present) in the end tag.</summary>
    private static IEnumerable<int> TagStarts(XamlElement element)
    {
        yield return element.Name.LocalStart;
        if (element.EndTagNameStart >= 0)
        {
            yield return element.Name.Prefix.Length == 0 ? element.EndTagNameStart : element.EndTagNameStart + element.Name.Prefix.Length + 1;
        }
    }

    private void IndexAttribute(XamlElement element, XamlElementInfo info, XamlAttribute attribute)
    {
        var scope = info.Scope;
        var (prefix, local) = (attribute.Name.Prefix, attribute.Name.LocalName);
        if ((prefix.Length == 0 && local == "xmlns") || prefix is "xmlns" or "xml")
        {
            return;
        }

        if (prefix.Length > 0)
        {
            if (prefix == scope.XPrefix)
            {
                Directive(element, info, attribute);
                return;
            }

            if (prefix == scope.DesignPrefix)
            {
                if (local == "DataContext")
                {
                    Value(element, info, attribute, null);
                }

                return;
            }

            if (scope.Namespaces.GetValueOrDefault(prefix) is null or XamlFrameworks.MarkupCompatibility || !local.Contains('.', StringComparison.Ordinal))
            {
                return;
            }
        }

        if (element.IsPropertyElement)
        {
            return;
        }

        // Owner.Member (an attached property or event, or a member qualified by its type) or a member of the element's type.
        XamlType? owner;
        string member;
        int memberStart;
        var attached = false;
        var dot = local.LastIndexOf('.');
        if (dot >= 0)
        {
            var ownerName = local[..dot];
            owner = _analysis.ResolveType(scope.Namespaces, prefix, ownerName);
            Type(owner, attribute.Name.LocalStart, ownerName.Length);
            member = local[(dot + 1)..];
            memberStart = attribute.Name.LocalStart + dot + 1;
            attached = owner?.Symbol is { } o && info.ObjectType?.Symbol is { } t ? !IsSameOrBase(t, o) : owner != info.ObjectType;
        }
        else
        {
            owner = info.ObjectType;
            member = local;
            memberStart = attribute.Name.LocalStart;
        }

        // An identifier naming a method of the code-behind class is an event handler.
        var value = attribute.Value.Trim();
        var handler = ClassType is not null && XamlAnalysis.IsIdentifier(value) ? XamlTypeResolver.FindMethod(ClassType, value) : null;
        var resolved = Member(owner, member, memberStart, attached, handler);
        if (handler is not null && (resolved is IEventSymbol || (resolved is IFieldSymbol { Name: var field } && field.EndsWith("Event", StringComparison.Ordinal)) || (resolved is null && owner?.Symbol is null)))
        {
            Symbol(handler, TrimmedStart(attribute), value.Length);
            return;
        }

        if (prefix.Length == 0 && local == "Name")
        {
            NameDefinition(attribute);
            return;
        }

        Value(element, info, attribute, member);
    }

    /// <summary>The <c>x:</c> directives.</summary>
    private void Directive(XamlElement element, XamlElementInfo info, XamlAttribute attribute)
    {
        var value = attribute.Value.Trim();
        var start = TrimmedStart(attribute);
        switch (attribute.Name.LocalName)
        {
            case "Class" when ReferenceEquals(element, _document.Root):
                ClassDefinition(attribute, value, start);
                break;
            case "Name":
                NameDefinition(attribute);
                break;
            case "Key":
                if (value.StartsWith('{'))
                {
                    Value(element, info, attribute, null);
                }
                else if (value.Length > 0)
                {
                    KeyDefinition(element, value, start);
                }

                break;
            case "DataType":
                if (value.StartsWith('{'))
                {
                    Value(element, info, attribute, null);
                }
                else
                {
                    TypeName(info.Scope, value, start);
                }

                break;
            case "TypeArguments":
                var offset = 0;
                foreach (var argument in value.Split(','))
                {
                    var leading = argument.Length - argument.TrimStart().Length;
                    TypeName(info.Scope, argument.Trim(), start + offset + leading);
                    offset += argument.Length + 1;
                }

                break;
        }
    }

    private void ClassDefinition(XamlAttribute attribute, string value, int start)
    {
        var dot = value.LastIndexOf('.');
        var nameStart = start + dot + 1;
        var nameLength = value.Length - dot - 1;
        if (ClassType is not null)
        {
            _indexer.VisitOccurrence(ClassType, Position(nameStart), Position(nameStart + nameLength), isDefinition: true);

            // The generated InitializeComponent is defined by the XAML it loads; anchor it on the x:Class attribute name.
            foreach (var method in ClassType.GetMembers("InitializeComponent"))
            {
                if (method is IMethodSymbol && _isGenerated(method))
                {
                    var nameOffset = attribute.Name.Start;
                    _indexer.VisitOccurrence(method, Position(nameOffset), Position(nameOffset + attribute.Name.ToString().Length), isDefinition: true);
                }
            }

            return;
        }

        if (!XamlAnalysis.IsIdentifier(value[(dot + 1)..]))
        {
            return;
        }

        // No code-behind: the class is the XAML compiler's alone. Name it as an index-local source type.
        var owner = ScipSymbol.IndexLocalPackage;
        var clrNamespace = dot < 0 ? "" : value[..dot];
        var innermost = clrNamespace[(clrNamespace.LastIndexOf('.') + 1)..];
        if (innermost.Length > 0)
        {
            owner = ScipSymbol.Global(owner, new SymbolDescriptor { Name = innermost, Suffix = SymbolDescriptor.Types.Suffix.Namespace });
        }

        var symbol = ScipSymbol.Global(owner, new SymbolDescriptor { Name = value[(dot + 1)..], Suffix = SymbolDescriptor.Types.Suffix.Type }).Value;
        _indexer.AddOccurrence(symbol, Position(nameStart), Position(nameStart + nameLength), isDefinition: true);
        Describe(symbol, Kind.Class, $"```cs\npartial class {value}\n```");
    }

    private void NameDefinition(XamlAttribute attribute)
    {
        var name = attribute.Value.Trim();
        if (!_names.TryGetValue(name, out var target))
        {
            return;
        }

        var start = TrimmedStart(attribute);
        if (target.Symbol is not null)
        {
            _indexer.VisitOccurrence(target.Symbol, Position(start), Position(start + name.Length), isDefinition: true);
        }
        else if (target.Local is not null)
        {
            _indexer.AddOccurrence(target.Local, Position(start), Position(start + name.Length), isDefinition: true);
            Describe(target.Local, Kind.Variable, $"```cs\n{target.Type?.FullName ?? "object"} {name}\n```");
        }
    }

    private XamlType? NameReference(string name, int start)
    {
        if (!_names.TryGetValue(name, out var target))
        {
            return null;
        }

        if (target.Symbol is not null)
        {
            _indexer.VisitOccurrence(target.Symbol, Position(start), Position(start + name.Length), isDefinition: false);
        }
        else if (target.Local is not null)
        {
            _indexer.AddOccurrence(target.Local, Position(start), Position(start + name.Length), isDefinition: false);
        }

        return target.Type;
    }

    private void KeyDefinition(XamlElement element, string key, int start)
    {
        var symbol = _resources.Symbol(_analysis.File, key);
        if (symbol is null)
        {
            return;
        }

        _indexer.AddOccurrence(symbol, Position(start), Position(start + key.Length), isDefinition: true);
        Describe(symbol, Kind.Key, $"```xml\n<{element.Name} x:Key=\"{key}\">\n```");
    }

    private void KeyReference(string key, int start)
    {
        if (_resources.Symbol(_analysis.File, key) is { } symbol)
        {
            _indexer.AddOccurrence(symbol, Position(start), Position(start + key.Length), isDefinition: false);
        }
    }

    private void Describe(string symbol, Kind kind, string documentation)
    {
        if (_described.Add(symbol))
        {
            _indexer.AddSymbolInformation(new SymbolInformation { Symbol = symbol, Kind = kind, Documentation = { documentation } });
        }
    }

    /// <summary>An attribute value: a markup extension, or plain text that names a type, member, key, name or method.</summary>
    private void Value(XamlElement element, XamlElementInfo info, XamlAttribute attribute, string? member)
    {
        var value = attribute.Value.Trim();
        var start = TrimmedStart(attribute);
        if (value.StartsWith('{'))
        {
            if (MarkupExtension.Parse(value, start) is { } extension)
            {
                Extension(element, info, extension);
            }

            return;
        }

        var scope = info.Scope;
        var elementName = element.Name.LocalName;
        switch (member)
        {
            case "TargetType":
            case "DataType" when info.IsTemplate:
            case "AncestorType":
                TypeName(scope, value, start);
                break;
            case "Property" when elementName is "Setter" or "Trigger" or "Condition" or "MultiTrigger" or "EventTrigger":
                PropertyPath(scope, SetterTarget(element, scope), value, start);
                break;
            case "Event" when elementName is "EventSetter" or "EventTrigger":
                PropertyPath(scope, scope.TargetType, value, start);
                break;
            case "RoutedEvent":
                PropertyPath(scope, info.ObjectType ?? scope.TargetType, value, start);
                break;
            case "Handler" when elementName == "EventSetter" && ClassType is not null:
                if (XamlTypeResolver.FindMethod(ClassType, value) is { } method)
                {
                    Symbol(method, start, value.Length);
                }

                break;
            case "Selector" when _analysis.File.Dialect == XamlDialect.Avalonia:
                foreach (var (qualified, offset) in XamlAnalysis.SelectorTypes(attribute.Value, attribute.ValueStart))
                {
                    var bar = qualified.IndexOf('|');
                    var type = _analysis.ResolveQualified(scope.Namespaces, qualified, '|');
                    Type(type, offset + bar + 1, qualified.Length - bar - 1);
                }

                break;
            case "TargetName" or "ElementName" or "SourceName":
                NameReference(value, start);
                break;
            case "Path" when elementName is "Binding" or "CompiledBinding":
                BindingPath(scope, scope.DataType, value, start, isBind: false);
                break;
            case "ResourceKey" when elementName is "StaticResource" or "DynamicResource" or "ThemeResource":
                KeyReference(value, start);
                break;
        }
    }

    /// <summary>The type a <c>Setter</c>/<c>Trigger</c> property belongs to: its <c>TargetName</c>'s element, else the style's target type.</summary>
    private XamlType? SetterTarget(XamlElement element, XamlScope scope)
    {
        // Looked up once per element: an element with many attributes must not cost attributes².
        if (!_targetNames.TryGetValue(element, out var targetName))
        {
            targetName = element.Attribute("", "TargetName")?.Value.Trim();
            _targetNames[element] = targetName;
        }

        return targetName is not null && _names.TryGetValue(targetName, out var named) ? named.Type : scope.TargetType;
    }

    private void Extension(XamlElement element, XamlElementInfo info, MarkupExtension extension)
    {
        var scope = info.Scope;
        var prefix = extension.TypeName.Prefix;
        var name = extension.TypeName.LocalName;
        var uri = scope.Namespaces.GetValueOrDefault(prefix);
        if (prefix.Length > 0 && prefix == scope.XPrefix)
        {
            switch (name)
            {
                case "Type":
                    if ((extension.ArgumentOrFirst("TypeName") ?? extension.Argument("Type")) is { Extension: null } type)
                    {
                        TypeName(scope, type.Text, type.Start);
                    }

                    break;
                case "Static":
                    if (extension.ArgumentOrFirst("Member") is { Extension: null } member)
                    {
                        StaticMember(scope, member.Text, member.Start);
                    }

                    break;
                case "Bind":
                    if (extension.ArgumentOrFirst("Path") is { Extension: null } path)
                    {
                        BindingPath(scope, scope.BindType, path.Text, path.Start, isBind: true);
                    }

                    break;
                case "Reference":
                    if (extension.ArgumentOrFirst("Name") is { Extension: null } reference)
                    {
                        NameReference(reference.Text, reference.Start);
                    }

                    break;
            }
        }
        else if (uri is not null && uri != XamlFrameworks.MarkupCompatibility)
        {
            var type = prefix == scope.DesignPrefix
                ? null
                : _analysis.ResolveType(scope.Namespaces, prefix, name + "Extension", fallback: false)
                  ?? _analysis.ResolveType(scope.Namespaces, prefix, name, fallback: false);
            Type(type, extension.TypeName.LocalStart, name.Length);

            switch (name)
            {
                case "Binding" or "CompiledBinding" or "MultiBinding":
                    var source = BindingSource(element, info, extension);
                    if (extension.ArgumentOrFirst("Path") is { Extension: null } path)
                    {
                        BindingPath(scope, source, path.Text, path.Start, isBind: false);
                    }

                    break;
                case "TemplateBinding":
                    if (extension.ArgumentOrFirst("Property") is { Extension: null } property)
                    {
                        PropertyPath(scope, scope.TargetType, property.Text, property.Start);
                    }

                    break;
                case "StaticResource" or "DynamicResource" or "ThemeResource":
                    if (extension.ArgumentOrFirst("ResourceKey") is { Extension: null } key)
                    {
                        KeyReference(key.Text, key.Start);
                    }

                    break;
                case "DesignInstance":
                    if (extension.ArgumentOrFirst("Type") is { Extension: null } designType)
                    {
                        TypeName(scope, designType.Text, designType.Start);
                    }

                    break;
                case "RelativeSource":
                    if (extension.Argument("AncestorType") is { Extension: null } ancestor)
                    {
                        TypeName(scope, ancestor.Text, ancestor.Start);
                    }

                    break;
            }

            // Named arguments set properties of the extension (Binding.Mode, Binding.Converter, ...).
            if (type?.Symbol is { } extensionType)
            {
                foreach (var argument in extension.Named)
                {
                    if (Resolver.FindMember(extensionType, argument.Key) is { } argumentMember)
                    {
                        Symbol(argumentMember, argument.KeyStart, argument.Key.Length);
                    }
                }
            }
        }

        foreach (var value in extension.Positional)
        {
            if (value.Extension is { } nested)
            {
                Extension(element, info, nested);
            }
        }

        foreach (var argument in extension.Named)
        {
            if (argument.Value.Extension is { } nested)
            {
                Extension(element, info, nested);
            }
        }
    }

    /// <summary>What a binding's path starts from: <c>ElementName</c>, <c>RelativeSource</c>, <c>DataType</c>, else the data type in scope.</summary>
    private XamlType? BindingSource(XamlElement element, XamlElementInfo info, MarkupExtension binding)
    {
        var scope = info.Scope;
        if (binding.Argument("ElementName") is { Extension: null } elementName)
        {
            return NameReference(elementName.Text, elementName.Start);
        }

        if (binding.Argument("RelativeSource") is { } relative)
        {
            if (relative.Extension is not { } relativeSource)
            {
                return null;
            }

            if (relativeSource.Argument("AncestorType") is { } ancestor)
            {
                return ancestor.Extension is { } typeExtension
                    ? _analysis.TypeOfExtension(scope.Namespaces, typeExtension)
                    : _analysis.ResolveQualified(scope.Namespaces, ancestor.Text);
            }

            return (relativeSource.ArgumentOrFirst("Mode")?.Text) switch
            {
                "Self" => info.ObjectType,
                "TemplatedParent" => scope.TargetType,
                _ => null,
            };
        }

        if (binding.Argument("Source") is not null)
        {
            return null;
        }

        if (binding.Argument("DataType") is { } dataType)
        {
            return dataType.Extension is { } typeExtension
                ? _analysis.TypeOfExtension(scope.Namespaces, typeExtension)
                : TypeName(scope, dataType.Text, dataType.Start);
        }

        _ = element;
        return scope.DataType;
    }

    /// <summary>
    /// A binding path (<c>Customer.Address.City</c>, <c>Items[0].Name</c>, <c>(Grid.Row)</c>, Avalonia's <c>!IsBusy</c> and
    /// <c>#okButton.Content</c>): each segment is a member of the previous one's type; resolution stops at the first segment
    /// it cannot follow. <c>x:Bind</c> paths also reach fields and methods of the code-behind class.
    /// </summary>
    private void BindingPath(XamlScope scope, XamlType? source, string path, int start, bool isBind, int depth = 0)
    {
        var current = source?.Symbol;
        var i = 0;
        while (i < path.Length && path[i] is '!' or ' ')
        {
            i++;
        }

        if (i < path.Length && path[i] == '#')
        {
            var nameStart = ++i;
            while (i < path.Length && (char.IsLetterOrDigit(path[i]) || path[i] == '_'))
            {
                i++;
            }

            current = NameReference(path[nameStart..i], start + nameStart)?.Symbol;
            if (i >= path.Length || path[i] != '.')
            {
                return;
            }

            i++;
        }

        while (i < path.Length)
        {
            if (path[i] == '(')
            {
                // An attached property: (Grid.Row) or (local:Behaviors.IsEnabled).
                var close = path.IndexOf(')', i);
                if (close < 0)
                {
                    return;
                }

                var inner = path[(i + 1)..close];
                var resolved = PropertyPath(scope, null, inner.Trim(), start + i + 1 + (inner.Length - inner.TrimStart().Length));
                current = resolved is null ? null : XamlTypeResolver.MemberType(resolved);
                i = close + 1;
            }
            else
            {
                var segmentStart = i;
                while (i < path.Length && (char.IsLetterOrDigit(path[i]) || path[i] == '_'))
                {
                    i++;
                }

                if (i == segmentStart || current is null)
                {
                    return;
                }

                var segment = path[segmentStart..i];
                ISymbol? member = Resolver.FindMember(current, segment);
                if (member is null && isBind)
                {
                    member = XamlTypeResolver.FindMethod(current, segment);
                }

                if (member is null)
                {
                    return;
                }

                Symbol(member, start + segmentStart, segment.Length);
                if (member is IMethodSymbol)
                {
                    // An x:Bind function: each argument is a path from the bind root (nested calls to a bounded depth).
                    if (i < path.Length && path[i] == '(' && depth < MarkupExtension.MaxDepth)
                    {
                        BindFunctionArguments(scope, path, start, i, depth);
                    }

                    return;
                }

                current = XamlTypeResolver.MemberType(member);
            }

            if (i >= path.Length || path[i] != '.')
            {
                return;
            }

            i++;
        }
    }

    private void BindFunctionArguments(XamlScope scope, string path, int start, int open, int depth)
    {
        var nesting = 0;
        var argumentStart = open + 1;
        for (var j = open; j < path.Length; j++)
        {
            var c = path[j];
            if (c == '(')
            {
                nesting++;
            }
            else if (c is ',' or ')' && nesting == 1)
            {
                var argument = path[argumentStart..j];
                var leading = argument.Length - argument.TrimStart().Length;
                if (argument.Trim().Length > 0)
                {
                    BindingPath(scope, scope.BindType, argument.Trim(), start + argumentStart + leading, isBind: true, depth + 1);
                }

                argumentStart = j + 1;
                if (c == ')')
                {
                    return;
                }
            }
            else if (c == ')')
            {
                nesting--;
            }
        }
    }

    /// <summary><c>Member</c> of <paramref name="target"/>, or <c>Owner.Member</c> (an attached property): emits and returns the member.</summary>
    private ISymbol? PropertyPath(XamlScope scope, XamlType? target, string text, int start)
    {
        var dot = text.LastIndexOf('.');
        if (dot < 0)
        {
            return XamlAnalysis.IsIdentifier(text) ? Member(target, text, start, attached: false, handler: null) : null;
        }

        var ownerText = text[..dot];
        var owner = _analysis.ResolveQualified(scope.Namespaces, ownerText);
        var colon = ownerText.IndexOf(':');
        Type(owner, start + colon + 1, ownerText.Length - colon - 1);
        var member = text[(dot + 1)..];
        var attached = owner?.Symbol is { } o && target?.Symbol is { } t ? !IsSameOrBase(t, o) : true;
        return XamlAnalysis.IsIdentifier(member) ? Member(owner, member, start + dot + 1, attached, handler: null) : null;
    }

    /// <summary><c>{x:Static local:Constants.Title}</c>: the type, then the static member.</summary>
    private void StaticMember(XamlScope scope, string text, int start)
    {
        var dot = text.LastIndexOf('.');
        if (dot < 0)
        {
            return;
        }

        var ownerText = text[..dot];
        var owner = _analysis.ResolveQualified(scope.Namespaces, ownerText);
        var colon = ownerText.IndexOf(':');
        Type(owner, start + colon + 1, ownerText.Length - colon - 1);
        var member = text[(dot + 1)..];
        if (owner?.Symbol is { } type)
        {
            if (Resolver.FindMember(type, member) is { } symbol)
            {
                Symbol(symbol, start + dot + 1, member.Length);
            }
        }
        else if (owner?.FallbackMember(member, isEvent: false) is { } fallback && XamlAnalysis.IsIdentifier(member))
        {
            _indexer.AddOccurrence(fallback, Position(start + dot + 1), Position(start + text.Length), isDefinition: false);
        }
    }

    /// <summary>A type written as text (<c>local:Foo</c>); emits a reference to it and returns it.</summary>
    private XamlType? TypeName(XamlScope scope, string text, int start)
    {
        var type = _analysis.ResolveQualified(scope.Namespaces, text);
        var colon = text.IndexOf(':');
        Type(type, start + colon + 1, text.Length - colon - 1);
        return type;
    }

    private void Type(XamlType? type, int start, int length)
    {
        if (type is null || length <= 0)
        {
            return;
        }

        if (type.Symbol is not null)
        {
            _indexer.VisitOccurrence(type.Symbol, Position(start), Position(start + length), isDefinition: false);
        }
        else if (type.FallbackSymbol is not null)
        {
            _indexer.AddOccurrence(type.FallbackSymbol, Position(start), Position(start + length), isDefinition: false);
        }
    }

    /// <summary>A member of <paramref name="owner"/> (attached: via its static field or accessor); a best-effort symbol for a fallback type.</summary>
    private ISymbol? Member(XamlType? owner, string name, int start, bool attached, IMethodSymbol? handler)
    {
        if (owner is null)
        {
            return null;
        }

        if (owner.Symbol is { } type)
        {
            var member = attached ? Resolver.FindAttachedMember(type, name) : Resolver.FindMember(type, name) ?? Resolver.FindAttachedMember(type, name);
            if (member is not null)
            {
                Symbol(member, start, name.Length);
            }

            return member;
        }

        if (owner.FallbackMember(name, isEvent: handler is not null) is { } fallback)
        {
            _indexer.AddOccurrence(fallback, Position(start), Position(start + name.Length), isDefinition: false);
        }

        return null;
    }

    private void Symbol(ISymbol symbol, int start, int length) =>
        _indexer.VisitOccurrence(symbol, Position(start), Position(start + length), isDefinition: false);

    private static bool IsSameOrBase(INamedTypeSymbol type, INamedTypeSymbol candidate)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            if (SymbolEqualityComparer.Default.Equals(current.OriginalDefinition, candidate.OriginalDefinition))
            {
                return true;
            }
        }

        return false;
    }

    private static int TrimmedStart(XamlAttribute attribute) =>
        attribute.ValueStart + (attribute.Value.Length - attribute.Value.TrimStart().Length);

    private LinePosition Position(int offset) => _document.Position(offset);
}
