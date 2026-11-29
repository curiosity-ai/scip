// Ported from abaplint packages/core/src/objects/service_definition.ts and service_binding.ts (MIT, see
// THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Files;

namespace ScipSharp.Indexer.Abap.Objects;

public class ServiceDefinition : AbstractObject
{
    public ServiceDefinition(string name)
        : base(name)
    {
    }

    public override string GetType()
    {
        return "SRVD";
    }

    public override IAllowedNaming GetAllowedNaming()
    {
        // todo, verify
        return new IAllowedNaming { MaxLength = 30, AllowNamespace = true };
    }

    /// <summary>Not in abaplint: the source file, "zui_travel.srvd.srvdsrv".</summary>
    public IFile? FindSourceFile()
    {
        return this.GetFiles().FirstOrDefault(f => f.GetFilename().EndsWith(".srvdsrv", StringComparison.Ordinal));
    }
}

public class ServiceBinding : AbstractObject
{
    public ServiceBinding(string name)
        : base(name)
    {
    }

    public override string GetType()
    {
        return "SRVB";
    }

    public override IAllowedNaming GetAllowedNaming()
    {
        return new IAllowedNaming { MaxLength = 30, AllowNamespace = true };
    }
}
