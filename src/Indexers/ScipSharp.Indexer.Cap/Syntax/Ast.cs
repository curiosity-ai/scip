namespace ScipSharp.Indexer.Cap.Syntax;

/// <summary>A source range (UTF-16 offsets, end exclusive).</summary>
public readonly record struct TextSpan(int Start, int End)
{
    public static readonly TextSpan None = new(-1, -1);

    public bool IsNone => Start < 0;
}

/// <summary>One identifier of a (possibly dotted) name.</summary>
public sealed record NamePart(string Text, TextSpan Span);

/// <summary>A dotted name such as <c>sap.capire.bookshop.Books</c>, optionally followed by an element path after <c>:</c>
/// (<c>Books:author.name</c>).</summary>
public sealed class Name(List<NamePart> parts, List<NamePart>? elementPath = null)
{
    public List<NamePart> Parts { get; } = parts;

    public List<NamePart> ElementPath { get; } = elementPath ?? [];

    public string Text => string.Join('.', Parts.Select(p => p.Text));

    public NamePart Last => Parts[^1];

    public TextSpan Span => new(Parts[0].Span.Start, (ElementPath.Count > 0 ? ElementPath[^1] : Parts[^1]).Span.End);

    public override string ToString() => ElementPath.Count == 0 ? Text : Text + ":" + string.Join('.', ElementPath.Select(p => p.Text));
}

public enum DefinitionKind
{
    Entity,
    Aspect,
    Type,
    Event,
    Service,
    Context,
    Action,
    Function,
    Annotation,
}

// ---------------------------------------------------------------------------------------------------------------
// Annotations
// ---------------------------------------------------------------------------------------------------------------

/// <summary><c>@Name#qualifier: value</c>. <see cref="Value"/> is null for a flag annotation (<c>@readonly</c>).</summary>
public sealed record Annotation(List<NamePart> Name, AnnotationValue? Value, TextSpan Span)
{
    public string NameText => string.Join('.', Name.Select(p => p.Text));
}

public abstract record AnnotationValue(TextSpan Span);

/// <summary>A string, number, boolean or null literal.</summary>
public sealed record LiteralValue(string Text, bool IsString, TextSpan Span) : AnnotationValue(Span);

/// <summary><c>#Symbol</c>.</summary>
public sealed record EnumSymbolValue(string Name, TextSpan Span) : AnnotationValue(Span);

/// <summary>An unquoted path (element reference) or a parenthesised expression.</summary>
public sealed record ExpressionValue(Expr Expression, TextSpan Span) : AnnotationValue(Span);

public sealed record ArrayValue(List<AnnotationValue> Items, TextSpan Span) : AnnotationValue(Span);

/// <summary><c>{ key: value, … }</c>; nested <c>@x</c> keys appear as entries too.</summary>
public sealed record RecordValue(List<(List<NamePart> Key, AnnotationValue? Value)> Entries, TextSpan Span) : AnnotationValue(Span);

// ---------------------------------------------------------------------------------------------------------------
// Expressions (CXL): kept flat — only the parts that carry references are modelled.
// ---------------------------------------------------------------------------------------------------------------

public abstract record Expr(TextSpan Span);

/// <summary>A sequence of operands and operators (<c>a = b and c &gt; 3</c>); operators are not modelled.</summary>
public sealed record SequenceExpr(List<Expr> Items, TextSpan Span) : Expr(Span);

/// <summary>A path step: identifier with an optional infix filter and arguments.</summary>
public sealed record PathStep(NamePart Name, Expr? Filter, List<Expr>? Arguments, List<(NamePart Name, Expr Value)>? NamedArguments);

/// <summary>A reference path <c>a.b[filter].c</c>; also a function call when it has one step with arguments.</summary>
public sealed record PathExpr(List<PathStep> Steps, TextSpan Span) : Expr(Span)
{
    public bool IsFunctionCall => Steps.Count == 1 && Steps[0].Arguments is not null;
}

/// <summary>A literal, <c>#enum</c>, <c>?</c> or anything else without references.</summary>
public sealed record LiteralExpr(string Text, TextSpan Span) : Expr(Span);

/// <summary><c>:param</c> or <c>:param.path</c>.</summary>
public sealed record ParamRefExpr(PathExpr Path, TextSpan Span) : Expr(Span);

/// <summary><c>( e1, e2 )</c>.</summary>
public sealed record ListExpr(List<Expr> Items, TextSpan Span) : Expr(Span);

/// <summary>A sub-query used as an expression.</summary>
public sealed record QueryExpr(Query Query, TextSpan Span) : Expr(Span);

/// <summary><c>cast(e as Type)</c>.</summary>
public sealed record CastExpr(Expr Operand, TypeExpr? Type, TextSpan Span) : Expr(Span);

