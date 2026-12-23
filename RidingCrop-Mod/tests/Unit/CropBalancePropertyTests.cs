// CropBalancePropertyTests.cs - Property tests (FsCheck): the crop numbers only grow with the tier.

using FsCheck;

namespace RidingCrop.Tests.Unit;

/// <summary>
///     Property tests (FsCheck): the crop numbers only grow with the tier. The sound maths and its tests are in
///     KydlCore.
/// </summary>
[TestFixture]
public class CropBalancePropertyTests
{
    [Test]
    public void Damage_GrowsWithEveryTier()
    {
        for (int t = 1; t < CropBalance.Tiers; t++)
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(CropBalance.Blunt(t), Is.GreaterThan(CropBalance.Blunt(t - 1)), "blunt tier " + t);
                Assert.That(CropBalance.BleedPerSecond(t), Is.GreaterThan(CropBalance.BleedPerSecond(t - 1)),
                    "bleed tier " + t);
                Assert.That(CropBalance.Durability(t), Is.GreaterThan(CropBalance.Durability(t - 1)),
                    "durability tier " + t);
            }
        }
    }

    [Test]
    public void BluntAtQuality_GrowsWithQuality()
    {
        Props.Check(Prop.ForAll(Gen.Choose(0, CropBalance.Tiers - 1).ToArbitrary(),
            Gen.Choose(1, CropBalance.MaxQuality - 1).ToArbitrary(), (tier, q) =>
                CropBalance.BluntAtQuality(tier, q + 1) > CropBalance.BluntAtQuality(tier, q)));
    }
}
