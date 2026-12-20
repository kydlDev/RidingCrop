// CropText.cs - the mod's own player texts (English, for Loc.Register; players add other languages as files)

using System.Collections.Generic;

namespace RidingCrop.Core;

/// <summary>The status effect texts of the riding crops. English only (PROJECT_RULES 15).</summary>
internal static class CropText
{
    /// <summary>Key to English text. {0} = damage per second, {1} = seconds.</summary>
    internal static readonly Dictionary<string, string> En = new()
    {
        { "ridingcrop_status_bleeding", "Bleeding" },
        { "ridingcrop_status_bleeding_tooltip", "Bleeding: {0} damage per second for {1} seconds." }
    };
}
