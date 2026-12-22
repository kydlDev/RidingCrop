// ConfigMigration.cs - 1.0.0 had [General] Enabled and [General] DebugLogging in the same config file

using System.Collections.Generic;
using BepInEx.Configuration;
using HarmonyLib;
using KydlCore.Common;
using RidingCrop.Core;

namespace RidingCrop;

/// <summary>
///     1.0.0 had [General] Enabled and [General] DebugLogging in the same config file. Their values are carried over
///     once to [General] Enable Mod and [DebugLog] Enable, then the old lines are dropped from the file.
/// </summary>
internal static class ConfigMigration
{
    /// <summary>Imports the old values. Call after <see cref="ModSettings.Bind" />.</summary>
    /// <param name="config">The plugin's config file.</param>
    internal static void Run(ConfigFile config)
    {
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"ConfigMigration.Run(config={config})");
        }

        bool changed = Import(config, "Enabled", ModSettings.EnableMod);
        changed |= Import(config, "DebugLogging", ModSettings.DebugLog);
        if (changed)
        {
            config.Save();
        }
    }

    // BepInEx keeps the entries of the file that nothing has bound (yet) in this dictionary; it is not part of the
    // public API.
    internal static Dictionary<ConfigDefinition, string> Orphans(ConfigFile config)
    {
        // OrphanedEntries is a property in some BepInEx 5 builds and a field in others
        object value = AccessTools.Property(typeof(ConfigFile), "OrphanedEntries")?.GetValue(config, null) ??
                       AccessTools.Field(typeof(ConfigFile), "OrphanedEntries")?.GetValue(config);
        var orphans = value as Dictionary<ConfigDefinition, string>;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose(
                $"ConfigMigration.Orphans: returns {(orphans == null ? "null" : orphans.Count + " orphan(s)")}");
        }

        return orphans;
    }

    private static bool Import(ConfigFile config, string oldKey, ConfigEntry<bool> target)
    {
        var def = new ConfigDefinition("General", oldKey);
        Dictionary<ConfigDefinition, string> orphans = Orphans(config);
        string text;
        if (orphans == null || !orphans.TryGetValue(def, out text))
        {
            if (RuleLog.IsOn())
            {
                ModLog.Verbose(
                    $"ConfigMigration.Import: returns false (line 80) - inputs (config={config}, oldKey={oldKey}, " +
                    $"target={target})");
            }

            if (RuleLog.IsOn())
            {
                ModLog.Verbose(
                    $"ConfigMigration.Import: returns false (line 84) - inputs (config={config}, oldKey={oldKey}, " +
                    $"target={target})");
            }

            return false;
        }

        orphans.Remove(def);
        bool value;
        if (bool.TryParse(text, out value) && target.Value != value)
        {
            target.Value = value;
            ModLog.Info("ConfigMigration: [General] " + oldKey + " = " + value + " carried over to [" +
                        target.Definition.Section + "] " + target.Definition.Key);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose(
                $"ConfigMigration.Import: returns true (line 101) - inputs (config={config}, oldKey={oldKey}, " +
                $"target={target})");
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose(
                $"ConfigMigration.Import: returns true (line 105) - inputs (config={config}, oldKey={oldKey}, " +
                $"target={target})");
        }

        return true;
    }
}
