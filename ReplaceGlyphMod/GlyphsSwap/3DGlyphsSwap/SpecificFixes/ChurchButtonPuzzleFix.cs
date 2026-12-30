using System.Collections;
using System.Collections.Generic;
using HarmonyLib;
using ReplaceGlyphMod.GlyphSwap;
using UnityEngine;

namespace ReplaceGlyphMod.Glyphs3DSwap;

[HarmonyPatch(typeof(ChurchButtonPuzzle), nameof(ChurchButtonPuzzle.Init))]
class ChurchButtonPuzzleFix
{
	public static Dictionary<ChurchButtonPuzzle, RunesData> ReplacedData = new();
	public static Dictionary<ChurchButtonPuzzle, Transform> ButtonStorage = new();

	static void Postfix(ChurchButtonPuzzle __instance)
	{
		if (ReplacedData.TryGetValue(__instance, out var data))
		{
			if (data.IsReplaced)
			{
				//TODO_RUN_SELECTOR: do rest of this method if seed/packName changed
				return;
			}

		}

		var meshRenderer = __instance.runeMesh;
		var transform = meshRenderer.transform;
		var glyphs = LookRunePatch.GetGlyph3dDataFromRunesIds(__instance.GetRunes(), __instance.GetLanguageType());
		var meshFilter = meshRenderer.GetComponent<MeshFilter>();
		ReplacedData.Add(__instance, new RunesData { IsReplaced = true });

		GlyphHandler.sSingleton.StartCoroutine(LookRunePatch.ApplyChangesBasedOnLocation(transform, __instance.gameObject.scene.name, __instance.transform.parent.name, __instance.name, glyphs, meshFilter, meshRenderer));

		GlyphHandler.sSingleton.StartCoroutine(LookForChildToAssign(__instance, transform));
	}

	public static IEnumerator LookForChildToAssign(ChurchButtonPuzzle __instance, Transform transform)
	{
		yield return new WaitUntil(() => transform.childCount >= 2);
		__instance.runeMesh = transform.GetChild(1).GetComponent<MeshRenderer>();
		ButtonStorage.Add(__instance, transform.GetChild(0));
	}
}

[HarmonyPatch(typeof(ChurchButtonPuzzle), nameof(ChurchButtonPuzzle.MoveElement))]
class ChurchButtonPuzzleDragFix
{
	static void Postfix(ChurchButtonPuzzle __instance, Vector3 targetPosition)
	{
		__instance.runeMesh.transform.position = targetPosition + __instance.runeMesh.transform.parent.TransformVector(new Vector3(-0.0541f, -0.0409f, -0.057f));
		if (ChurchButtonPuzzleFix.ButtonStorage.TryGetValue(__instance, out var trans))
		{
			trans.position = targetPosition + new Vector3(-0.0045f, 0.0038f, 0.1286f);//new Vector3(0.0076f, 0.0098f, -0.0356f);
		}
	}
}