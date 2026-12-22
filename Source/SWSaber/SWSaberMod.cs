using Mlie;
using UnityEngine;
using Verse;

namespace SWSaber;

[StaticConstructorOnStartup]
internal class SWSaberMod : Mod
{
    /// <summary>
    ///     The instance of the settings to be read by the mod
    /// </summary>
    private static SWSaberMod instance;

    private static string currentVersion;

    /// <summary>
    ///     Constructor
    /// </summary>
    /// <param name="content"></param>
    public SWSaberMod(ModContentPack content) : base(content)
    {
        instance = this;
        SaberRuntime.GlowEnabled = () => Settings.LightsabersGlowEffect;
        currentVersion = VersionFromManifest.GetVersionFromModMetaData(content.ModMetaData);
    }

    /// <summary>
    ///     The instance-settings for the mod
    /// </summary>
    private SWSaberSettings Settings
    {
        get
        {
            field ??= GetSettings<SWSaberSettings>();

            return field;
        }
    }

    /// <summary>
    ///     The title for the mod-settings
    /// </summary>
    /// <returns></returns>
    public override string SettingsCategory()
    {
        return "Star Wars - Fully Functional Lightsabers";
    }

    /// <summary>
    ///     The settings-window
    ///     For more info: https://rimworldwiki.com/wiki/Modding_Tutorials/ModSettings
    /// </summary>
    /// <param name="rect"></param>
    public override void DoSettingsWindowContents(Rect rect)
    {
        var listing_Standard = new Listing_Standard();
        listing_Standard.Begin(rect);
        listing_Standard.Gap();
        listing_Standard.CheckboxLabeled("SWFFL.Glow".Translate(), ref Settings.LightsabersGlowEffect,
            "SWFFL.GlowTT".Translate());
        if (currentVersion != null)
        {
            listing_Standard.Gap();
            GUI.contentColor = Color.gray;
            listing_Standard.Label("SWFFL.CurrentModVersion".Translate(currentVersion));
            GUI.contentColor = Color.white;
        }

        listing_Standard.End();
        Settings.Write();
    }
}