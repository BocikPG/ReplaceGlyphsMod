using System;
using System.Collections.Generic;
using LibTessDotNet;
using ReplaceGlyphMod;
using ReplaceGlyphMod.GlyphsMeshes;
using UnityEngine;

public static class CutOutMeshes
{
	private const float Z_STEP = 0.1f;
	public const float PART_OF_GLYPH_SIZE_FOR_GAP = 1.3f;

	public static Mesh Create(Glyph3DData specialBase, List<Glyph3DData> glyphs, bool areGlyphsVertical)
	{
		var glyphData = new Glyph3DData(specialBase.Regions);
		glyphData.Regions.RemoveAll(r => r.Id <= 0);

		var center = specialBase.Mesh.bounds.center;

		float maxPhraseSize = 0;
		for (int i = 0; i < glyphs.Count; i++)
		{
			maxPhraseSize += (areGlyphsVertical ? glyphs[i].Mesh.bounds.size.y : glyphs[i].Mesh.bounds.size.x) * PART_OF_GLYPH_SIZE_FOR_GAP;
		}

		maxPhraseSize -= (areGlyphsVertical ? glyphs[glyphs.Count -1].Mesh.bounds.size.y : glyphs[glyphs.Count -1].Mesh.bounds.size.x) * (PART_OF_GLYPH_SIZE_FOR_GAP - 1f);

		float cursor = 0;
		cursor = (areGlyphsVertical ? center.y : center.x) - maxPhraseSize * 0.5f;

		for (int i = 0; i < glyphs.Count; i++)
		{
			var bounds = glyphs[i].Mesh.bounds;
			Vector2 shift = areGlyphsVertical ? new(center.x - bounds.center.x, cursor - bounds.min.y) : new(cursor - bounds.min.x, center.y - bounds.center.y);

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

			cursor += (areGlyphsVertical ? bounds.size.y : bounds.size.x) * PART_OF_GLYPH_SIZE_FOR_GAP;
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