// ---------------------------------------------------------------------------------------------------------------
// Types
// ---------------------------------------------------------------------------------------------------------------

public abstract record TypeExpr(TextSpan Span);

/// <summary><c>String(111)</c>, <c>my.Type</c>, <c>Books:ID</c>, <c>type of x</c>.</summary>
public sealed record NamedType(Name Name, bool IsTypeOf, TextSpan Span) : TypeExpr(Span);

/// <summary><c>Association to many X on …</c> / <c>Composition of { … }</c>.</summary>
public sealed record AssociationType(
    bool IsComposition,
    bool IsMany,
    Name? Target,
    List<ElementDecl>? InlineTarget,
    Expr? On,
    List<ForeignKey>? ForeignKeys,
    Expr? Filter,
    TextSpan Span) : TypeExpr(Span);

/// <summary>An element of a managed association's explicit foreign keys <c>{ ID, code as c }</c>.</summary>
public sealed record ForeignKey(PathExpr Path, NamePart? Alias);

/// <summary><c>many T</c> / <c>array of T</c>.</summary>
public sealed record ArrayType(TypeExpr Item, TextSpan Span) : TypeExpr(Span);

/// <summary>An anonymous structure <c>{ a : T; … }</c>.</summary>
public sealed record StructType(List<ElementDecl> Elements, TextSpan Span) : TypeExpr(Span);

/// <summary><c>projection on X</c> as an event/type definition.</summary>
public sealed record ProjectionType(Query Query, TextSpan Span) : TypeExpr(Span);

public sealed record EnumValue(NamePart Name, Expr? Value, List<Annotation> Annotations, string? Doc, TextSpan Span);

// ---------------------------------------------------------------------------------------------------------------
// Queries
// ---------------------------------------------------------------------------------------------------------------

public abstract class Query(TextSpan span)
{
    public TextSpan Span { get; set; } = span;
}

/// <summary><c>left op right</c> for <c>union</c>, <c>intersect</c>, <c>except</c>, <c>minus</c>.</summary>
public sealed class SetQuery(List<Query> queries, TextSpan span) : Query(span)
{
    public List<Query> Queries { get; } = queries;
}

/// <summary><c>select from …</c> or <c>projection on …</c>.</summary>
public sealed class SelectQuery(TextSpan span, bool isProjection) : Query(span)
{
    public bool IsProjection { get; } = isProjection;

    public List<QuerySource> Sources { get; } = [];

    public List<MixinDecl> Mixins { get; } = [];

    /// <summary>Null when the query has no column list (all source elements).</summary>
    public List<Column>? Columns { get; set; }

    public List<NamePart> Excluding { get; } = [];

    public List<Expr> Clauses { get; } = [];
}

public sealed record MixinDecl(ElementDecl Element);

/// <summary>A <c>from</c> source: <c>Books as B</c>, <c>Books:author</c>, <c>(select …) as Q</c>, joins with <c>on</c>.</summary>
public sealed record QuerySource(Name? Entity, Query? SubQuery, NamePart? Alias, Expr? Filter, Expr? On, List<Expr>? Arguments, TextSpan Span);

public enum ColumnKind
{
    Expression,
    Star,

    /// <summary><c>path { … }</c> (expand).</summary>
    Expand,

    /// <summary><c>path.{ … }</c> or <c>path.*</c> (inline).</summary>
    Inline,
}

public sealed class Column(ColumnKind kind, TextSpan span)
{
    public ColumnKind Kind { get; } = kind;

    public TextSpan Span { get; } = span;

    public Expr? Expression { get; set; }

    public NamePart? Alias { get; set; }

    public TypeExpr? Type { get; set; }

    public Name? RedirectedTo { get; set; }

    public bool IsKey { get; set; }

    public bool IsVirtual { get; set; }

    public List<Column>? Nested { get; set; }

    public List<NamePart> Excluding { get; } = [];

    public List<Annotation> Annotations { get; } = [];

    public string? Doc { get; set; }

    /// <summary>The path of the column when its expression is a plain path, else null.</summary>
    public PathExpr? Path => Expression as PathExpr is { IsFunctionCall: false } p ? p : null;
}

// ---------------------------------------------------------------------------------------------------------------
// Declarations
// ---------------------------------------------------------------------------------------------------------------

/// <summary>An element (or parameter) declaration.</summary>
public sealed class ElementDecl(NamePart name, TextSpan span)
{
    public NamePart Name { get; } = name;

    public TextSpan Span { get; set; } = span;

    public TypeExpr? Type { get; set; }

    public bool IsKey { get; set; }

    public bool IsVirtual { get; set; }

    public bool IsLocalized { get; set; }

    public Expr? Default { get; set; }

    /// <summary>The value of a calculated element (<c>= expr</c>).</summary>
    public Expr? Value { get; set; }

