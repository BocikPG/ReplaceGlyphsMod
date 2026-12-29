using System;
using System.Collections.Generic;
using ReplaceGlyphMod.GlyphsMeshes;
using UnityEngine;

public static class BackPlateMeshes
{
	public static readonly MeshData CardBackplateMesh = new MeshData
	{
		Mesh = CreateQuadMesh(0.17f, 0.055f, 0.01f),
		NameOfMaterialToAssign = "DecorsCombined" //TODO: replace this color
	};

	public struct MeshData
	{
		public Mesh Mesh; 				// used only if(IsMeshACutout == false)
		public Glyph3DData CutoutBase; 	// used only if(IsMeshACutout == true)
		public bool IsMeshACutout; 		// if yes then mesh is specialBase and glyphs are taken from current location
		public string NameOfMaterialToAssign;
		public SideColors Colors;
		public Vector3 Position;
		public Vector3 Rotation;
		public Vector3 Scale;
		public Vector3 offset;
	}

	public static Mesh CreateQuadMesh(float x, float y, float z = 0.01f)
	{
		Mesh mesh = new Mesh();

		Vector3[] vertices = new Vector3[8]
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