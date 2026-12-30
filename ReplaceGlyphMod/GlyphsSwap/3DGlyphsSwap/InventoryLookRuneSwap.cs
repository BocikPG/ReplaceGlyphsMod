

using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx;
using HarmonyLib;
using ReplaceGlyphMod.GlyphsMeshes;
using ReplaceGlyphMod.GlyphSwap;
using UnityEngine;

namespace ReplaceGlyphMod.Glyphs3DSwap;

class InventoryLookRuneSwap
{
	public static void Swap(List<InventoryLookRune> lookRunes)
	{
		foreach(var rune in lookRunes)
		{
			Replace(rune);
		}
	}
	static void Replace(InventoryLookRune instance)
	{

		if (instance.transform.childCount == 1) // already added mesh, skip
			return;

		var runes = instance.inscription.inscription.runes;
		var runeLang = instance.inscription.inscription.language;
		Plugin.Logger.LogWarning("runes");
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
		glyphs.Reverse();

		if (glyphs.Count == 0)
		{
			Plugin.Logger.LogWarning($"LookRunePatch: No glyphs found for runes: {string.Join(", ", runes)} in language {runeLang}, skipping mesh replacement");
			return;
		}

		var lookRune = instance.GetComponentInChildren<InventoryLookRune>();

		var meshRendererOriginal = instance.GetComponent<MeshRenderer>();
		if(meshRendererOriginal == null)
		{
			Plugin.Logger.LogWarning($"Game not inited yet - skipping inventory swap");
			return;
		}
		meshRendererOriginal.enabled = false;

		var gameObject = new GameObject("GlyphSwapRuneMesh");

		var meshFilter = gameObject.AddComponent<MeshFilter>();
		var meshRenderer = gameObject.AddComponent<MeshRenderer>();

		LookRunePatch.CopyMeshRendererSettings(meshRendererOriginal, meshRenderer);
		//UnityEngine.Object.Destroy(meshRendererOriginal); //TODO: remove after collection transformation table

		var transform = gameObject.transform;

		transform.SetParent(meshRendererOriginal.transform);
		transform.localPosition = Vector3.zero;

		GlyphHandler.sSingleton.StartCoroutine(LookRunePatch.ApplyChangesBasedOnLocation(transform, lookRune.gameObject.scene.name, lookRune.transform.parent.name, lookRune.name, glyphs, meshFilter, meshRenderer));

		lookRune.SetFieldValue("renderMesh", meshRenderer);

		Plugin.Logger.LogInfo($"LookRunePatch: Replaced mesh for {runes.Length} glyphs in language {runeLang}");
	}
}