namespace ScipSharp.Indexer.Abap.Tests;

/// <summary>The optional run tracing: free when off, and what it reports when on.</summary>
public class AbapTraceTests
{
    [Test]
    public async Task UntracedInterpolationsAreNotEvaluated()
    {
        var evaluated = 0;
        string Name()
        {
            evaluated++;
            return "ZCL_FOO";
        }

        // no run is traced: the handler tells the compiler to skip the holes, so Name() never runs
        AbapTrace.Phase($"phase of {Name()}");
        AbapTrace.Item($"CLAS {Name()}", 1, 2);

        await Assert.That(AbapTrace.Enabled).IsFalse();
        await Assert.That(evaluated).IsEqualTo(0);
    }

    [Test]
    public async Task TracedStepsAreLoggedWithTheirPosition()
    {
        using var log = new StringWriter();
        var evaluated = 0;
        string Name()
        {
            evaluated++;
            return "ZCL_FOO";
        }

        using (AbapTrace.Start(new TextWriterLogger(log), verbose: true, watchdog: null))
        {
            AbapTrace.Phase($"read files ({3})");
            AbapTrace.Item($"CLAS {Name()}", 2, 5);
            AbapTrace.File("src/zcl_foo.clas.abap");
            AbapTrace.Row(42);
            AbapTrace.Detail("structure");
        }

        var text = log.ToString();
        await Assert.That(evaluated).IsEqualTo(1);
        await Assert.That(text).Contains("] read files (3)");
        await Assert.That(text).Contains("] read files (3): CLAS ZCL_FOO (2/5)");
        await Assert.That(text).Contains("] read files (3): CLAS ZCL_FOO (2/5) file src/zcl_foo.clas.abap");
        await Assert.That(AbapTrace.Enabled).IsFalse();
    }
}
