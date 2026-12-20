// SoundsFeature.cs - The crops' own swing and hit sounds

using KydlCore.Common;
using KydlCore.Core;
using RidingCrop.Core;

namespace RidingCrop;

/// <summary>
///     The crops' own swing and hit sounds. Gate: EnableMod and [Sound] Enable. The sounds are put on the items while
///     they are created at startup, so a switch changed later only changes <see cref="Running" /> (the README says:
///     restart).
/// </summary>
internal sealed class SoundsFeature : IFeature
{
    internal const string FeatureId = "sounds";

    /// <summary>True between Start and Stop.</summary>
    internal static bool Running { get; private set; }

    public string Id => FeatureId;

    public bool IsEnabled()
    {
        bool isEnabled = ModSettings.SoundsOn;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SoundsFeature.IsEnabled: returns {isEnabled} (line 24)");
        }

        return isEnabled;
    }

    public bool Start()
    {
        Running = true;
        ModLog.Verbose("SoundsFeature: started (Running=" + Running + ")");
        bool startResult = Running;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose("SoundsFeature.Start: returns " + startResult + " (line 35)");
        }

        bool startValue = startResult;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SoundsFeature.Start: returns {startValue} (line 38)");
        }

        return startValue;
    }

    public bool Stop()
    {
        Running = false;
        ModLog.Verbose(
            $"SoundsFeature: stopped (the sounds on the items change at the next game start) - running={Running}");
        bool stop = !Running;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose("SoundsFeature.Stop: returns " + stop + " (line 51)");
        }

        bool stopResult = stop;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SoundsFeature.Stop: returns {stopResult} (line 54)");
        }

        return stopResult;
    }
}
