using ScipSharp.Indexer.Cap.Model;
using ScipSharp.Indexer.Cap.Syntax;

namespace ScipSharp.Indexer.Cap.Semantics;

/// <summary>The lexical scope of a name: its file (aliases, namespace) and the enclosing service/context, if any.</summary>
internal sealed record Scope(ModelFile File, Def? Enclosing);

/// <summary>A top-level (or service/context-level) CDS definition.</summary>
internal sealed class Def(string fullName, DefinitionKind kind, ModelFile file, DefinitionStatement? syntax, Def? parent)
{
    public string FullName { get; } = fullName;

    public DefinitionKind Kind { get; } = kind;

    public ModelFile File { get; } = file;

    public DefinitionStatement? Syntax { get; } = syntax;

    /// <summary>The enclosing service or context (lexically).</summary>
    public Def? Parent { get; } = parent;

    public Scope Scope => new(File, Parent);

    public string Name => FullName[(FullName.LastIndexOf('.') + 1)..];

    public string Symbol { get; set; } = "";

    /// <summary>A stand-in for an imported name whose package could not be found.</summary>
    public bool IsPhantom { get; init; }

    /// <summary>For an entity auto-exposed in a service (composition targets, <c>@cds.autoexpose</c>): the exposed entity.</summary>
    public Def? ExposedFrom { get; init; }

    /// <summary>The entities a service auto-exposes.</summary>
    public List<Def> AutoExposed { get; } = [];

    /// <summary>For a generated <c>E.texts</c> entity: the localized entity <c>E</c>.</summary>
    public Def? TextsOf { get; init; }

    /// <summary>Generated definitions and members whose symbol information belongs to this definition's document.</summary>
    public List<object> Generated { get; } = [];

    /// <summary>Declared elements plus those added by <c>extend</c>, in order.</summary>
    public List<Member> OwnElements { get; } = [];

    public List<Member> Parameters { get; } = [];

    /// <summary>Bound actions/functions (declared and extended).</summary>
    public List<Member> Actions { get; } = [];

    /// <summary>Enum values of an enum type definition.</summary>
    public List<Member> EnumValues { get; } = [];

    /// <summary>Unbound action/function: inline return structure elements.</summary>
    public List<Member> ReturnElements { get; } = [];

    public List<(Name Name, Scope Scope)> Includes { get; } = [];

    /// <summary>Columns added with <c>extend projection … with columns { … }</c>.</summary>
    public List<(Column Column, Scope Scope)> ExtraColumns { get; } = [];

    public Query? Query => Syntax?.Query ?? (Syntax?.Type as ProjectionType)?.Query;

    public TypeExpr? Type => Syntax?.Type is ProjectionType ? null : Syntax?.Type;

    public bool IsNamespaceLike => Kind is DefinitionKind.Service or DefinitionKind.Context;

    public override string ToString() => $"{Kind} {FullName}";
}

internal enum MemberKind
{
    Element,
    Action,
    Function,
    Parameter,
    EnumValue,
}

/// <summary>An element, parameter, bound action or enum value — anything addressed relative to a <see cref="Def"/>.</summary>
internal sealed class Member(string name, MemberKind kind, Def owner, Member? parent, ModelFile file, Scope scope)
{
    public string Name { get; } = name;

    public MemberKind Kind { get; } = kind;

    public Def Owner { get; } = owner;

    /// <summary>The enclosing member (structured element, action) or null for a direct member of <see cref="Owner"/>.</summary>
    public Member? Parent { get; } = parent;

    /// <summary>The file that declares the member (differs from <see cref="Owner"/>'s for <c>extend</c>).</summary>
    public ModelFile File { get; } = file;

    public Scope Scope { get; } = scope;

    public string Symbol { get; set; } = "";

    public ElementDecl? Decl { get; init; }

    public ActionDecl? Action { get; init; }

    public Column? Column { get; init; }

    public EnumValue? EnumDecl { get; init; }

    public bool IsPhantom { get; init; }

    /// <summary>Documentation of a generated element (<c>ID_texts</c>, draft elements).</summary>
    public string? GeneratedDoc { get; init; }

    /// <summary>For generated associations (<c>texts</c>, <c>localized</c>, <c>up_</c>): the target.</summary>
    public Def? GeneratedTarget { get; init; }

    /// <summary>Generated members (<c>up_</c>) whose symbol information belongs to this member's document.</summary>
    public List<Member> Generated { get; } = [];

    public TypeExpr? Type => Decl?.Type ?? Column?.Type;

    /// <summary>Structure elements, action parameters, enum values or expanded columns.</summary>
    public List<Member> Children { get; } = [];

    /// <summary>Inline return structure of a bound action.</summary>
    public List<Member> ReturnElements { get; } = [];

    /// <summary>The element a projection column selects (<c>author.name as authorName</c> → <c>Authors:name</c>).</summary>
    public Member? Origin { get; set; }

    /// <summary>The query scope of a column (to navigate into an expanded structure).</summary>
    public ExprScope? ColumnScope { get; set; }

    public bool HasStructure => Decl?.StructElements is not null || Column?.Kind == ColumnKind.Expand || (IsPhantom && Children.Count > 0);

    public override string ToString() => $"{Kind} {Owner.FullName}:{Name}";
}

/// <summary>
/// Where the first step of an expression path is looked up: query sources (by alias, then their elements), mixins,
/// the element scope (<c>$self</c>), and outer scopes (correlated sub-queries).
/// </summary>
internal sealed class ExprScope(object? self)
{
    /// <summary>The structure <c>$self</c> refers to and whose elements are visible unqualified (a <see cref="Def"/> or structured <see cref="Member"/>).</summary>
    public object? Self { get; } = self;

    public List<(string Alias, object Container, string? Symbol)> Sources { get; } = [];

    public Dictionary<string, Member> Mixins { get; } = new(StringComparer.Ordinal);

    /// <summary>The definition whose parameters <c>:param</c> refers to.</summary>
    public Def? ParameterOwner { get; init; }

    /// <summary>A projection's own elements (column aliases visible in order by, annotations of columns).</summary>
    public Def? Projection { get; init; }

    public ExprScope? Outer { get; init; }

    public object? Primary => Sources.Count > 0 ? Sources[0].Container : null;
}
