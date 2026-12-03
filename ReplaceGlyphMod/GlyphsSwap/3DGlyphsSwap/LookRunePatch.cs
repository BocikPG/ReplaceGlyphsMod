

using System;
using System.Collections.Generic;
using HarmonyLib;
using ReplaceGlyphMod.GlyphsMeshes;
using ReplaceGlyphMod.GlyphSwap;
using UnityEngine;

namespace ReplaceGlyphMod;

[HarmonyPatch(typeof(LookRune), nameof(LookRune.Init))]
class LookRunePatch
{
	static readonly AccessTools.FieldRef<LookRune, MeshRenderer> _renderMeshRef = AccessTools.FieldRefAccess<LookRune, MeshRenderer>("renderMesh");

	static void Postfix(LookRune __instance)
	{
		var runes = __instance.inscription.inscription.runes;
		var runeLang = __instance.inscription.inscription.language;
		List<Glyph3DData> glyphs = new();
		for (int i = 0; i < runes.Length; i++)
		{
			if (!GlyphHandler.sSingleton.Glyphs3DStorage[runeLang].TryGetValue(runes[i], out var glyphData))
			{
				Plugin.Logger.LogWarning($"LookRunePatch: Glyph3DData for rune {runes[i]} in language {runeLang} not found, skipping");
				continue;
			}
			glyphs.Add(glyphData);
		}

		var meshFilter = __instance.GetComponentInChildren<MeshFilter>();

		meshFilter.sharedMesh = Glyph3DData.CombineGlyphsToMesh(glyphs, Vector3.zero, runeLang == LanguageType.GUERRIERS ? true : false);

		Plugin.Logger.LogInfo($"LookRunePatch: Replaced mesh for {runes.Length} glyphs in language {runeLang}");
	}
}