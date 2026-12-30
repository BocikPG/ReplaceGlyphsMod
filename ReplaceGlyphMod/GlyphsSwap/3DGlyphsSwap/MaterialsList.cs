using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ReplaceGlyphMod;
using ReplaceGlyphMod.GlyphSwap;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ReplaceGlyphMod.Glyphs3DSwap;

internal class MaterialsList
{
	private static Dictionary<string, MaterialSource> _materialsCache = new() {
		{
			"Gallery_Yellow", new MaterialSource {
				MaterialName = "Abbaye_Jaune_1 (Instance)",
				Level = LevelType.ABBAYE,
				LevelId = 6
			}
		},
		{
			"Port_Red_Stripes", new MaterialSource {
				MaterialName = "Abbaye_Brun_1 (Instance)",
				Level = LevelType.ABBAYE,
				LevelId = 2
			}
		},
		{
			"DecorsCombined", new MaterialSource {
				MaterialName = "DecorsCombinedMat",
				Level = LevelType.ABBAYE,
				LevelId = 8
			}
		},
		{
			"ShopArea_Glyps", new MaterialSource {
				MaterialName = "Abbaye_Jaune_LowEdge_1 (Instance)",
				Level = LevelType.ABBAYE,
				LevelId = 20
			}
		}
	};

	public static async Task<Material> GetMaterialFromName(string nameOfMaterialToAssign)
	{
		try
		{
			//Plugin.Logger.LogInfo($"Material gather: {nameOfMaterialToAssign}");
			if (_materialsCache.TryGetValue(nameOfMaterialToAssign, out MaterialSource materialSource))
			{
				if (materialSource.Material != null && materialSource.Material.name == materialSource.MaterialName)
				{
					//Plugin.Logger.LogInfo($"Got cached");
					return materialSource.Material;
				}
				else
				{
					//await Task.Delay(3000);
					var mat = FindMaterialInWorld(materialSource);
					if (mat != null)
					{
						//Plugin.Logger.LogInfo($"Found in world");
						return mat;
					}
					else
					{
						Plugin.Logger.LogInfo($"Loading place");
						var placeController = GameController.GetInstance().GetPlaceController();
						placeController.LoadPlace(new PlaceId(materialSource.Level, materialSource.LevelId), false, false);
						await Task.Delay(3000);
						mat = FindMaterialInWorld(materialSource);
						if (mat != null)
						{
							Plugin.Logger.LogInfo($"Found in place");
							return mat;
						}
						else
						{
							Plugin.Logger.LogError("Didn't find the material after place loading!");
							return null;
						}
					}
				}
			}
		}
		catch (Exception ex) { Plugin.Logger.LogError(ex); }
		Plugin.Logger.LogError("Material not in list!");
		return null;
	}

	private static Material FindMaterialInWorld(MaterialSource source)
	{
		Material[] allMaterials = Resources.FindObjectsOfTypeAll<Material>();
		Plugin.Logger.LogInfo(allMaterials.Length);
		foreach (Material material in allMaterials)
		{
			//Plugin.Logger.LogInfo(material.name);
			if (material.name == source.MaterialName)
			{
				_materialsCache[source.MaterialName] = new MaterialSource
				{
					MaterialName = source.MaterialName,
					Material = material,
					Level = source.Level,
					LevelId = source.LevelId
				};
				return material;
			}
		}
		return null;
	}
}

internal struct MaterialSource
{
	public string MaterialName;
	public Material Material;
	public LevelType Level;
	public int LevelId;
}