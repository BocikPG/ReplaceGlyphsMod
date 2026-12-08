

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LibTessDotNet;
using OpenCvSharp;
using ReplaceGlyphMod.GlyphPath;
using UnityEngine;

namespace ReplaceGlyphMod.GlyphsMeshes;

public static class Glyph3DCreateVertData
{
	private const double EPSILON = 0.9;
	private const float Z_STEP = 0.1f;

	public static List<Region> Create(string path)
	{
		var regions = CreateRegions(path);
		if (regions.Count == 0)
			return null;
		Tessellate(regions);

		CreateBackPlate(regions, Z_STEP);

		CreateWalls(regions, Z_STEP);

		return regions;
	}

	private static List<Region> CreateRegions(string path)
	{
		List<Region> regions = new();

		try
		{
			using (var mat = Cv2.ImRead(path, ImreadModes.Unchanged))
			{
				if (mat.Channels() < 4)
				{
					throw new InvalidDataException($"Couldn't read {path} - make sure the glyph is in color with alpha channel");
				}

				Cv2.ExtractChannel(mat, mat, 3); //get the alpha channel
				Cv2.Threshold(mat, mat, 127, 255, ThresholdTypes.Binary); //set to binary for better contouring

				Point[][] contour;
				HierarchyIndex[] hierarchies;

				Cv2.FindContours(mat, out contour, out hierarchies, RetrievalModes.CComp, ContourApproximationModes.ApproxSimple);

				var pictureHeight = mat.Size().Height;
				var pictureWidth = mat.Size().Width;

				for (int i = 0; i < contour.Length; i++)
				{
					if (hierarchies[i].Parent == -1)
					{
						List<Point> outerPoints = GetPointsWithGuard(contour, i);
						if (outerPoints.Count == 0)
							continue;

						ConvertToUnitySpace(outerPoints, pictureWidth, pictureHeight);

						List<List<Point>> holes = new();
						var child = hierarchies[i].Child;

						while (child != -1)
						{
							List<Point> holePoints = GetPointsWithGuard(contour, child);
							child = hierarchies[child].Next;
							if (holePoints.Count == 0)
								continue;
							ConvertToUnitySpace(holePoints, pictureWidth, pictureHeight);
							holes.Add(holePoints);
						}
						regions.Add(new Region(i + 1, outerPoints, holes));
					}
				}

			}
		}
		catch (ArgumentNullException ex)
		{
			Plugin.Logger.LogError(ex);
			return new();
		}
		catch (OpenCVException ex)
		{
			Plugin.Logger.LogError(ex);
			return new();
		}

		return regions;


		static List<Point> GetPointsWithGuard(Point[][] contour, int i)
		{
			List<Point> contourPoints = new(Cv2.ApproxPolyDP(contour[i], EPSILON, true));
			if (contourPoints.Count < 3)
			{
				contourPoints = new(contour[i]);
				if (contourPoints.Count < 3)
				{
					return new List<Point>();
				}

			}

			return contourPoints;
		}
	}

	private static void ConvertToUnitySpace(List<Point> points, int width, int height)
	{
		for (int i = 0; i < points.Count; i++)
		{
			points[i] = new Point(width - 1 - points[i].X, height - 1 - points[i].Y);
		}

		points.Reverse();
	}

