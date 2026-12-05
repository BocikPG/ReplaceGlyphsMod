

using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx;
using HarmonyLib;
using ReplaceGlyphMod.GlyphsMeshes;
using ReplaceGlyphMod.GlyphSwap;
using UnityEngine;
using static BackPlateMeshes;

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

		var mesh = Glyph3DData.CombineGlyphsToMesh(glyphs, Vector3.zero, runeLang == LanguageType.GUERRIERS ? true : false);

		var transform = gameObject.transform;

		transform.SetParent(meshRendererOriginal.transform);
		transform.localPosition = Vector3.zero;

		meshFilter.sharedMesh = mesh;

		GlyphHandler.sSingleton.StartCoroutine(ApplyChangesBasedOnLocation(transform, lookRune.gameObject.scene.name, lookRune.transform.parent.name, lookRune.name, meshFilter, meshRenderer));

		meshRenderer.enabled = true;
		lookRune.SetFieldValue("renderMesh", meshRenderer);

		Plugin.Logger.LogInfo($"LookRunePatch: Replaced mesh for {runes.Length} glyphs in language {runeLang}");
	}

	private static IEnumerator ApplyChangesBasedOnLocation(Transform transform, string sceneName, string parentObjName, string objName, MeshFilter meshFilter, MeshRenderer meshRenderer)
	{
		var mesh = meshFilter.sharedMesh;


		GlyphTransformationsOnLocation transformations;
		try
		{
			transformations = Glyphs3DTransformationTable.Transformations[sceneName][parentObjName][objName];
		}
		catch (KeyNotFoundException)
		{
			Plugin.Logger.LogWarning($"LookRunePatch: No transformation found for {sceneName}/{parentObjName}/{objName}");
			yield break;
		}

		if (transformations.ParentTransformations != null)
			foreach (var parentTransform in transformations.ParentTransformations)
			{
				if (parentTransform.Position != Vector3.zero)
					transform.parent.localPosition = parentTransform.Position;
				if (parentTransform.Rotation != Vector3.zero)
					transform.parent.localRotation = Quaternion.Euler(parentTransform.Rotation);
				if (parentTransform.Scale != Vector3.zero)
					transform.parent.localScale = parentTransform.Scale;
			}

		transform.localPosition = transformations.Position;
		transform.localRotation = Quaternion.Euler(transformations.Rotation);
		transform.localScale = transformations.Scale;

		if (transformations.NameOfMaterialToAssign != null && !transformations.NameOfMaterialToAssign.IsNullOrWhiteSpace())
		{
			var task = MaterialsList.GetMaterialFromName(transformations.NameOfMaterialToAssign);
			yield return new WaitUntil(() => task.IsCompleted);
			if (!task.IsFaulted)
			{
				Plugin.Logger.LogInfo("result");
				var mat = task.Result;
				Plugin.Logger.LogInfo(mat);
				if (mat != null)
				{
					meshRenderer.sharedMaterial = mat;
				}
			}
		}

		if (transformations.BackplateMesh != null)
		{
			foreach (var plate in transformations.BackplateMesh)
			{
				if (plate.Mesh == null || plate.Mesh.vertexCount < 1)
					continue;

				Material plateMat = null;
				if (!string.IsNullOrEmpty(plate.NameOfMaterialToAssign))
				{
					var task = MaterialsList.GetMaterialFromName(plate.NameOfMaterialToAssign);
					yield return new WaitUntil(() => task.IsCompleted);

					var mat = task.Result;
					if (mat != null)
					{
						plateMat = mat;
					}
					else
					{
						Plugin.Logger.LogWarning($"No material {plate.NameOfMaterialToAssign} found");
					}
				}

				AddBackplatesWithMaterial(meshFilter, meshRenderer, plate, plateMat);

			}

		}

		meshFilter.sharedMesh = mesh;

		//Plugin.Logger.LogInfo("Coroutine Done");
	}

	private static MeshRenderer AddBackplatesWithMaterial(MeshFilter filter, MeshRenderer renderer, MeshData meshData, Material material)
	{
		var obj = new GameObject("GlyphBackplate");
		obj.transform.SetParent(filter.transform, false);

		var bounds = filter.sharedMesh.bounds;
		var target = new Vector3(bounds.center.x, bounds.center.y, bounds.min.z - meshData.Mesh.bounds.extents.z);
		obj.transform.localPosition = target - meshData.Mesh.bounds.center + meshData.offset;

		var newFilter = obj.AddComponent<MeshFilter>();
		newFilter.sharedMesh = meshData.Mesh;

		var newRenderer = obj.AddComponent<MeshRenderer>();
		CopyMeshRendererSettings(renderer, newRenderer);

		if (material != null)
			newRenderer.sharedMaterials = new[] { material };
		else
			newRenderer.sharedMaterials = new[] { renderer.sharedMaterial };

		return newRenderer;
	}

	private static async void AssignSharedMaterial(MeshRenderer meshRenderer, MeshData backplateMesh)
	{
		int length = meshRenderer.sharedMaterials.Length;
		var sharedMaterials = new Material[length + 1];

		meshRenderer.sharedMaterials.CopyTo(sharedMaterials, 0);
		sharedMaterials[length] = await MaterialsList.GetMaterialFromName(backplateMesh.NameOfMaterialToAssign);
		meshRenderer.sharedMaterials = sharedMaterials;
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
