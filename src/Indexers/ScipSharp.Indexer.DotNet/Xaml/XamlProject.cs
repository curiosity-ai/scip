using System.Text;
using System.Xml;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.Extensions.FileSystemGlobbing;
using CSharpKind = Microsoft.CodeAnalysis.CSharp.SyntaxKind;

namespace ScipSharp.Indexer.DotNet.Xaml;

using Document = ScipSharp.Document;

/// <summary>
/// The XAML side of one project (WPF, UWP/WinUI, MAUI/Xamarin.Forms, Avalonia): finds its XAML files, makes the members
/// the XAML compiler would generate visible to Roslyn, and indexes each file as a SCIP document whose symbols are the C#
/// documents' symbols.
/// </summary>
/// <remarks>
/// <para>The XAML build tasks generate, per <c>x:Class</c>, a partial class with a field for every <c>x:Name</c> and an
/// <c>InitializeComponent</c> method (WPF/WinUI <c>*.g.cs</c>/<c>*.g.i.cs</c>, MAUI's XamlG, Avalonia's name generator).
/// Under MSBuild, WPF's markup compiler runs during the design-time build and those files are compiled (and indexed, under
/// <c>obj/</c>); elsewhere, and always without MSBuild, they do not exist, and code-behind that uses <c>okButton</c> or
/// calls <c>InitializeComponent()</c> would not bind. So the missing members are synthesised into one extra source
/// document (no file path, so it is compiled but never emitted as a SCIP document): code-behind references then bind to
/// <c>Ns/MainWindow#okButton.</c>, which the XAML document defines at the <c>x:Name</c> value.</para>
/// <para>Only members the class does not already have are added, only to source classes that can take another partial
/// declaration (partial, non-generic, top-level), with the field type of the element (<c>global::</c>-qualified; an
/// unresolved framework type stays an error type, which still binds the field).</para>
/// </remarks>
internal sealed class XamlProject
{
    public const string GeneratedDocumentName = "scip-dotnet.XamlGenerated";

    private static readonly StringComparer PathComparer =
        OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    private readonly List<XamlFile> _files;
    private readonly string _projectDirectory;
    private readonly XamlDialect? _projectDialect;

    private XamlProject(List<XamlFile> files, string projectDirectory, XamlDialect? projectDialect)
    {
        _files = files;
        _projectDirectory = projectDirectory;
        _projectDialect = projectDialect;
    }

    public IReadOnlyList<XamlFile> Files => _files;

    /// <summary>Reads the XAML files the project file lists or globs (see <see cref="ProjectFileWorkspace.ProjectModel.XamlFiles"/>); null if there are none.</summary>
    public static XamlProject? Load(Project project, DotNetIndexOptions options)
    {
        if (project.FilePath is not { } projectPath || !File.Exists(projectPath))
        {
            return null;
        }

        ProjectFileWorkspace.ProjectModel model;
        IReadOnlyList<string> paths;
        try
        {
            model = ProjectFileWorkspace.ProjectModel.Read(projectPath, options.Progress.Message);
            paths = model.XamlFiles();
        }
        catch (Exception e) when (e is XmlException or IOException or UnauthorizedAccessException)
        {
            options.Progress.Message($"warning: could not list the XAML files of {projectPath}: {e.Message}");
            return null;
        }

        var files = new List<XamlFile>();
        foreach (var path in paths)
        {
            if (!options.Matcher.Match(options.WorkingDirectory.FullName, path).HasMatches)
            {
                continue;
            }

            try
            {
                files.Add(XamlFile.Parse(path, File.ReadAllText(path)));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                options.Progress.Message($"warning: Skipping XAML file {path}: {e.Message}");
            }
        }

        if (files.Count == 0)
        {
            return null;
        }

        XamlDialect? dialect = null;
        if (IsTrue(model.Property("UseWinUI")))
        {
            dialect = XamlDialect.WinUI;
        }
        else if (string.Equals(model.Property("TargetPlatformIdentifier"), "UAP", StringComparison.OrdinalIgnoreCase))
        {
            dialect = XamlDialect.Uwp;
        }
        else if (IsTrue(model.Property("UseWPF")))
        {
            dialect = XamlDialect.Wpf;
        }

        return new XamlProject(files, model.Directory, dialect);
    }

