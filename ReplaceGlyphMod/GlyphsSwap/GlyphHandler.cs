

using System;
using System.Collections;
using System.Collections.Generic;
using ReplaceGlyphMod.GlyphPath;
using ReplaceGlyphMod.Glyphs3DSwap;
using ReplaceGlyphMod.GlyphsMeshes;
using UnityEngine;


namespace ReplaceGlyphMod.GlyphSwap;

public class GlyphHandler : MonoBehaviour
{
    public Journal Journal;

    public JournalLanguageUI DevoteeLanguage;
    public JournalLanguageUI WarriorLanguage;
    public JournalLanguageUI BardLanguage;
    public JournalLanguageUI AlchemistLanguage;
    public JournalLanguageUI AnchoritesLanguage;
    public Dictionary<LanguageType, Dictionary<int, Glyph3DData>> Glyphs3DStorage;
    public Dictionary<string, Glyph3DData> SpecialShapesStorage;

    public static GlyphHandler sSingleton;

    public void Awake()
    {
        StartCoroutine(nameof(Init));
        sSingleton = this;
    }

    public IEnumerator Init()
    {
        while (GameController.GetInstance() == null || GameController.GetInstance().GetJournal() == null)
            yield return null;

        Journal = GameController.GetInstance().GetJournal();
        DevoteeLanguage = Journal.devotLanguage;
        WarriorLanguage = Journal.guerrierLanguage;
        BardLanguage = Journal.bardeLanguage;
        AlchemistLanguage = Journal.alchimisteLanguage;
        AnchoritesLanguage = Journal.reclusLanguage;

        SwapAllGlyphs();

        Create3DGlyphsStorage();
        CreateSpecialShapesStorage();

        SwapInventoryRunes();

    }

    private void SwapAllGlyphs()
    {
        SwapGlyphs.SwapGlyphsSeedBased(DevoteeLanguage.keys);
        SwapGlyphs.SwapGlyphsSeedBased(WarriorLanguage.keys);
        SwapGlyphs.SwapGlyphsSeedBased(BardLanguage.keys);
        SwapGlyphs.SwapGlyphsSeedBased(AlchemistLanguage.keys);
        SwapGlyphs.SwapGlyphsSeedBased(AnchoritesLanguage.keys);

        SwapGlyphs.SwapBardeSpecialSprites(FindObjectsOfType<BulleUI>(true));
    }

    private void Create3DGlyphsStorage()
    {
        Glyphs3DStorage = new()
        {
            { LanguageType.DEVOTS, Create3DGlyphsStorageList(DevoteeLanguage.keys) },
            { LanguageType.GUERRIERS, Create3DGlyphsStorageList(WarriorLanguage.keys) },
            { LanguageType.BARDES, Create3DGlyphsStorageList(BardLanguage.keys) },
            { LanguageType.ALCHIMISTES, Create3DGlyphsStorageList(AlchemistLanguage.keys) },
            { LanguageType.RECLUS, Create3DGlyphsStorageList(AnchoritesLanguage.keys) }
        };
    }

    private void CreateSpecialShapesStorage()
    {
        SpecialShapesStorage = new()
        {
            {
                "CoatOfArms", new Glyph3DData(GlyphPathResolver.GetSpecialSpritePath("CoatOfArms"))
            },
            {
                "Plaque", new Glyph3DData(GlyphPathResolver.GetSpecialSpritePath("Plaque"))
            },
            {
                "Plaque4Glyphs", new Glyph3DData(GlyphPathResolver.GetSpecialSpritePath("Plaque4Glyphs"))
            },
            {
                "Circle", new Glyph3DData(GlyphPathResolver.GetSpecialSpritePath("Circle"))
            },
        };
    }

    private Dictionary<int, Glyph3DData> Create3DGlyphsStorageList(JournalKeyUI[] journalKey)
    {
        Dictionary<int, Glyph3DData> list = new();
        for (int i = 0; i < journalKey.Length; i++)
        {
            try
            {
                list.Add(journalKey[i].runeId, new Glyph3DData(journalKey[i].runeId, journalKey[i].GetLanguageType()));
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"GlyphHandler: Error creating Glyph3DData for rune {journalKey[i].runeId} in language {journalKey[i].GetLanguageType()}: {ex}");
            }
        }

        return list;
    }

    private void SwapInventoryRunes()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByName("Tour");
        var lookRunes = new List<InventoryLookRune>();

        foreach(var root in scene.GetRootGameObjects())
            lookRunes.AddRange(root.GetComponentsInChildren<InventoryLookRune>(true));

        InventoryLookRuneSwap.Swap(lookRunes);
    }

}