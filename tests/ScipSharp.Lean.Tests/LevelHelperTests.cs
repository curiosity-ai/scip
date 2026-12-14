using ScipSharp.Lean.Runtime;
using ScipSharp.Lean.Runtime.Primitives;

namespace ScipSharp.Lean.Tests;

/// <summary>
/// The C++ level constructors that simplify (<c>mk_max</c>, <c>mk_imax</c> in kernel/level.cpp), as the ported helpers use
/// them. Instantiating level metavariables rebuilds <c>max</c>/<c>imax</c> through them (C++ <c>update_max</c>); building
/// raw nodes instead left <c>imax (u+1) 1</c> in an elaborated proof (GRH's <c>Filling.tsum_integral_apply</c>), where
/// Lean has <c>max (u+1) 1</c>, and Lean's kernel, whose normalization does not equate the two, rejected it.
/// </summary>
public class LevelHelperTests
{
    private static readonly Value U = Exprs.LevelParam(Names.Str(Value.Box(0), "u"));
    private static readonly Value Zero = Exprs.LevelZero();
    private static readonly Value One = Exprs.LevelSucc(Exprs.LevelZero());

    [Test]
    public async Task IMaxWithANonZeroRightSideIsBuiltAsMax()
    {
        // imax (u+1) 1 = max (u+1) 1: kept as a max (the bases u and 0 differ), exactly the form Lean's term has
        Value l = Exprs.LevelMkIMax(Exprs.LevelSucc(U), One);
        await Assert.That(Exprs.LevelKind(l)).IsEqualTo(Exprs.LMax);
        await Assert.That(ExprPrims.StructurallyEqual(l, Exprs.LevelMax(Exprs.LevelSucc(U), One))).IsTrue();
        await Assert.That(Exprs.LevelMkMax(Exprs.LevelSucc(U), U).Equals(Exprs.LevelSucc(U)) || ExprPrims.StructurallyEqual(Exprs.LevelMkMax(Exprs.LevelSucc(U), U), Exprs.LevelSucc(U))).IsTrue();   // same base u: the larger offset
        Value m = Exprs.LevelMkIMax(U, One);
        await Assert.That(Exprs.LevelKind(m)).IsEqualTo(Exprs.LMax);
        await Assert.That(ExprPrims.StructurallyEqual(m, Exprs.LevelMax(U, One))).IsTrue();
    }

    [Test]
    public async Task TheOtherSimplificationsAreCpps()
    {
        await Assert.That(Exprs.LevelKind(Exprs.LevelMkIMax(U, Zero))).IsEqualTo(Exprs.LZero);           // imax u 0 = 0
        await Assert.That(Exprs.LevelMkIMax(One, U).Equals(U)).IsTrue();                                     // imax 1 u = u
        await Assert.That(Exprs.LevelKind(Exprs.LevelMkIMax(U, Exprs.LevelParam(Names.Str(Value.Box(0), "v"))))).IsEqualTo(Exprs.LIMax);
        await Assert.That(Exprs.LevelMkMax(Zero, U).Equals(U)).IsTrue();                                     // max 0 u = u
        await Assert.That(Exprs.LevelMkMax(U, U).Equals(U)).IsTrue();
        Value two = Exprs.LevelSucc(One);
        await Assert.That(Exprs.LevelMkMax(One, two).Equals(two)).IsTrue();                                  // explicit: the larger
        Value mx = Exprs.LevelMax(U, One);
        await Assert.That(Exprs.LevelMkMax(U, mx).Equals(mx)).IsTrue();                                      // max u (max u 1)
    }
}
