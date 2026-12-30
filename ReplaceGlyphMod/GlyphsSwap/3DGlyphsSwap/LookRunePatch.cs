

using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx;
using HarmonyLib;
using Mono.Cecil.Cil;
using ReplaceGlyphMod.GlyphsMeshes;
using ReplaceGlyphMod.GlyphSwap;
using UnityEngine;


namespace ReplaceGlyphMod.Glyphs3DSwap;

internal class RunesData
{
	public bool IsReplaced = false;
	public bool IsRunRandomized = true; //TODO_RUN_SELECTOR: change when making run selector
	public long Seed = 100;
	public string PackName;

}

[HarmonyPatch(typeof(LookRune), nameof(LookRune.Init))]
class LookRunePatch
{
	public static Dictionary<LookRune, RunesData> ReplacedData = new();
	static readonly AccessTools.FieldRef<LookRune, MeshRenderer> _renderMeshRef = AccessTools.FieldRefAccess<LookRune, MeshRenderer>("renderMesh");

	static void Postfix(LookRune __instance)
	{
		if (ReplacedData.TryGetValue(__instance, out var data))
		{
			if (data.IsReplaced)
			{
				//TODO_RUN_SELECTOR: do rest of this method if seed/packName changed
				return;
			}
		}

		var runes = __instance.inscription.inscription.runes;
		var runeLang = __instance.inscription.inscription.language;
		List<Glyph3DData> glyphs = GetGlyph3dDataFromRunesIds(runes, runeLang);

		if (glyphs.Count == 0)
		{
			Plugin.Logger.LogWarning($"LookRunePatch: No glyphs found for runes: {string.Join(", ", runes)} in language {runeLang}, skipping mesh replacement");
			return;
		}

		var parentTransform = __instance.transform;
		if (parentTransform.childCount > 0) // already added mesh, skip
		{
			Plugin.Logger.LogWarning($"Removing {parentTransform.childCount} children");
			foreach (Transform child in parentTransform)
				UnityEngine.Object.Destroy(child.gameObject);
		}

		ReplacedData.Add(__instance, new RunesData() { IsReplaced = true });

		var lookRune = __instance.GetComponentInChildren<LookRune>();

		var meshRendererOriginal = _renderMeshRef(__instance);
		meshRendererOriginal.enabled = false;

		var gameObject = new GameObject("GlyphSwapRuneMesh");

		var meshFilter = gameObject.AddComponent<MeshFilter>();
		var meshRenderer = gameObject.AddComponent<MeshRenderer>();

		CopyMeshRendererSettings(meshRendererOriginal, meshRenderer);
		//UnityEngine.Object.Destroy(meshRendererOriginal); //TODO: remove after collection transformation table

		var transform = gameObject.transform;

		transform.SetParent(parentTransform.transform);
		transform.localPosition = Vector3.zero;

		GlyphHandler.sSingleton.StartCoroutine(ApplyChangesBasedOnLocation(transform, lookRune.gameObject.scene.name, lookRune.transform.parent.name, lookRune.name, glyphs, meshFilter, meshRenderer));

		lookRune.SetFieldValue("renderMesh", meshRenderer);

		Plugin.Logger.LogInfo($"LookRunePatch: Replaced mesh for {runes.Length} glyphs in language {runeLang}");

	}

	public static List<Glyph3DData> GetGlyph3dDataFromRunesIds(int[] runes, LanguageType runeLang)
	{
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
		return glyphs;
	}

