using System;
using System.Collections.Generic;
using HarmonyLib;
using ReplaceGlyphMod.GlyphsMeshes;
using UnityEngine;

namespace ReplaceGlyphMod.Glyphs3DSwap;

internal static class BackPlateMeshes
{
	public static readonly MeshData CardBackplateMesh = new MeshData
	{
		Mesh = CreateQuadMesh(0.17f, 0.055f, 0.01f),
		NameOfMaterialToAssign = "DecorsCombined",
		Colors = SideColors.Uniform(ColorsList.Devotee_BrightYellow),
		Scale = new(1.11f, 0.9f, 1f),
		Position = new(0.128f, 0.125f, 0f)
	};
	public static readonly MeshData CarrefourBackplateMesh = new MeshData
	{
		Mesh = CreateQuadMesh(1f, 1f, 1f),
		NameOfMaterialToAssign = "DecorsCombined",
		Colors = SideColors.Uniform(ColorsList.Devotee_BrightYellow),
		Scale = new(0.06f, 0.06f, 0.05f),
		Position = new(0.1243f, 0.1319f, -0.0312f)
	};
	public static readonly MeshData ChurchPuzzleBackplateMesh = new MeshData
	{
		Mesh = CreateQuadMesh(1f, 1f, 1f),
		NameOfMaterialToAssign = "DecorsCombined",
		Colors = SideColors.Uniform(ColorsList.Devotee_BrightYellow),
		Scale = new(0.025f, 0.025f, 0.025f),
	};

	public static Mesh CreateQuadMesh(float x, float y, float z = 0.01f)
	{
		Mesh mesh = new Mesh();

		Vector3[] corners = new Vector3[8]
		{
			new Vector3 (-x, -y, -z),
			new Vector3 (x, -y, -z),
			new Vector3 (x, y, -z),
			new Vector3 (-x, y, -z),
			new Vector3 (-x, y, z),
			new Vector3 (x, y, z),
			new Vector3 (x, -y, z),
			new Vector3 (-x, -y, z)
		};

		int[] cornersOrder = new int[36]
		{
			0, 2, 1, //face front
			0, 3, 2,
			2, 3, 4, //face top
			2, 4, 5,
			1, 2, 5, //face right
			1, 5, 6,
			0, 7, 4, //face left
			0, 4, 3,
			5, 4, 7, //face back
			5, 7, 6,
			0, 6, 7, //face bottom
			0, 1, 6
		};

		int[] faceIds = { 1, 0, 0, 0, -1, 0 };

		var vertices = new Vector3[cornersOrder.Length];
		var triangles = new int[cornersOrder.Length];
		var ids = new Vector2[cornersOrder.Length];

		for (int i = 0; i < cornersOrder.Length; i++)
		{
			vertices[i] = corners[cornersOrder[i]];
			triangles[i] = i;
			ids[i] = new Vector2(faceIds[i / 6], 0f);
		}

		mesh.vertices = vertices;
		mesh.triangles = triangles;
		mesh.uv5 = ids;

		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		mesh.RecalculateTangents();

		return mesh;
	}

	private static Mesh _cubeMesh;

	private static Mesh GetCubeMesh()
	{
		if (_cubeMesh != null)
			return _cubeMesh;

		Mesh mesh = new Mesh();

		Vector3[] vertices = new Vector3[8]
		{
			new Vector3 (-0.5f, -0.5f, -0.5f),
			new Vector3 (0.5f, -0.5f, -0.5f),
			new Vector3 (0.5f, 0.5f, -0.5f),
			new Vector3 (-0.5f, 0.5f, -0.5f),
			new Vector3 (-0.5f, 0.5f, 0.5f),
			new Vector3 (0.5f, 0.5f, 0.5f),
			new Vector3 (0.5f, -0.5f, 0.5f),
			new Vector3 (-0.5f, -0.5f, 0.5f)
		};

		int[] triangles = new int[36]
		{
			0, 2, 1, //face front
			0, 3, 2,
			2, 3, 4, //face top
			2, 4, 5,
			1, 2, 5, //face right
			1, 5, 6,
			0, 7, 4, //face left
			0, 4, 3,
			5, 4, 7, //face back
			5, 7, 6,
			0, 6, 7, //face bottom
			0, 1, 6
		};

		mesh.vertices = vertices;
		mesh.triangles = triangles;
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		mesh.RecalculateTangents();

		_cubeMesh = mesh;
		return _cubeMesh;

	}
}

internal struct MeshData
{
	public Mesh Mesh;               // used only if(IsMeshACutout == false)
	public Glyph3DData CutoutBase;  // used only if(IsMeshACutout == true)
	public bool IsMeshACutout;      // if yes then mesh is specialBase and glyphs are taken from current location
	public string NameOfMaterialToAssign;
	public SideColors Colors;
	public Vector3 Position;
	public Vector3 Rotation;
	public Vector3 Scale;
	public Vector3 offset;
	public bool UseVisibleMeshRendererSettings;
	public float GlyphPhraseAngle;
	public float TargetLength;
	public bool UseGlyphMesh;
	public Vector3 AdditionalOffsetBetweenGlyphs;
}