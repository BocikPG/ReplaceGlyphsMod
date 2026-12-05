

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
		if (__instance.transform.childCount == 1) // already added mesh, skip
			return;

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
		glyphs.Reverse();

		if (glyphs.Count == 0)
		{
			Plugin.Logger.LogWarning($"LookRunePatch: No glyphs found for runes: {string.Join(", ", runes)} in language {runeLang}, skipping mesh replacement");
			return;
		}

		var lookRune = __instance.GetComponentInChildren<LookRune>();

		var meshRendererOriginal = _renderMeshRef(__instance);
		meshRendererOriginal.enabled = false;

		var gameObject = new GameObject("GlyphSwapRuneMesh");

		var meshFilter = gameObject.AddComponent<MeshFilter>();
		var meshRenderer = gameObject.AddComponent<MeshRenderer>();

		CopyMeshRendererSettings(meshRendererOriginal, meshRenderer);
		//UnityEngine.Object.Destroy(meshRendererOriginal); //TODO: remove after collection transformation table

		meshFilter.sharedMesh = Glyph3DData.CombineGlyphsToMesh(glyphs, Vector3.zero, runeLang == LanguageType.GUERRIERS ? true : false);
		meshRenderer.enabled = true;
		lookRune.SetFieldValue("renderMesh", meshRenderer);

		var transform = gameObject.transform;

		transform.SetParent(meshRendererOriginal.transform);
		transform.localPosition = Vector3.zero;

		TransformGlyphsBasedOnLocation(transform, lookRune.gameObject.scene.name, lookRune.transform.parent.name, lookRune.name);

		Plugin.Logger.LogInfo($"LookRunePatch: Replaced mesh for {runes.Length} glyphs in language {runeLang}");
	}

	private static void TransformGlyphsBasedOnLocation(Transform transform, string sceneName, string parentObjName, string objName)
	{
		GlyphTransformationsOnLocation transformations;
		try
		{
			transformations = Glyphs3DTransformationTable.Transformations[sceneName][parentObjName][objName];
		}
		catch (KeyNotFoundException)
		{
			Plugin.Logger.LogWarning($"LookRunePatch: No transformation found for {sceneName}/{parentObjName}/{objName}");
			return;
		}

		if (transformations.ParentTransformations.Position != Vector3.zero)
			transform.parent.localPosition = transformations.ParentTransformations.Position;
		if (transformations.ParentTransformations.Rotation != Vector3.zero)
			transform.parent.localRotation = Quaternion.Euler(transformations.ParentTransformations.Rotation);
		if (transformations.ParentTransformations.Scale != Vector3.zero)
			transform.parent.localScale = transformations.ParentTransformations.Scale;


		transform.localPosition = transformations.Position;
		transform.localRotation = Quaternion.Euler(transformations.Rotation);
		transform.localScale = transformations.Scale;

		if (transformations.AssignMaterialFromParentsChildObjectName != null)
		{
			try
			{
				var parentChild = transform.parent.parent.Find(transformations.AssignMaterialFromParentsChildObjectName);
				if (parentChild != null)
				{
					var giverMeshRenderer = parentChild.GetChild(0).GetComponent<MeshRenderer>();
					if (giverMeshRenderer != null)
					{
						var meshRenderer = transform.GetComponent<MeshRenderer>();
						if (meshRenderer != null)
						{
							meshRenderer.material = giverMeshRenderer.material;
							meshRenderer.materials = giverMeshRenderer.materials;
							meshRenderer.sharedMaterials = giverMeshRenderer.sharedMaterials;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Plugin.Logger.LogWarning($"LookRunePatch: Error assigning material from parent child object {transformations.AssignMaterialFromParentsChildObjectName}: {ex}");
			}
		}
	}

	private static void CopyMeshRendererSettings(MeshRenderer meshRendererOriginal, MeshRenderer meshRenderer)
	{
		meshRenderer.material = meshRendererOriginal.material;
		meshRenderer.materials = meshRendererOriginal.materials;
		meshRenderer.sharedMaterials = meshRendererOriginal.sharedMaterials;
		meshRenderer.shadowCastingMode = meshRendererOriginal.shadowCastingMode;
		meshRenderer.receiveShadows = meshRendererOriginal.receiveShadows;
		meshRenderer.lightProbeUsage = meshRendererOriginal.lightProbeUsage;
		meshRenderer.reflectionProbeUsage = meshRendererOriginal.reflectionProbeUsage;
		meshRenderer.probeAnchor = meshRendererOriginal.probeAnchor;
		meshRenderer.lightProbeProxyVolumeOverride = meshRendererOriginal.lightProbeProxyVolumeOverride;
		meshRenderer.motionVectorGenerationMode = meshRendererOriginal.motionVectorGenerationMode;
		meshRenderer.allowOcclusionWhenDynamic = meshRendererOriginal.allowOcclusionWhenDynamic;
		meshRenderer.renderingLayerMask = meshRendererOriginal.renderingLayerMask;
		meshRenderer.rendererPriority = meshRendererOriginal.rendererPriority;
		meshRenderer.sortingLayerID = meshRendererOriginal.sortingLayerID;
		meshRenderer.sortingOrder = meshRendererOriginal.sortingOrder;

		meshRenderer.gameObject.layer = meshRendererOriginal.gameObject.layer;

		if (meshRendererOriginal.HasPropertyBlock())
		{
			var propertyBlock = new MaterialPropertyBlock();
			meshRendererOriginal.GetPropertyBlock(propertyBlock);
			meshRenderer.SetPropertyBlock(propertyBlock);
		}
	}
}
