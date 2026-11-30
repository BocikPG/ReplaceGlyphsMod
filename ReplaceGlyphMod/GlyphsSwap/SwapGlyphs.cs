

using System;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using ReplaceGlyphMod.GlyphPath;
using UnityEngine;
using UnityEngine.UI;


namespace ReplaceGlyphMod.GlyphSwap;

public static class SwapGlyphs
{
	public static long gameSeed = 100; //TODO: get from AP or change upon deciding on implementation


	public static void SwapGlyphsSeedBased(JournalKeyUI[] jKeyUI)
	{
		var langType = jKeyUI[0].GetLanguageType();
		var smallSizeWidth = GlyphPathResolver.SelectSize(TextureSize.SMALL, true);
		var smallSizeHeight = GlyphPathResolver.SelectSize(TextureSize.SMALL, false);
		var largeSizeWidth = GlyphPathResolver.SelectSize(TextureSize.LARGE, true);
		var largeSizeHeight = GlyphPathResolver.SelectSize(TextureSize.LARGE, false);

		foreach (var key in jKeyUI)
		{
			RuneData runeData = key.GetRuneData();

			string imagePathSmall = GlyphPathResolver.GetSpritePath(key.runeId, langType, TextureSize.SMALL);
			string imagePathLarge = GlyphPathResolver.GetSpritePath(key.runeId, langType, TextureSize.LARGE);

			try
			{
				ImageUtils.SetInGameSprite(imagePathSmall, key.GetRuneData(), "smallRune", smallSizeWidth, smallSizeHeight, smallSizeWidth / 2f, smallSizeHeight / 2f, true);
				ImageUtils.SetInGameSprite(imagePathLarge, key.GetRuneData(), "largeRune", largeSizeWidth, largeSizeHeight, largeSizeWidth / 2f, largeSizeHeight / 2f, true);
				ImageUtils.SetInGameSprite(imagePathLarge, key.GetRuneData(), "assignatedRune", largeSizeWidth, largeSizeHeight, largeSizeWidth / 2f, largeSizeHeight / 2f, true);

				Plugin.Logger.LogInfo($"Swapped {key.GetTranslation(I18nType.ENGLISH)}");
			}
			catch (Exception ex)
			{
				Plugin.Logger.LogError(ex + "\nat key.runeId");
			}

		}

	}

	public static void SwapGlyph(string spritePath, Image image, TextureSize size,bool cache = false)
	{


		ImageUtils.SetInGameSprite(spritePath, image, size, cache);

	}
	public static void SwapGlyph(string runeName, LanguageType languageType, Image image, TextureSize size,bool cache = false)
	{
		SwapGlyph(GlyphPathResolver.GetSpritePath(runeName, languageType, size), image, size, cache);
	}
	public static void SwapGlyph(int runeId, LanguageType languageType, Image image, TextureSize size,bool cache = false)
	{
		SwapGlyph(runeId.ToString(), languageType, image, size, cache);
	}



	internal static void SwapBardeSpecialSprites(BulleUI[] bulleList)
	{
		string leftImagePathBase = GlyphPathResolver.GetSpritePath("LeftSpecial", LanguageType.BARDES, TextureSize.BARD_SPECIAL);
		string rightImagePathBase = GlyphPathResolver.GetSpritePath("RightSpecial", LanguageType.BARDES, TextureSize.BARD_SPECIAL);

		foreach (var bulle in bulleList)
		{
			ImageUtils.SetInGameSprite(leftImagePathBase, bulle.leftBarde, 20, 100, 10f, 50f, true);
			ImageUtils.SetInGameSprite(rightImagePathBase, bulle.rightBarde, 20, 100, 10f, 50f, true);
		}

		Plugin.Logger.LogInfo($"Swapped Bard's front and end in this scene");
	}
	internal static void SwapBardeSpecialSprites(TerminalBulleUI[] bulleList)
	{
		string leftImagePathBase = GlyphPathResolver.GetSpritePath("LeftSpecial", LanguageType.BARDES, TextureSize.BARD_SPECIAL);
		string rightImagePathBase = GlyphPathResolver.GetSpritePath("RightSpecial", LanguageType.BARDES, TextureSize.BARD_SPECIAL);

		foreach (var bulle in bulleList)
		{
			ImageUtils.SetInGameSprite(leftImagePathBase, bulle.leftBarde, 20, 100, 10f, 50f, true);
			ImageUtils.SetInGameSprite(rightImagePathBase, bulle.rightBarde, 20, 100, 10f, 50f, true);
		}

		Plugin.Logger.LogInfo($"Swapped Bard's front and end in this scene");
	}



}

