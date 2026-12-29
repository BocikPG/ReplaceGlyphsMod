using System.Collections.Generic;
using ReplaceGlyphMod.GlyphSwap;
using UnityEngine;
using static BackPlateMeshes;

public static class Glyphs3DTransformationTable
{
	public static readonly Dictionary<string, Dictionary<string, Dictionary<string, GlyphTransformationsOnLocation>>> Transformations = new()
	{
		{
			"sceneName", new Dictionary<string, Dictionary<string, GlyphTransformationsOnLocation>>()
			{
				{
					"parentObjectName", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"objectName1", new GlyphTransformationsOnLocation {
								Position = new Vector3(0f, 0f, 0f),
								Rotation = new Vector3(0f, 0f, 0f),
								Scale = new Vector3(1f, 1f, 1f)
							}
						},
						{
							"objectName2", new GlyphTransformationsOnLocation {
								Position = new Vector3(0.1f, 0.2f, 0f),
								Rotation = new Vector3(10f, 20f, 30f),
								Scale = new Vector3(1.5f, 1.5f, 1.5f)
							}
						}
					}
				}
			}
		},
		{
			"A03_ConduitsPorte", new Dictionary<string, Dictionary<string, GlyphTransformationsOnLocation>>()
			{
				{
					"A_061_Panonceau", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_1", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.2871f, 0.06f, 0.0524f),
								Rotation = new Vector3(0f, 0f, 0f),
								Scale = new Vector3(1f, 1f, 0.01f)
							}
						},
						{
							"runes_2", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.2671f, -0.3f, 0.0524f), 	//position
								Rotation = new Vector3(0f, 0f, 0f), 	//rotation
								Scale = new Vector3(1f, 1f, 0.01f)	//scale
							}
						}
					}
				}
			}
		},
		{
			"A04_Vannes", new Dictionary<string, Dictionary<string, GlyphTransformationsOnLocation>>()
			{
				{
					"A_064_Note_Egoutier", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.2446f, 1.4627f, 0.0254f),
								Rotation = new Vector3(356.3998f, 0.6f, 355.0f),
								Scale = new Vector3(0.48f, 0.48f, 0.01f)
							}
						}
					}
				}
			}
		},
		{
			"A07_Galerie", new Dictionary<string, Dictionary<string, GlyphTransformationsOnLocation>>()
			{
				{
					"A_I_BasRelief1", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_1", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.21f, -0.33f, 0.23f), 		//position
								Rotation = new Vector3(0, 0, 0), 		//rotation
								Scale = new Vector3(2.5f, 3f, 1.6f)  		//scale
							}
						},
						{
							"runes_2", new GlyphTransformationsOnLocation {
								Position = new Vector3(-2.71f, -0.33f, 0.23f), 		//position
								Rotation = new Vector3(0, 0, 0), 		//rotation
								Scale = new Vector3(3f, 3f, 1.6f)  		//scale
							}
						}
					}
				},
				{
					"A_I_BasRelief2", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_1", new GlyphTransformationsOnLocation {
								Position = new Vector3(-1.22f, -0.45f, 0.07f), 		//position
								Rotation = new Vector3(0, 0, 0), 		//rotation
								Scale = new Vector3(3.5f, 3.5f, 1.6f)  		//scale
							}
						},
						{
							"runes_2", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.97f, 1.27f, 0.15f), 		//position
								Rotation = new Vector3(0, 0, 0), 		//rotation
								Scale = new Vector3(7.5f, 7.5f, 3f)  		//scale
							}
						}
					}
				},
				{
					"A_I_BasRelief3", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_1", new GlyphTransformationsOnLocation {
								Position = new Vector3(0.62f, -0.76f, 0.09f), 		//position
								Rotation = new Vector3(0, 0, 0), 		//rotation
								Scale = new Vector3(3.5f, 3.5f, 1.6f)  		//scale
							}
						},
						{
							"runes_2", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.78f, -0.76f, 0.09f), 		//position
								Rotation = new Vector3(0, 0, 0), 		//rotation
								Scale = new Vector3(3.5f, 3.5f, 1.6f),  		//scale
								NameOfMaterialToAssign = "Gallery_Yellow" // assign material
							}
						}
					}
				},
				{
					"A_I_BasRelief4", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_1", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.64f, -0.47f, 0.06f), 		//position
								Rotation = new Vector3(0, 0, 0), 		//rotation
								Scale = new Vector3(3.5f, 3.5f, 1.6f)  		//scale
							}
						},
						{
							"runes_2", new GlyphTransformationsOnLocation {
								Position = new Vector3(-2.12f, 1.75f, -0.01f), 		//position
								Rotation = new Vector3(0, 0, 0), 		//rotation
								Scale = new Vector3(6.6f, 6.6f, 1.6f)  		//scale
							}
						},
						{
							"runes_3", new GlyphTransformationsOnLocation {
								Position = new Vector3(-1.59f, -0.47f, 0.06f), 		//position
								Rotation = new Vector3(0, 0, 0), 		//rotation
								Scale = new Vector3(3.5f, 3.5f, 1.6f)  		//scale
							}
						}
					}
				},
				{
					"A_I_BasRelief5", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes", new GlyphTransformationsOnLocation{
								Position = new Vector3(-1.189f, -0.456f, 0.045f), 		//position
								Rotation = new Vector3(0, 0, 0), 		//rotation
								Scale = new Vector3(3.5f, 3.5f, 1.6f)  		//scale
							}
						}
					}
				}
			}
		},
		{
			"A09_ZoomCartes", new Dictionary<string, Dictionary<string, GlyphTransformationsOnLocation>>()
			{
				{
					"Carte_Face_Devot", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_devot", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.025f, 0.0032f, 0.09323f), 		//position
								Rotation = new Vector3(270f, 0, 0), 		//rotation
								Scale = new Vector3(0.2f, 0.2f, 0.05f),  		//scale
								BackplateMesh = new MeshData[] { BackPlateMeshes.CardBackplateMesh }
							}
						}
					}
				},
				{
					"Carte_Face_Dieu", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_dieu", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.025f, 0.0032f, 0.09323f), 		//position
								Rotation = new Vector3(270f, 0, 0), 		//rotation
								Scale = new Vector3(0.2f, 0.2f, 0.05f),  		//scale
								BackplateMesh = new MeshData[] { BackPlateMeshes.CardBackplateMesh }
							}
						}
					}
				},
				{
					"Carte_Face_Guerrier", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_guerrier", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.025f, 0.0032f, 0.09323f), 		//position
								Rotation = new Vector3(270f, 0, 0), 		//rotation
								Scale = new Vector3(0.2f, 0.2f, 0.05f),  		//scale
								BackplateMesh = new MeshData[] { BackPlateMeshes.CardBackplateMesh }
							}
						}
					}
				},
				{
					"Carte_Face_Homme", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_homme", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.025f, 0.0032f, 0.09323f), 		//position
								Rotation = new Vector3(270f, 0, 0), 		//rotation
								Scale = new Vector3(0.2f, 0.2f, 0.05f),  		//scale
								BackplateMesh = new MeshData[] { BackPlateMeshes.CardBackplateMesh }
							}
						}
					}
				}
			}
		},
		{
			"A10_Esplanade", new Dictionary<string, Dictionary<string, GlyphTransformationsOnLocation>>()
			{
				{
					"A_070_Porte_Abbaye_Runes", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes", new GlyphTransformationsOnLocation {
								Position = new Vector3(-3.5564f, 5.2318f, -0.4018f), 		//position
								Rotation = new Vector3(0, 0, 0), 		//rotation
								Scale = new Vector3(12f, 12f, 2f),  		//scale
							}
						}
					}
				}
			}
		},
		{
			"A21_Echoppes", new Dictionary<string, Dictionary<string, GlyphTransformationsOnLocation>>()
			{
				{
					"A_095_Enseigne_Lutherie", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"A_095_rune_instrument", new GlyphTransformationsOnLocation {
								Position = new Vector3(0f, -0.14f, 0.23f), 		//position
								Rotation = new Vector3(0, 90, 0), 		//rotation
								Scale = new Vector3(0.65f, 0.65f, 0.1f),  		//scale
								AreGlyphsVertical = true,
								RelatedTransformations =
								[
									new RelatedObjectTransformations
									{
										Path = "p/p/c.0",
										DisableMeshRenderer = true,
										MeshData =
										[
											new MeshData
											{
												CutoutBase = GlyphHandler.sSingleton.SpecialShapesStorage["CoatOfArms"],
												IsMeshACutout = true,
												NameOfMaterialToAssign = "DecorsCombined",
												Colors = new SideColors
												{
													Front = ColorsList.Devotee_Orange,
													Back = ColorsList.Devotee_Orange,
													Walls = ColorsList.Devotee_Orange,
												},
												Position = new(-1.1791f, -0.8418f, -0.02f),
												Scale = new(3.6f,3.6f,0.5f)
											},
											new MeshData
											{
												Mesh = BackPlateMeshes.CreateQuadMesh(1,1),
												NameOfMaterialToAssign = "DecorsCombined",
												Position = new(-0.7991f, -0.02f, 0.01f),
												Scale = new(0.3f,0.6f,1f)
											},
										]
									}
								]
							}
						}
					}
				},
				{
					"A_097_Mur_Serrurerie", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"A_097_rune_cle", new GlyphTransformationsOnLocation {
								Position = new Vector3(0f, 0f, -0.47f), 		//position
								Rotation = new Vector3(0, 90, 0), 		//rotation
								Scale = new Vector3(1f, 1f, 1f),  		//scale
							}
						}
					}
				},
				{
					"A_098_Enseigne_Potier", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"A_098_rune_pot", new GlyphTransformationsOnLocation {
								Position = new Vector3(0f, 0f, -0.47f), 		//position
								Rotation = new Vector3(0, 90, 0), 		//rotation
								Scale = new Vector3(1f, 1f, 1f),  		//scale
							}
						}
					}
				},
				{
					"A_110_Enseigne_Potions", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"A_110_runes", new GlyphTransformationsOnLocation {
								Position = new Vector3(-2.8f, -1.3f, -0.2f), 		//position
								Rotation = new Vector3(0, 0, 0), 		//rotation
								Scale = new Vector3(10f, 10f, 3f),  		//scale
							}
						}
					}
				},
			}
		}
	};


}


public struct GlyphTransformationsOnLocation
{
	public Vector3 Position;
	public Vector3 Rotation;
	public Vector3 Scale;
	public RelatedObjectTransformations[] RelatedTransformations;
	public string NameOfMaterialToAssign;
	public SideColors Colors;
	public bool AreGlyphsVertical; // default false
	public MeshData[] BackplateMesh;

}

public struct RelatedObjectTransformations
{
	public string Path; // path to the related object, e.g., "p/p/c.indexOfChild/c.2" - "p" is for parent, "c" is for child, indexOfChild is and int
	public Vector3 Position;
	public Vector3 Rotation;
	public Vector3 Scale;
	public bool DisableMeshRenderer;
	public MeshData[] MeshData;

}

public struct SideColors
{
	public Color Front;
	public Color Back;
	public Color Walls;
	public static SideColors Uniform(Color c) => new() { Front = c, Back = c, Walls = c };
}