	public static void Tessellate(List<Region> regions, WindingRule windingRule = WindingRule.NonZero)
	{
		// --------- DEBUG VIEW -----------------
		// using (Mat draw = new Mat(252 * 10, 252 * 10, MatType.CV_8UC3, new Scalar(0, 0, 0)))
		// {

		var tess = new Tess();

		foreach (var region in regions)
		{
			tess.AddContour(ListVec3ToVertex(region.OuterVec3), ContourOrientation.Original);
			foreach (var hole in region.HolesVec3)
			{
				tess.AddContour(ListVec3ToVertex(hole), ContourOrientation.Original);
			}

			tess.Tessellate(windingRule, ElementType.Polygons, 3);

			region.Vertices = new Vector3[tess.VertexCount];
			region.Triangles = new int[tess.ElementCount * 3];

			for (int i = 0; i < tess.VertexCount; i++)
			{
				Vec3 position = tess.Vertices[i].Position;
				region.Vertices[i] = new Vector3(position.X, position.Y, 0);
			}

			for (int i = 0; i < tess.ElementCount; i++)
			{
				int i3 = i * 3;
				region.Triangles[i3] = tess.Elements[i3];
				region.Triangles[i3 + 1] = tess.Elements[i3 + 1];
				region.Triangles[i3 + 2] = tess.Elements[i3 + 2];
				// --------- DEBUG VIEW -----------------
				// var v0 = tess.Vertices[tess.Elements[i3]].Position;
				// var v1 = tess.Vertices[tess.Elements[i3 + 1]].Position;
				// var v2 = tess.Vertices[tess.Elements[i3 + 2]].Position;
				// Console.WriteLine($"Reg:{region.Id}, output triangles:, from {region.TotalNumberOfPoints} points. ");
				// Console.WriteLine($"{i} ({v0.X},{v0.Y}), ({v1.X},{v1.Y}), ({v2.X},{v2.Y}),");
				// Cv2.Line(draw, (int)v0.X * 10, (int)v0.Y * 10, (int)v1.X * 10, (int)v1.Y * 10, Scalar.White);
				// Cv2.Line(draw, (int)v1.X * 10, (int)v1.Y * 10, (int)v2.X * 10, (int)v2.Y * 10, Scalar.White);
				// Cv2.Line(draw, (int)v2.X * 10, (int)v2.Y * 10, (int)v0.X * 10, (int)v0.Y * 10, Scalar.White);

			}

		}
		// --------- DEBUG VIEW -----------------
		// Cv2.ImWrite($"triangles.png", draw);
		// }

		static ContourVertex[] ListVec3ToVertex(List<Vec3> listOfVec3)
		{
			var vertex = new ContourVertex[listOfVec3.Count];
			for (int i = 0; i < listOfVec3.Count; i++)
			{
				vertex[i].Position = listOfVec3[i];
			}

			return vertex;
		}
	}

	public static void CreateBackPlate(List<Region> regions, float zStep)
	{
		if (zStep == 0)
			return;
		var listCopy = new List<Region>(regions);
		foreach (var region in listCopy)
		{
			var newRegion = new Region(region);

			newRegion.Id = newRegion.Id * -1;

			if (zStep < 0)
				RotateTriangleFace(newRegion);
			else
				RotateTriangleFace(region);

			MoveAllVertices(newRegion, zStep);

			regions.Add(newRegion);
		}

		static void RotateTriangleFace(Region region)
		{
			var triangles = region.Triangles;
			int length = triangles.Length;
			for (int i = 0; i < length; i += 3)
			{
				(triangles[i + 1], triangles[i + 2]) = (triangles[i + 2], triangles[i + 1]);
			}
		}

		static void MoveAllVertices(Region region, float zStep)
		{
			for (int i = 0; i < region.Vertices.Length; i++)
			{
				region.Vertices[i].z += zStep;
			}
			// ---- DEPENDING ON LATER USE --------
			// for (int i = 0; i < regionPointList.Count; i++)
			// {
			// 	var vec = regionPointList[i];
			// 	vec.Z = vec.Z + zStep;
			// 	regionPointList[i] = vec;
			// }
			// for (int i = 0; i < region.HolesVec3.Count; i++)
			// {
			// 	for (int j = 0; j < region.HolesVec3[i].Count; j++)
			// 	{
			// 		var vec = region.HolesVec3[i][j];
			// 		vec.Z = vec.Z + zStep;
			// 		region.HolesVec3[i][j] = vec;
			// 	}
			// }
		}
	}