    private static bool IsTrue(string? value) => string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);

    /// <summary>Decides each file's dialect: from its content, else from what the project references or declares, else WPF.</summary>
    private void AssignDialects(XamlTypeResolver resolver)
    {
        var referenced = resolver.ReferencedDialect();
        var presentation = referenced is XamlDialect.Wpf or XamlDialect.WinUI or XamlDialect.Uwp ? referenced : _projectDialect;
        foreach (var file in _files)
        {
            file.Dialect = file.ContentDialect() switch
            {
                XamlDialect.WinUI when presentation is XamlDialect.Uwp => XamlDialect.Uwp,
                { } fromContent => fromContent,
                null => presentation ?? XamlDialect.Wpf,
            };
        }
    }

    /// <summary>
    /// Adds the members the XAML compiler would generate (fields for <c>x:Name</c>, <c>InitializeComponent</c>) that the
    /// compilation lacks, as one source document without a file path.
    /// </summary>
    public async Task<Project> AddGeneratedMembersAsync(Project project, CancellationToken cancellationToken)
    {
        var compilation = await project.GetCompilationAsync(cancellationToken);
        if (compilation is null)
        {
            return project;
        }

        var resolver = new XamlTypeResolver(compilation);
        AssignDialects(resolver);

        // Per class (by declaration order of the files), the members to add.
        var classes = new Dictionary<INamedTypeSymbol, (XamlDialect Dialect, List<string> Members, HashSet<string> Names)>(SymbolEqualityComparer.Default);
        var isVisualBasic = project.Language == LanguageNames.VisualBasic;
        foreach (var file in _files)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var analysis = XamlAnalysis.Run(file, resolver);
            if (analysis.ClassType is not { } classType || !CanExtend(classType, isVisualBasic))
            {
                continue;
            }

            if (!classes.TryGetValue(classType, out var entry))
            {
                entry = (file.Dialect, [], new HashSet<string>(isVisualBasic ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal));
                classes[classType] = entry;
                if (classType.GetMembers("InitializeComponent").IsEmpty)
                {
                    entry.Names.Add("InitializeComponent");
                    entry.Members.Add(InitializeComponent(file.Dialect, isVisualBasic));
                }
            }

            foreach (var named in analysis.Names)
            {
                if (named.GeneratesField && classType.GetMembers(named.Name).IsEmpty && entry.Names.Add(named.Name))
                {
                    entry.Members.Add(Field(named, file.Dialect, isVisualBasic));
                }
            }
        }

        var source = new StringBuilder();
        foreach (var (classType, entry) in classes)
        {
            if (entry.Members.Count > 0)
            {
                AppendClass(source, classType, entry.Members, isVisualBasic);
            }
        }

        if (source.Length == 0)
        {
            return project;
        }

        var header = isVisualBasic
            ? "' <auto-generated>Members the XAML compiler generates, synthesised by scip-dotnet for indexing.</auto-generated>\nOption Strict Off\n"
            : "// <auto-generated>Members the XAML compiler generates, synthesised by scip-dotnet for indexing.</auto-generated>\n#nullable disable\n#pragma warning disable\n";
        var name = GeneratedDocumentName + (isVisualBasic ? ".vb" : ".cs");
        return project.AddDocument(name, Microsoft.CodeAnalysis.Text.SourceText.From(header + source, Encoding.UTF8)).Project;
    }

    /// <summary>A class another partial declaration can be added to without changing what it means.</summary>
    private static bool CanExtend(INamedTypeSymbol type, bool isVisualBasic)
    {
        if (type.TypeKind != TypeKind.Class || type.IsGenericType || type.ContainingType is not null || type.IsRecord || type.IsStatic
            || type.DeclaringSyntaxReferences.IsEmpty)
        {
            return false;
        }

        // Visual Basic accepts a Partial declaration next to non-partial ones; C# wants every part partial.
        return isVisualBasic || type.DeclaringSyntaxReferences.All(reference =>
            reference.GetSyntax() is Microsoft.CodeAnalysis.CSharp.Syntax.TypeDeclarationSyntax declaration
            && declaration.Modifiers.Any(CSharpKind.PartialKeyword));
    }

    private static string InitializeComponent(XamlDialect dialect, bool isVisualBasic)
    {
        // WPF, WinUI and UWP generate a public method, MAUI and Avalonia a private one.
        var isPublic = dialect is XamlDialect.Wpf or XamlDialect.WinUI or XamlDialect.Uwp;
        return isVisualBasic
            ? $"{(isPublic ? "Public" : "Private")} Sub InitializeComponent()\nEnd Sub"
            : $"{(isPublic ? "public" : "private")} void InitializeComponent() {{ }}";
    }

    private static string Field(XamlNamedElement named, XamlDialect dialect, bool isVisualBasic)
    {
        // WPF and Avalonia generate internal fields, MAUI, WinUI and UWP private ones; x:FieldModifier overrides.
        var modifier = named.FieldModifier?.ToLowerInvariant() switch
        {
            "public" => "public",
            "private" => "private",
            "protected" => "protected",
            "internal" or "friend" or "notpublic" or "assembly" => "internal",
            "protected internal" or "protected friend" => "protected internal",
            _ => dialect is XamlDialect.Wpf or XamlDialect.Avalonia ? "internal" : "private",
        };

        if (isVisualBasic)
        {
            var vbModifier = modifier switch
            {
                "internal" => "Friend",
                "protected internal" => "Protected Friend",
                _ => char.ToUpperInvariant(modifier[0]) + modifier[1..],
            };
            var vbType = named.Type?.Symbol is { } vbSymbol
                ? vbSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)
                : named.Type is { } vbFallback ? "Global." + vbFallback.FullName : "Object";
            return $"{vbModifier} WithEvents [{named.Name}] As {vbType}";
        }

        var type = named.Type?.Symbol is { } symbol
            ? symbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)
            : named.Type is { } fallback ? "global::" + string.Join('.', fallback.FullName.Split('.').Select(Escape)) : "object";
        return $"{modifier} {type} {Escape(named.Name)};";
    }

    private static string Escape(string identifier) =>
        SyntaxFacts.GetKeywordKind(identifier) != CSharpKind.None
            ? "@" + identifier
            : identifier;

    private static void AppendClass(StringBuilder source, INamedTypeSymbol type, List<string> members, bool isVisualBasic)
    {
        var ns = type.ContainingNamespace is { IsGlobalNamespace: false } containing ? containing.ToDisplayString() : "";
        if (isVisualBasic)
        {
            source.Append(ns.Length == 0 ? "Namespace Global\n" : $"Namespace Global.{string.Join('.', ns.Split('.').Select(s => $"[{s}]"))}\n");
            source.Append($"Partial Class [{type.Name}]\n");
            foreach (var member in members)
            {
                source.Append(member).Append('\n');
            }

            source.Append("End Class\nEnd Namespace\n");
            return;
        }

        if (ns.Length > 0)
        {
            source.Append($"namespace {string.Join('.', ns.Split('.').Select(Escape))}\n{{\n");
        }

        source.Append($"partial class {Escape(type.Name)}\n{{\n");
        foreach (var member in members)
        {
            source.Append("    ").Append(member).Append('\n');
        }

        source.Append("}\n");
        if (ns.Length > 0)
        {
            source.Append("}\n");
        }
    }

    /// <summary>Indexes every XAML file of the project against its (already extended) compilation.</summary>
    public async Task<List<Document>> IndexAsync(
        Project project,
        DotNetIndexOptions options,
        Dictionary<ISymbol, ScipSymbol> globals,
        Dictionary<string, SymbolInformation> externalSymbols,
        HashSet<string> definedSymbols,
        Dictionary<(string Symbol, string Related), Document> emittedRelationships,
        CancellationToken cancellationToken)
    {
        var documents = new List<Document>();
        var compilation = await project.GetCompilationAsync(cancellationToken);
        if (compilation is null)
        {
            return documents;
        }

        var resolver = new XamlTypeResolver(compilation);
        AssignDialects(resolver);
        var analyses = _files.Select(file => XamlAnalysis.Run(file, resolver)).ToList();
        var resources = new XamlResources(project.AssemblyName, _projectDirectory, analyses, PathComparer);

        // Sources the user wrote (not generated): a member declared only elsewhere is one the XAML compiler made.
        var userFiles = new HashSet<string>(
            project.Documents.Select(d => d.FilePath).OfType<string>().Where(path => !IsGeneratedFileName(path)),
            PathComparer);
        bool IsGenerated(ISymbol symbol) =>
            !symbol.DeclaringSyntaxReferences.IsEmpty
            && symbol.DeclaringSyntaxReferences.All(reference => !userFiles.Contains(reference.SyntaxTree.FilePath));

        foreach (var analysis in analyses)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var document = new Document
            {
                Language = "XAML",
                PositionEncoding = PositionEncoding.Utf16CodeUnitOffsetFromLineStart,
                RelativePath = Path.GetRelativePath(options.WorkingDirectory.FullName, analysis.File.Path),
            };
            var indexer = new ScipDocumentIndexer(document, options, globals, externalSymbols, definedSymbols, emittedRelationships, project.Language);
            new XamlFileIndexer(analysis, indexer, resources, IsGenerated).Index();
            documents.Add(document);
        }

        return documents;
    }

    private static bool IsGeneratedFileName(string path) =>
        path.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".g.i.cs", StringComparison.OrdinalIgnoreCase)
        || path.EndsWith(".g.vb", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".g.i.vb", StringComparison.OrdinalIgnoreCase);
}
