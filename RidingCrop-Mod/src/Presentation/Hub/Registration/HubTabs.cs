// HubTabs.cs - What RidingCrop declares to the KY hub (F6, MIGRATION_DECISIONS B11): its title and its se

using BepInEx.Configuration;
using KydlCore.Common;
using KydlCore.Features.Hub.Contracts;
using RidingCrop.Core;

namespace RidingCrop.Presentation.Hub.Registration;

/// <summary>
///     What RidingCrop declares to the KY hub (F6, MIGRATION_DECISIONS B11): its title and its settings tab (every
///     config entry).
/// </summary>
internal static class HubTabs
{
    internal const string SettingsId = "settings";

    internal static bool RegisterModPage(ConfigFile config)
    {
        KyHub.SetModTitle(Plugin.ModGuid, "Riding Crop");
        KyConfigText.RegisterTabs("Settings"); // the tab title is translatable through English.json (1.3.0)
        KyTab tab = KyHub.AddTab(Plugin.ModGuid, SettingsId, "Settings", () => KyHub.ConfigEntries(config), 0);
        ModLog.Verbose("HubTabs: settings tab " + (tab != null ? "registered" : "FAILED"));
        return tab != null;
    }

    internal static bool UnregisterModPage()
    {
        KyHub.RemoveTab(Plugin.ModGuid, SettingsId);
        {
            bool unregisterModPage = !KyHub.HasTab(Plugin.ModGuid, SettingsId);
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"HubTabs.UnregisterModPage: returns {unregisterModPage} (line 32)");
            }

            {
                bool unregisterModPageResult = unregisterModPage;
                if (RuleLog.IsOn())
                {
                    ModLog.Verbose($"HubTabs.UnregisterModPage: returns {unregisterModPageResult} (line 35)");
                }

                return unregisterModPageResult;
            }
        }
    }
}
