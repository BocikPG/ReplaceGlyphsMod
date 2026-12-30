using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ReplaceGlyphMod.GlyphPath;
using ReplaceGlyphMod.Glyphs3DSwap;
using UnityEngine;
using UnityEngine.UIElements;

namespace ReplaceGlyphMod.GlyphsMeshes;

[Serializable]
public class Glyph3DData
{
	public const float PART_OF_GLYPH_SIZE_FOR_GAP = 1.3f;
	public int GlyphID;
	public LanguageType LangType;
	public List<Region> Regions;
	[NonSerialized]
	public Mesh Mesh;
	public bool IsRegionUpToDate
	{
		get
		{
			if (Regions == null)
				return false;
			try
			{
				return _pictureCreationTimestamp == File.GetCreationTimeUtc(GlyphPathResolver.GetSpritePath(GlyphID, LangType, TextureSize.LARGE));
			}
			catch (Exception ex) { Plugin.Logger.LogError(ex); }

			return false;

		}
	}
	private DateTime _pictureCreationTimestamp;

	public Glyph3DData(int glyphId, LanguageType languageType)
	{
		GlyphID = glyphId;
		LangType = languageType;

		if (!IsRegionUpToDate)
		{
			string path = GlyphPathResolver.GetSpritePath(glyphId, LangType, TextureSize.LARGE);
			Regions = Glyph3DCreateVertData.Create(path);
			if (Regions != null)
			{
				try
				{
					_pictureCreationTimestamp = File.GetCreationTimeUtc(path);
				}
				catch (Exception ex) { Plugin.Logger.LogError("Caching creation time failed\n" + ex); }
			}
		}

		if (Regions != null)
		{
			Mesh = CreateMesh();
			Plugin.Logger.LogInfo($"Created mesh for glyph {GlyphID} in language {LangType}");
		}

	}

	public Glyph3DData(string path)
	{
		GlyphID = 0;
		LangType = LanguageType.DEVOTS; //just to prevent crashes (maybe)

		if (!IsRegionUpToDate)
		{
			Regions = Glyph3DCreateVertData.Create(path);
			if (Regions != null)
			{
				try
				{
					_pictureCreationTimestamp = File.GetCreationTimeUtc(path);
				}
				catch (Exception ex) { Plugin.Logger.LogError("Caching creation time failed\n" + ex); }
			}
		}

		if (Regions != null)
		{
			Mesh = CreateMesh();
			Plugin.Logger.LogInfo($"Created mesh for glyph in path: {path}");
		}
	}

	public Glyph3DData(List<Region> regions)
	{
		GlyphID = 0;
		LangType = LanguageType.DEVOTS; //just to prevent crashes (maybe)
		Regions = new();
		foreach (var region in regions)
		{
			Regions.Add(new Region(region));
		}
	}

