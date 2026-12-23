// Plugin.cs - Adds seven craftable one-handed weapons, the "Riding Crop" family (a weakest-to-strongest

using System;
using System.IO;
using BepInEx;
using HarmonyLib;
using KydlCore.Common;
using KydlCore.Integrations.Harmony;
using RidingCrop.Bootstrap;
using RidingCrop.Configuration;
using RidingCrop.Core;

namespace RidingCrop;

/// <summary>
///     Adds seven craftable one-handed weapons, the "Riding Crop" family (a weakest-to-strongest tier ladder), their
///     own skill and sounds. Order in Awake matters: log first, then the config, then the features (the skill must
///     exist before the game creates its Skills object).
/// </summary>
[BepInPlugin(ModGuid, ModName, ModVersion)]
[BepInDependency("com.kydldev.KydlCore", "1.3.0")] // the KY hub (manifest: KydlDev-KydlCore-1.1.3, same version)
// Network check: ModSync.cs (KydlCore 1.2.0 KyNetwork, EveryoneMustHave - MIGRATION_PLAN part 0).
public sealed class Plugin : BaseUnityPlugin, IDisposable
{
    // ModGuid never changes (it is the config file name: BepInEx/config/com.kydldev.RidingCrop.cfg). ModVersion =
    // manifest.json version_number = newest CHANGELOG heading (tests check it).
    internal const string ModGuid = "com.kydldev.RidingCrop";
    internal const string ModName = "RidingCrop";
    internal const string ModVersion = "2.0.4";

    private Harmony _harmony;
    private ModInstaller _installer;

    /// <summary>
    ///     True until Awake is done. Items and the skill can only be added while it is true (the game cannot take them
    ///     later).
    /// </summary>
    internal static bool InStartup { get; private set; } = true;

    /// <summary>The plugin (its Config is needed by the recipe settings the crops bind).</summary>
    internal static Plugin Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        ModLog.Init(Logger, ModName, () => ModSettings.DebugOn);
        ModLog.Info(ModName + " " + ModVersion + " loaded (dll built " +
                    File.GetLastWriteTime(typeof(Plugin).Assembly.Location).ToString("yyyy-MM-dd HH:mm:ss") +
                    ")");

        Loc.Register(CropText.En); // the bleed effect's texts, English only (PROJECT_RULES 15)
        ModSettings.Bind(Config);

        int adminShared =
            KyNetwork.ShareAdminOnly(ModSync.Sync,
                Config); // network check + server-decided settings (KydlCore KyNetwork)
        // the pure code logs through ModLog (PROJECT_RULES 8)
        RuleLog.Connect(ModLog.Verbose, () => ModSettings.DebugLog != null && ModSettings.DebugLog.Value);
        ConfigMigration.Run(Config);

        _installer = new ModInstaller(Config);
        bool installed = _installer.Install();
        KyConfigText.Register(Config); // after the last Bind: F6 / F1 texts come from English.json (1.3.0)
        ModLog.Verbose("Plugin: ModInstaller " + (installed ? "installed" : "reported a problem"));

        _harmony = new Harmony(ModGuid);
        bool patched = KyPatches.ApplyAll(_harmony, "the slap may play twice when a swing hits several targets");
        ModLog.Info(ModName + " ready" + (patched ? "" : " (patching failed, see the log)"));
        InStartup = false;
    }

    private void OnDestroy()
    {
        ModLog.Verbose($"Plugin.OnDestroy: installer present={_installer != null}");
        Dispose();
    }

    /// <summary>Takes the KY hub tabs and the patches away again.</summary>
    public void Dispose()
    {
        if (_installer != null)
        {
            _installer.Uninstall();
            _installer = null;
        }

        if (_harmony != null)
        {
            _harmony.UnpatchSelf();
            _harmony = null;
        }

        ModLog.Verbose($"Plugin: destroyed, installer gone={_installer == null}, patches gone={_harmony == null}");
    }
}
