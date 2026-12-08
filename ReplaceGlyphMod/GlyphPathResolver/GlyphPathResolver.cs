using System.Collections.Generic;
using System.IO;
using BepInEx;

namespace ReplaceGlyphMod.GlyphPath;

public static class GlyphPathResolver
{
	private const string MOD_PATH = "ReplaceGlyphMod";
	private const string DATA_PACK_PATH = "DataPack";
	private const string SPECIAL_SHAPES_PATH = "SpecialShapes";
	private const string DEVOTEES_FOLDER = "Devotee";
	private const string WARRIORS_FOLDER = "Warrior";
	private const string BARDS_FOLDER = "Bard";
	private const string ALCHEMISTS_FOLDER = "Alchemist";
	private const string ANCHORITES_FOLDER = "Anchorites";
	private const int DEVOTEES_GLYPH_COUNT = 34;
	private const int WARRIORS_GLYPH_COUNT = 36;
	private const int BARDS_GLYPH_COUNT = 42;
	private const int ALCHEMISTS_GLYPH_COUNT = 42;
	private const int ANCHORITES_GLYPH_COUNT = 32;


	public static List<string> GetLanguageGlyphPaths(LanguageType languageType, TextureSize languageSize = TextureSize.LARGE, long seed = 100) //TODO: seed changes
	{
		List<string> langGlyphPaths = new();
		for (int i = 0; i < GetLanguageCount(languageType); i++)
		{
			langGlyphPaths.Add(GetSpritePath(i, languageType, languageSize, seed));
		}
		return langGlyphPaths;
	}

	public static string GetSpritePath(int runeId, LanguageType languageType, TextureSize size, long seed = 100) //TODO: seed changes
	{
		return GetSpritePath(runeId.ToString(), languageType, size, seed);
	}
	public static string GetSpritePath(string runeId, LanguageType languageType, TextureSize size, long seed = 100) //TODO: seed changes
	{
		return Path.Combine(Paths.PluginPath, MOD_PATH, DATA_PACK_PATH, seed.ToString(), SelectFolder(languageType), SelectSizePath(size), runeId + ".png");
	}

	public static string GetSpecialSpritePath(string shapeName)
	{
		return Path.Combine(Paths.PluginPath, MOD_PATH, SPECIAL_SHAPES_PATH, shapeName + ".png");
	}


	private static string SelectFolder(LanguageType languageType)
	{
		switch (languageType)
		{
			case LanguageType.DEVOTS:
				return DEVOTEES_FOLDER;
			case LanguageType.GUERRIERS:
				return WARRIORS_FOLDER;
			case LanguageType.BARDES:
				return BARDS_FOLDER;
			case LanguageType.ALCHIMISTES:
				return ALCHEMISTS_FOLDER;
			case LanguageType.RECLUS:
				return ANCHORITES_FOLDER;
		}
		return "";
	}

	private static int GetLanguageCount(LanguageType languageType)
	{
		switch (languageType)
		{
			case LanguageType.DEVOTS:
				return DEVOTEES_GLYPH_COUNT;
			case LanguageType.GUERRIERS:
				return WARRIORS_GLYPH_COUNT;
			case LanguageType.BARDES:
				return BARDS_GLYPH_COUNT;
			case LanguageType.ALCHIMISTES:
				return ALCHEMISTS_GLYPH_COUNT;
			case LanguageType.RECLUS:
				return ANCHORITES_GLYPH_COUNT;
		}
		return 0;
	}

	private static string SelectSizePath(TextureSize size)
	{
		return $"{SelectSize(size, true)}x{SelectSize(size, false)}";
	}

	public static int SelectSize(TextureSize size, bool getWidth)
	{
		switch (size)
		{
			case TextureSize.SMALL:
				if (getWidth)
					return 100;
				else
					return 100;
			case TextureSize.LARGE:
				if (getWidth)
					return 252;
				else
					return 252;
			case TextureSize.BARD_SPECIAL:
				if (getWidth)
					return 20;
				else
					return 100;
		}

		return 0;
	}


}

public enum TextureSize
{
	SMALL,
	LARGE,
	BARD_SPECIAL
}
