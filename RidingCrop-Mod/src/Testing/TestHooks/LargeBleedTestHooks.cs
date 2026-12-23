// LargeBleedTestHooks.cs - TEST ONLY: many creatures bleed to death at once (the test itself is KydlCore's).

using KydlCore.Common;

namespace RidingCrop.Testing;

/// <summary>
///     TEST ONLY: many creatures bleed to death at once, what does a frame cost? The test itself is KydlCore's.
/// </summary>
internal static class LargeBleedTestHooks
{
    private static readonly TestBleedRun Bleed = new();

    /// <summary>Starts the test on every creature near the player.</summary>
    [TestHook("ridingcrop.large.start")]
    private static string Begin(string weapon, bool bleed)
    {
        return Bleed.Start(weapon, bleed);
    }

    /// <summary>Is the test over?</summary>
    [TestHook("ridingcrop.large.done")]
    private static bool Done()
    {
        return Bleed.Done();
    }

    /// <summary>How many creatures had a bleeding right after the hits.</summary>
    [TestHook("ridingcrop.large.bleeding")]
    private static int Bleeding()
    {
        return Bleed.Bleeding();
    }

    /// <summary>How many of them are still alive.</summary>
    [TestHook("ridingcrop.large.alive")]
    private static int Alive()
    {
        return Bleed.Alive();
    }

    /// <summary>Mean, 99 % and longest frame of every phase in milliseconds.</summary>
    [TestHook("ridingcrop.large.result")]
    private static string Result()
    {
        return Bleed.Result();
    }
}
