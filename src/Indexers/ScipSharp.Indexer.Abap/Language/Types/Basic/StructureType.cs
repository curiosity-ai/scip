// Ported from abaplint packages/core/src/abap/types/basic/structure_type.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
namespace ScipSharp.Indexer.Abap.Types.Basic;

public class IStructureComponent
{
    public string Name { get; set; }
    public AbstractType Type { get; set; }
    public bool? AsInclude { get; set; }
    public string? Suffix { get; set; }

    // Not in abaplint: where the component is declared, for linking components (ScipSharp)
    /// <summary>The ABAP declaration of the component (<c>TYPES x TYPE i</c> inside <c>BEGIN OF</c>), if any.</summary>
    public TypedIdentifier? Declaration { get; set; }

    /// <summary>The structure (<c>BEGIN OF name</c>) that declares <see cref="Declaration"/>.</summary>
    public TypedIdentifier? Parent { get; set; }

    /// <summary>The dictionary table, structure or CDS entity whose field the component is.</summary>
    public string? Owner { get; set; }

    /// <summary>The field's name in <see cref="Owner"/> when the component is renamed (<c>.INCLU-xyz</c>).</summary>
    public string? OwnerField { get; set; }

    /// <summary>Makes <paramref name="parent"/> the declaring structure of the components declared in it (not those included).</summary>
    public static TypedIdentifier Adopt(TypedIdentifier parent, List<IStructureComponent> components)
    {
        foreach (var c in components)
        {
            if (c.Declaration != null && c.Parent == null)
            {
                c.Parent = parent;
            }
        }

        return parent;
    }
}

public class StructureType : AbstractType
{
    private readonly Dictionary<string, AbstractType> indexed;
    private readonly List<IStructureComponent> components;

    public StructureType(List<IStructureComponent> components, string? qualifiedName = null, string? ddicName = null, string? description = null)
        : base(new AbstractTypeData { QualifiedName = qualifiedName, DdicName = ddicName, Description = description })
    {
        if (components.Count == 0)
        {
            throw new Exception("Structure does not contain any components");
        }

        this.indexed = new Dictionary<string, AbstractType>();
        foreach (var c in components)
        {
            var upper = JsUtils.ToUpper(c.Name);
            if (this.indexed.GetValueOrDefault(upper) != null)
            {
                throw new Exception("Structure, duplicate field name \"" + upper + "\", " + JsUtils.Str(qualifiedName));
            }
            this.indexed[upper] = c.Type;
        }
        this.components = components;
    }

    public List<IStructureComponent> GetComponents()
    {
        return this.components;
    }

    public AbstractType? GetComponentByName(string name)
    {
        return this.indexed.GetValueOrDefault(JsUtils.ToUpper(name));
    }

    public override string ToText(int level)
    {
        List<string> compo = new List<string>();
        foreach (var c in this.components)
        {
            compo.Add(c.Name + " TYPE " + c.Type.ToText(level + 1));
        }
        var spaces = JsUtils.Repeat("  ", level);
        return "Structure\n" + spaces + "* " + string.Join("\n" + spaces + "* ", compo);
    }

    public override bool IsGeneric()
    {
        return false;
    }

    public override string ToABAP()
    {
        var ret = this.GetQualifiedName();
        if (!string.IsNullOrEmpty(ret))
        {
            return ret;
        }
        return "StructureTypetoABAPtodo";
    }

    public override bool ContainsVoid()
    {
        // Not in abaplint: cached. Dictionary types are shared, so nested generated structures form a DAG whose expansion
        // as a tree can be exponential; uncached, a structure without any void visited every path of it.
        return this.containsVoid ??= this.GetComponents().Any(c =>
        {
            return c.Type.ContainsVoid();
        });
    }

    private bool? containsVoid;

    public override string ToCDS()
    {
        return "abap.TODO_STRUCTURE";
    }
}