    public List<EnumValue>? Enum { get; set; }

    public List<Annotation> Annotations { get; } = [];

    public string? Doc { get; set; }

    /// <summary>The text of the declaration header used as signature (name and type).</summary>
    public TextSpan SignatureSpan { get; set; } = TextSpan.None;

    public List<ElementDecl>? StructElements => Type switch
    {
        StructType s => s.Elements,
        ArrayType { Item: StructType s } => s.Elements,
        AssociationType { InlineTarget: { } inline } => inline,
        _ => null,
    };
}

/// <summary>An action or function declaration.</summary>
public sealed class ActionDecl(DefinitionKind kind, NamePart name, TextSpan span)
{
    public DefinitionKind Kind { get; } = kind;

    public NamePart Name { get; } = name;

    public TextSpan Span { get; set; } = span;

    public List<ElementDecl> Parameters { get; } = [];

    public TypeExpr? Returns { get; set; }

    public List<Annotation> Annotations { get; } = [];

    public string? Doc { get; set; }

    public TextSpan SignatureSpan { get; set; } = TextSpan.None;
}

public abstract class Statement(TextSpan span)
{
    public TextSpan Span { get; set; } = span;

    public List<Annotation> Annotations { get; } = [];

    public string? Doc { get; set; }
}

public sealed class NamespaceStatement(Name name, TextSpan span) : Statement(span)
{
    public Name Name { get; } = name;
}

public sealed record UsingItem(Name Name, NamePart? Alias, bool Wildcard);

public sealed class UsingStatement(TextSpan span) : Statement(span)
{
    public List<UsingItem> Items { get; } = [];

    public string? From { get; set; }

    public TextSpan FromSpan { get; set; } = TextSpan.None;
}

public sealed class DefinitionStatement(DefinitionKind kind, Name name, TextSpan span) : Statement(span)
{
    public DefinitionKind Kind { get; } = kind;

    public Name Name { get; } = name;

    public List<ElementDecl> Parameters { get; } = [];

    public List<Name> Includes { get; } = [];

    /// <summary>Declared elements (entities, aspects, structured types, events).</summary>
    public List<ElementDecl>? Elements { get; set; }

    /// <summary>The type of a <c>type X : T</c> / <c>event X : T</c> / <c>annotation X : T</c>.</summary>
    public TypeExpr? Type { get; set; }

    public List<EnumValue>? Enum { get; set; }

    public Query? Query { get; set; }

    public List<ActionDecl> Actions { get; } = [];

    /// <summary>Nested definitions of a service or context.</summary>
    public List<Statement>? Body { get; set; }

    /// <summary>The action/function signature of an unbound action.</summary>
    public ActionDecl? Action { get; set; }

    public TextSpan SignatureSpan { get; set; } = TextSpan.None;
}

/// <summary><c>extend [kind] X[:elem] with …</c>.</summary>
public sealed class ExtendStatement(Name target, TextSpan span) : Statement(span)
{
    public Name Target { get; } = target;

    public DefinitionKind? Kind { get; set; }

    public bool IsProjection { get; set; }

    public List<Name> Includes { get; } = [];

    public List<ElementDecl> Elements { get; } = [];

    public List<ActionDecl> Actions { get; } = [];

    public List<Column> Columns { get; } = [];

    public List<EnumValue> EnumValues { get; } = [];

    public List<Statement> Definitions { get; } = [];
}

/// <summary>Annotations for one element in <c>annotate X with { elem @… { sub @… } }</c>.</summary>
public sealed record AnnotatedElement(NamePart Name, List<Annotation> Annotations, List<AnnotatedElement> Elements);

/// <summary>Annotations for a bound action in <c>annotate X with actions { a @… (p @…) }</c>.</summary>
public sealed record AnnotatedAction(NamePart Name, List<Annotation> Annotations, List<AnnotatedElement> Parameters);

public sealed class AnnotateStatement(Name target, TextSpan span) : Statement(span)
{
    public Name Target { get; } = target;

    public List<AnnotatedElement> Elements { get; } = [];

    public List<AnnotatedAction> Actions { get; } = [];

    public List<AnnotatedElement> Parameters { get; } = [];

    public List<Statement> Definitions { get; } = [];
}

/// <summary>A parsed CDS source file.</summary>
public sealed class CdsFile(string path, string text)
{
    public string Path { get; } = path;

    public string Text { get; } = text;

    public List<Statement> Statements { get; } = [];

    public NamespaceStatement? Namespace => Statements.OfType<NamespaceStatement>().FirstOrDefault();

    public IEnumerable<UsingStatement> Usings => Statements.OfType<UsingStatement>();

    /// <summary>Parser diagnostics (recovered errors).</summary>
    public List<string> Diagnostics { get; } = [];
}
