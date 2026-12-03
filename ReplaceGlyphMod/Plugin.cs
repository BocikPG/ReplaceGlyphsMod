using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using ReplaceGlyphMod.GlyphsMeshes;
using ReplaceGlyphMod.GlyphSwap;
using UnityEngine;

namespace ReplaceGlyphMod;

[BepInPlugin("bocik.plugins.replaceglyphmod", "Replace Glyph Mod", "0.1.0")]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
        
    private void Awake()
    {
        // Plugin startup logic
        Logger = base.Logger;
        Logger.LogInfo($"Plugin Replace Glyph Mod is loaded!");

        var harmony = new Harmony("bocik.plugins.replaceglyphmod");
        harmony.PatchAll(typeof(TerminalLinkUIPatch).Assembly);
        harmony.PatchAll();

        new Glyph3DData(0, LanguageType.BARDES);

        gameObject.AddComponent<GlyphHandler>();
    }
}