	internal static IEnumerator ApplyChangesBasedOnLocation(Transform transform, string sceneName, string parentObjName, string objName, List<Glyph3DData> glyphs, MeshFilter meshFilter, MeshRenderer meshRenderer)
	{

		GlyphTransformationsOnLocation transformations;
		try
		{
			transformations = Glyphs3DTransformationTable.Transformations[sceneName][parentObjName][objName];
		}
		catch (KeyNotFoundException)
		{
			Plugin.Logger.LogWarning($"LookRunePatch: No transformation found for {sceneName}/{parentObjName}/{objName}");
			meshFilter.sharedMesh = Glyph3DData.CombineGlyphsToMesh(glyphs, Vector3.zero, false); //to allow placing in world during development
			yield break;
		}

		var mesh = Glyph3DData.CombineGlyphsToMesh(glyphs, transformations.AdditionalOffsetBetweenGlyphs, transformations.AreGlyphsVertical, transformations.GlyphPhraseAngle, transformations.TargetLength);
		SetColors(mesh, transformations.Colors);
		meshFilter.sharedMesh = mesh;

		if (transformations.RelatedTransformations != null)
		{
			foreach (var related in transformations.RelatedTransformations)
			{
				if (String.IsNullOrEmpty(related.Path))
					continue;

				Plugin.Logger.LogInfo($"handling related. Path:{related.Path}");

				var targetTransform = transform;

				var splitted = related.Path.Split('/');
				try
				{
					foreach (var split in splitted) //getting targetTransform from path
					{
						if (split == "p")
							targetTransform = targetTransform.parent;
						else if (split.StartsWith("c"))
						{
							var sp = split.Split('.');
							if (int.TryParse(sp[1], out var index))
							{
								targetTransform = targetTransform.GetChild(index);
							}
							else
								Plugin.Logger.LogError($"Typo in path - {sp[1]} is not a number - which was expected after child. Phrase: {split}");
						}
						else
							Plugin.Logger.LogError($"Typo in path - Fix it before moving forward. Word: {split}");
					}
				}
				catch (Exception ex)
				{
					Plugin.Logger.LogError("Didn't found target in given path\n" + ex);
					continue;
				}
				Plugin.Logger.LogInfo($"Target acquired. Name:{targetTransform.name}");

				if (related.Position != Vector3.zero)
					targetTransform.localPosition = related.Position;
				if (related.Rotation != Vector3.zero)
					targetTransform.localRotation = Quaternion.Euler(related.Rotation);
				if (related.Scale != Vector3.zero)
					targetTransform.localScale = related.Scale;

				var meshRend = targetTransform.GetComponentInChildren<MeshRenderer>();
				var meshFil = targetTransform.GetComponentInChildren<MeshFilter>();

				//Plugin.Logger.LogInfo($"Mesh. MeshData?:{related.MeshData.Length}");
				yield return ApplyMeshData(related.MeshData, targetTransform, glyphs, transformations.AreGlyphsVertical, meshRend, meshFil);

				if (related.DisableMeshRenderer)
				{
					if (meshRend != null)
						meshRend.forceRenderingOff = true;
				}

				if (related.UseVisibleMeshRendererSettings)
				{
					SetMeshRendererSettings_Visible(meshRend);
				}

			}
		}

		if (transformations.Position != Vector3.zero)
			transform.localPosition = transformations.Position;
		if (transformations.Rotation != Vector3.zero)
			transform.localRotation = Quaternion.Euler(transformations.Rotation);
		if (transformations.Scale != Vector3.zero)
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

		meshRenderer.enabled = !transformations.DisableMeshRenderer;
		if (transformations.UseVisibleMeshRendererSettings)
		{
			SetMeshRendererSettings_Visible(meshRenderer);
		}

		Plugin.Logger.LogInfo("apply");

		yield return ApplyMeshData(transformations.BackplateMesh, transform, glyphs, transformations.AreGlyphsVertical, meshRenderer, meshFilter);


		//Plugin.Logger.LogInfo("Coroutine Done");
	}

	private static IEnumerator ApplyMeshData(MeshData[] meshData, Transform parentTransform, List<Glyph3DData> glyphs, bool areGlyphsVertical, MeshRenderer meshRenderer = null, MeshFilter meshFilter = null)
	{
		if (meshData != null)
		{
			foreach (var mini in meshData)
			{
				Material miniMaterial = null;
				if (!string.IsNullOrEmpty(mini.NameOfMaterialToAssign))
				{
					var task = MaterialsList.GetMaterialFromName(mini.NameOfMaterialToAssign);
					yield return new WaitUntil(() => task.IsCompleted);

					var mat = task.Result;
					if (mat != null)
					{
						miniMaterial = mat;
					}
					else
					{
						Plugin.Logger.LogWarning($"No material {mini.NameOfMaterialToAssign} found");
					}
				}

				AddMeshOnNewGOWithMaterial(parentTransform, mini, miniMaterial, glyphs, areGlyphsVertical, meshRenderer, meshFilter);

			}
		}
	}

