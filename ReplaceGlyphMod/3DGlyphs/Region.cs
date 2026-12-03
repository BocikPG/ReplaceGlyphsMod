using System;
using System.Collections.Generic;
using LibTessDotNet;
using OpenCvSharp;
using UnityEngine;

namespace ReplaceGlyphMod.GlyphsMeshes;

[Serializable]
public class Region
{
	public int Id { get; internal set; } = 0; //positive front, negative backplate - 0 all others
	[NonSerialized]
	internal readonly List<Vec3> OuterVec3 = new();
	[NonSerialized]
	internal readonly List<List<Vec3>> HolesVec3 = new();
	internal int TotalNumberOfPoints { get; private set; } = 0;
	public Vector3[] Vertices = [];
	public int[] Triangles = [];

	private const float SHRINK_FACTOR = 0.005f;

	public Region(int id, List<Point> outer, List<List<Point>> holes)
	{
		Id = id;

		TotalNumberOfPoints = 0;
		TotalNumberOfPoints += outer.Count;


		OuterVec3 = PointsToVec3(outer);
		ShrinkPoints(OuterVec3, SHRINK_FACTOR);
		foreach (var hole in holes)
		{
			TotalNumberOfPoints += hole.Count;
			var holeVec3 = PointsToVec3(hole);
			HolesVec3.Add(holeVec3);
			ShrinkPoints(holeVec3, SHRINK_FACTOR);
		}
	}

	public Region(Region toCopy)
	{
		Id = toCopy.Id;

		OuterVec3 = new(toCopy.OuterVec3);
		HolesVec3 = new(toCopy.HolesVec3.Count);
		foreach (var hole in toCopy.HolesVec3)
		{
			HolesVec3.Add(new(hole));
		}

		TotalNumberOfPoints = toCopy.TotalNumberOfPoints;

		Vertices = new Vector3[toCopy.Vertices.Length];
		for (int i = 0; i < toCopy.Vertices.Length; i++)
		{
			Vertices[i] = toCopy.Vertices[i];
		}

		Triangles = new int[toCopy.Triangles.Length];
		for (int i = 0; i < toCopy.Triangles.Length; i++)
		{
			Triangles[i] = toCopy.Triangles[i];
		}
	}

	public Region(int id)
	{
		Id = id;
	}

	private void ShrinkPoints(List<Vec3> vecList, float factor)
	{
		for (int i = 0; i < vecList.Count; i++)
		{
			var point = vecList[i];
			var newPoint = new Vec3(point.X * factor, point.Y * factor, point.Z * factor);
			vecList[i] = newPoint;
		}
	}

	private List<Vec3> PointsToVec3(List<Point> input)
	{
		var output = new List<Vec3>();

		foreach (var point in input)
		{
			output.Add(new Vec3(point.X, point.Y, 0));
		}

		return output;
	}
}