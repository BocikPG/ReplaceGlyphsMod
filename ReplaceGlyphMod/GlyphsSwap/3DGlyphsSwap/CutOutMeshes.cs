using System;
using System.Collections.Generic;
using LibTessDotNet;
using ReplaceGlyphMod;
using ReplaceGlyphMod.GlyphsMeshes;
using UnityEngine;

public static class CutOutMeshes
{
	private const float Z_STEP = 0.1f;

	public static Mesh Create(Glyph3DData specialBase, List<Glyph3DData> glyphs, bool areGlyphsVertical)
	{
		var glyphData = new Glyph3DData(specialBase.Regions);
		glyphData.Regions.RemoveAll(r => r.Id <= 0);

		foreach (var outer in glyphData.Regions[0].OuterVec3)
		{
			Plugin.Logger.LogInfo($"Outer base start point: {outer}");
		}
		foreach (var outer in glyphData.Regions[0].HolesVec3)
		{
			Plugin.Logger.LogInfo($"Hole base start point{outer}");
		}

		var center = specialBase.Mesh.bounds.center;

		float maxPhraseSize = 0;
		for (int i = 0; i < glyphs.Count; i++)
		{
			if (areGlyphsVertical)
				maxPhraseSize += glyphs[i].Mesh.bounds.max.y * 0.9f;
			else
				maxPhraseSize += glyphs[i].Mesh.bounds.max.x * 0.9f;

			if (i < glyphs.Count - 1)
			{
				if (areGlyphsVertical)
					maxPhraseSize += glyphs[i].Mesh.bounds.max.y * (1f - 0.9f);
				else
					maxPhraseSize += glyphs[i].Mesh.bounds.max.x * (1f - 0.9f);
			}
		}

		float cursor = 0;
		if (areGlyphsVertical)
			cursor = center.y - maxPhraseSize * 0.5f;
		else
			cursor = center.x - maxPhraseSize * 0.5f;


		for (int i = 0; i < glyphs.Count; i++)
		{
			var bounds = glyphs[i].Mesh.bounds;

			Vector2 shift;

			if (areGlyphsVertical)
				shift = new(center.x - bounds.center.x, cursor - bounds.min.y);
			else
				shift = new(cursor - bounds.min.x, center.y - bounds.center.y);

			foreach (var region in glyphs[i].Regions)
			{
				if (region.Id <= 0)
					continue;

				glyphData.Regions[0].HolesVec3.Add(ShiftAndReverse(region.OuterVec3, shift));
				foreach (var hole in region.HolesVec3)
				{
					glyphData.Regions[0].HolesVec3.Add(ShiftAndReverse(hole, shift));
				}

			}

			cursor += (areGlyphsVertical ? bounds.size.y : bounds.size.x) * 0.9f;
		}

		foreach (var outer in glyphData.Regions[0].OuterVec3)
		{
			Plugin.Logger.LogInfo($"Outer base end point: {outer}");
		}
		foreach (var outer in glyphData.Regions[0].HolesVec3)
		{
			foreach (var hole in outer)
				Plugin.Logger.LogInfo($"Hole base end point{hole}");
		}

		Glyph3DCreateVertData.Tessellate(glyphData.Regions, WindingRule.EvenOdd);
		Glyph3DCreateVertData.CreateBackPlate(glyphData.Regions, Z_STEP);
		Glyph3DCreateVertData.CreateWalls(glyphData.Regions, Z_STEP);

		glyphData.Mesh = glyphData.CreateMesh();

		return glyphData.Mesh;


	}

	private static List<Vec3> ShiftAndReverse(List<Vec3> vecs, Vector2 shift)
	{
		List<Vec3> result = new(vecs.Count);
		foreach (var point in vecs)
		{
			result.Add(new Vec3(point.X + shift.x, point.Y + shift.y, point.Z));
		}
		result.Reverse();
		return result;
	}
}