	public static void CreateWalls(List<Region> regions, float zStep)
	{
		if (zStep == 0)
			return;
		var listCopy = new List<Region>(regions);
		foreach (var region in listCopy)
		{
			if (region.Id <= 0) //skip no front plates
				continue;

			bool isDirectedOutwards = zStep > 0 ? false : true;

			if (isDirectedOutwards)
				regions.Add(GenerateWallRegionInwards(zStep, region.OuterVec3));
			else
				regions.Add(GenerateWallRegionOutwards(zStep, region.OuterVec3));

			foreach (var hole in region.HolesVec3)
			{
				if (isDirectedOutwards)
					regions.Add(GenerateWallRegionInwards(zStep, hole));
				else
					regions.Add(GenerateWallRegionOutwards(zStep, hole));
			}

		}

		static void AssignToVert(Region outerRegion, List<Vec3> pointsList, int index, ref int verCounter, float zStep = 0)
		{
			outerRegion.Vertices[verCounter] = Ver3ToVector3(pointsList[index], zStep);
			outerRegion.Triangles[verCounter] = verCounter;
			verCounter++;
		}

		static Region GenerateWallRegionOutwards(float zStep, List<Vec3> regionPointList)
		{
			var outerRegion = new Region(0)
			{
				Vertices = new Vector3[regionPointList.Count * 2 * 3],
				Triangles = new int[regionPointList.Count * 2 * 3]
			};

			int verCounter = 0;

			for (int i = 0; i < (regionPointList.Count - 1); i++)
			{
				verCounter = AssignToVertOutWardStep(zStep, regionPointList, outerRegion, verCounter, i, i + 1);
			}

			verCounter = AssignToVertOutWardStep(zStep, regionPointList, outerRegion, verCounter, regionPointList.Count - 1, 0);

			return outerRegion;

			static int AssignToVertOutWardStep(float zStep, List<Vec3> regionPointList, Region outerRegion, int verCounter, int i, int j)
			{
				AssignToVert(outerRegion, regionPointList, i, ref verCounter);
				AssignToVert(outerRegion, regionPointList, j, ref verCounter);
				AssignToVert(outerRegion, regionPointList, i, ref verCounter, zStep);

				//second triangle
				AssignToVert(outerRegion, regionPointList, i, ref verCounter, zStep);
				AssignToVert(outerRegion, regionPointList, j, ref verCounter);
				AssignToVert(outerRegion, regionPointList, j, ref verCounter, zStep);
				return verCounter;
			}
		}

		static Region GenerateWallRegionInwards(float zStep, List<Vec3> regionPointList)
		{
			var outerRegion = new Region(0)
			{
				Vertices = new Vector3[regionPointList.Count * 2 * 3],
				Triangles = new int[regionPointList.Count * 2 * 3]
			};

			int verCounter = 0;

			for (int i = 0; i < (regionPointList.Count - 1); i++)
			{
				verCounter = AssignToVertInWardStep(zStep, regionPointList, outerRegion, verCounter, i, i + 1);
			}

			verCounter = AssignToVertInWardStep(zStep, regionPointList, outerRegion, verCounter, regionPointList.Count - 1, 0);

			return outerRegion;

			static int AssignToVertInWardStep(float zStep, List<Vec3> regionPointList, Region outerRegion, int verCounter, int i, int j)
			{
				AssignToVert(outerRegion, regionPointList, i, ref verCounter);
				AssignToVert(outerRegion, regionPointList, i, ref verCounter, zStep);
				AssignToVert(outerRegion, regionPointList, j, ref verCounter);

				//second triangle
				AssignToVert(outerRegion, regionPointList, i, ref verCounter, zStep);
				AssignToVert(outerRegion, regionPointList, j, ref verCounter, zStep);
				AssignToVert(outerRegion, regionPointList, j, ref verCounter);
				return verCounter;
			}
		}
	}


	private static Vector3 Ver3ToVector3(Vec3 vec3)
	{
		return new Vector3(vec3.X, vec3.Y, vec3.Z);
	}
	private static Vector3 Ver3ToVector3(Vec3 vec3, float z)
	{
		return new Vector3(vec3.X, vec3.Y, vec3.Z + z);
	}

}