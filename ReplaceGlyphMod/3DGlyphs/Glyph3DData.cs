using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ReplaceGlyphMod.GlyphPath;
using UnityEngine;

namespace ReplaceGlyphMod.GlyphsMeshes;

[Serializable]
public class Glyph3DData
{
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

	public static Mesh CombineGlyphsToMesh(List<Glyph3DData> glyphsToMerge, Vector3 additionalOffset, bool isVertical = false)
	{
		if (glyphsToMerge.Count < 1)
			return null;
		if (glyphsToMerge.Count == 1)
		{
			return UnityEngine.Object.Instantiate(glyphsToMerge[0].Mesh);
		}

		CombineInstance[] toCombine = new CombineInstance[glyphsToMerge.Count];

		float cursor = 0;
		for (int i = 0; i < glyphsToMerge.Count; i++)
		{
			var bounds = glyphsToMerge[i].Mesh.bounds;
			float min = isVertical ? bounds.min.y : bounds.min.x;
			float size = isVertical ? bounds.size.y : bounds.size.x;

			toCombine[i].mesh = glyphsToMerge[i].Mesh;
			toCombine[i].transform = Matrix4x4.Translate(isVertical ? new Vector3(0, cursor - min, 0) : new Vector3(cursor - min, 0, 0));

			cursor += (isVertical ? additionalOffset.y : additionalOffset.x) + size * CutOutMeshes.PART_OF_GLYPH_SIZE_FOR_GAP;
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