	private static MeshRenderer AddMeshOnNewGOWithMaterial(Transform parentTransform, MeshData meshData, Material material, List<Glyph3DData> glyphs, bool areGlyphsVertical, MeshRenderer renderer = null, MeshFilter filter = null)
	{
		var obj = new GameObject("GlyphSubMesh");
		obj.transform.SetParent(parentTransform, false);

		Plugin.Logger.LogInfo($"Created GlyphSubMesh in {parentTransform.name}");

		if (meshData.Position != Vector3.zero)
			obj.transform.localPosition = meshData.Position;
		if (meshData.Rotation != Vector3.zero)
			obj.transform.localRotation = Quaternion.Euler(meshData.Rotation);
		if (meshData.Scale != Vector3.zero)
			obj.transform.localScale = meshData.Scale;

		Plugin.Logger.LogInfo($"after position get");


		var newFilter = obj.AddComponent<MeshFilter>();
		if (meshData.IsMeshACutout)
		{
			if (meshData.CutoutBase == null)
			{
				Plugin.Logger.LogError("IsMeshACutout is true, but CutoutBase is empty - FIX! " + parentTransform.parent.name);
				return null;
			}
			var mesh = CutOutMeshes.Create(meshData.CutoutBase, glyphs, areGlyphsVertical);
			SetColors(mesh, meshData.Colors);
			newFilter.sharedMesh = mesh;
		}
		else
		{
			Mesh mesh;
			if (meshData.UseGlyphMesh)
			{
				mesh = Glyph3DData.CombineGlyphsToMesh(glyphs, meshData.AdditionalOffsetBetweenGlyphs, areGlyphsVertical, meshData.GlyphPhraseAngle, meshData.TargetLength);
			}
			else
			{
				if (meshData.Mesh == null || meshData.Mesh.vertexCount < 1)
				{
					Plugin.Logger.LogError("IsMeshACutout is false, but Mesh is empty - FIX! " + parentTransform.parent.name);
					return null;
				}
				mesh = UnityEngine.Object.Instantiate(meshData.Mesh);
			}

			SetColors(mesh, meshData.Colors);
			newFilter.sharedMesh = mesh;
		}
		Plugin.Logger.LogInfo($"after newMeshFIlter");

		var newRenderer = obj.AddComponent<MeshRenderer>();
		if (renderer != null)
			CopyMeshRendererSettings(renderer, newRenderer);

		if (material != null)
			newRenderer.sharedMaterials = new[] { material };
		else
		{
			if (renderer != null)
				newRenderer.sharedMaterials = new[] { renderer.sharedMaterial };
		}

		if (meshData.UseVisibleMeshRendererSettings)
		{
			SetMeshRendererSettings_Visible(newRenderer);
		}

		newRenderer.enabled = true;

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

	internal static void CopyMeshRendererSettings(MeshRenderer meshRendererOriginal, MeshRenderer meshRenderer)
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

	private static void SetMeshRendererSettings_Visible(MeshRenderer meshRenderer)
	{
		meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
		meshRenderer.receiveShadows = true;

	}


	public static void SetColors(Mesh mesh, SideColors colors)
	{
		if (colors.Front == default)
			return;

		SetColors(mesh, colors.Front, colors.Back, colors.Walls);
	}

	public static void SetColors(Mesh mesh, Color front, Color back, Color walls)
	{
		var colors = new Color[mesh.uv5.Length];
		var uvs = mesh.uv5;
		for (int i = 0; i < colors.Length; i++)
		{
			var uvData = uvs[i].x;
			if (uvData > 0)
				colors[i] = front;
			else if (uvData < 0)
				colors[i] = back;
			else
				colors[i] = walls;
		}
		mesh.colors = colors;
	}
}
