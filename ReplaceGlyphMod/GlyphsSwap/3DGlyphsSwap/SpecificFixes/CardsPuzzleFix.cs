using HarmonyLib;
using UnityEngine;

namespace ReplaceGlyphMod.Glyphs3DSwap;

[HarmonyPatch(typeof(CardsPuzzle), nameof(CardsPuzzle.StartInteraction))]
class CardsPuzzleFix
{
	static readonly AccessTools.FieldRef<LookRune, MeshRenderer> _renderMeshRef = AccessTools.FieldRefAccess<LookRune, MeshRenderer>("renderMesh");
	static void Postfix(CardsPuzzle __instance)
	{
		foreach (var card in __instance.cards)
		{
			foreach (var rune in card.runes)
			{
				_renderMeshRef(rune) = rune.transform.GetChild(0).GetComponent<MeshRenderer>();
			}
		}

	}
}