	public static Mesh CombineGlyphsToMesh(List<Glyph3DData> glyphsToMerge, Vector3 additionalOffset, bool isVertical = false, float arcDegrees = 0f, float targetLength = 0)
	{
		if (glyphsToMerge.Count < 1)
			return null;
		if (glyphsToMerge.Count == 1)
		{
			return UnityEngine.Object.Instantiate(glyphsToMerge[0].Mesh);
		}

		var count = glyphsToMerge.Count;
		var sizes = new float[count];

		for (int i = 0; i < count; i++)
		{
			var bounds = glyphsToMerge[i].Mesh.bounds;
			sizes[i] = isVertical ? bounds.size.y : bounds.size.x;
		}
		float gap = isVertical ? additionalOffset.y : additionalOffset.x;
		if (targetLength > 0f)
		{
			float withoutGaps = sizes[count - 1];
			for (int i = 0; i < count - 1; i++)
				withoutGaps += sizes[i] * PART_OF_GLYPH_SIZE_FOR_GAP;

			gap = (targetLength - withoutGaps) / (count - 1);
		}

		var starts = new float[count];
		float cursor = 0;
		for (int i = 0; i < count; i++)
		{
			starts[i] = cursor;
			cursor += gap + sizes[i] * PART_OF_GLYPH_SIZE_FOR_GAP;
		}

		CombineInstance[] toCombine = new CombineInstance[count];

		arcDegrees = Mathf.Clamp(arcDegrees, -350f, 350f);

		if (Mathf.Abs(arcDegrees) < 0.1f)
		{
			for (int i = 0; i < count; i++)
			{
				var bounds = glyphsToMerge[i].Mesh.bounds;
				toCombine[i].mesh = glyphsToMerge[i].Mesh;
				toCombine[i].transform = Matrix4x4.Translate(isVertical ? new Vector3(0, cursor - bounds.min.y, 0) : new Vector3(cursor - bounds.min.x, 0, 0));

				cursor += (isVertical ? additionalOffset.y : additionalOffset.x) + (isVertical ? bounds.size.y : bounds.size.x) * PART_OF_GLYPH_SIZE_FOR_GAP;
			}
		}
		else
		{
			float len = starts[count - 1] + sizes[count - 1];
			float radius = len / (arcDegrees * Mathf.Deg2Rad);
			Vector3 along = isVertical ? Vector3.up : Vector3.right;
			Vector3 across = isVertical ? Vector3.left : Vector3.up;

			float crossMin = float.MaxValue;
			float crossMax = float.MinValue;
			foreach (var glyph in glyphsToMerge)
			{
				var bounds = glyph.Mesh.bounds;
				crossMin = Mathf.Min(crossMin, isVertical ? bounds.min.x : bounds.min.y);
				crossMax = Mathf.Max(crossMin, isVertical ? bounds.max.x : bounds.max.y);
			}
			float crossRef = (crossMin + crossMax) * 0.5f;

			for (int i = 0; i < count; i++)
			{
				var bounds = glyphsToMerge[i].Mesh.bounds;
				float alongCenter = isVertical ? bounds.center.y : bounds.center.x;

				float disFromMiddle = starts[i] + sizes[i] * 0.5f - len * 0.5f;
				float theta = disFromMiddle / radius;

				Vector3 pivot = along * alongCenter + across * crossRef;
				Vector3 position = along * (radius * Mathf.Sin(theta) + len * 0.5f) + across * (radius * Mathf.Cos(theta) - radius);

				toCombine[i].mesh = glyphsToMerge[i].Mesh;
				toCombine[i].transform = Matrix4x4.TRS(position, Quaternion.Euler(0f, 0f, -theta * Mathf.Rad2Deg), Vector3.one) * Matrix4x4.Translate(-pivot);
			}
		}

		var mesh = new Mesh();
		mesh.CombineMeshes(toCombine, true, true);

		return mesh;
	}

	public Mesh CreateMesh()
	{
		Mesh mesh = new();

		Vector3[] vectors;
		int[] triangles;
		Vector2[] colors;
		MergeRegions(out vectors, out triangles, out colors);

		mesh.vertices = vectors;
		mesh.triangles = triangles;
		mesh.uv5 = colors;

		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		mesh.RecalculateTangents();

		return mesh;
	}

	private void MergeRegions(out Vector3[] vertices, out int[] triangles, out Vector2[] colors)
	{
		List<Vector3> outputVert = new();
		List<int> outputTriangles = new();
		List<Vector2> outputColors = new();
		int verticesCounter = 0;

		foreach (var region in Regions)
		{
			verticesCounter = MergeRegionsMini(region.Vertices, region.Triangles, outputVert, outputTriangles, verticesCounter);

			for (int i = 0; i < region.Vertices.Length; i++)
				outputColors.Add(new Vector2(region.Id, 0f));
		}

		vertices = outputVert.ToArray();
		triangles = outputTriangles.ToArray();
		colors = outputColors.ToArray();
	}

	private static int MergeRegionsMini(Vector3[] vertInput, int[] triInput, List<Vector3> outputVert, List<int> outputTriangles, int verticesCounter)
	{
		for (int i = 0; i < vertInput.Length; i++)
		{
			outputVert.Add(vertInput[i]);
		}
		for (int i = 0; i < triInput.Length; i++)
		{
			outputTriangles.Add(verticesCounter + triInput[i]);
		}
		verticesCounter += vertInput.Length;
		return verticesCounter;
	}
}