using System.Collections.Generic;
using System.IO;
using ReplaceGlyphMod.GlyphSwap;
using UnityEngine;

namespace ReplaceGlyphMod.Glyphs3DSwap;

internal static class Glyphs3DTransformationTable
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
			"Tour", new Dictionary<string, Dictionary<string, GlyphTransformationsOnLocation>>()
			{
				{
					"Piece", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_1", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.0261f, 0f, 0.0284f),
								Rotation = new Vector3(270f, 86.76f, 0f),
								Scale = new Vector3(0.12f, 0.12f, 0.02f),
								GlyphPhraseAngle = 130f,
								TargetLength = 0.5f
							}
						},
						{
							"runes_2", new GlyphTransformationsOnLocation {
								Position = new Vector3(0.0247f, 0f, -0.0299f),
								Rotation = new Vector3(270f, 271.5f, 0f),
								Scale = new Vector3(0.12f, 0.12f, 0.02f),
								GlyphPhraseAngle = 130f,
								TargetLength = 0.5f
							}
						}
					}
				},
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
								Position = new Vector3(-0.2671f, -0.3f, 0.0524f),
								Rotation = new Vector3(0f, 0f, 0f),
								Scale = new Vector3(1f, 1f, 0.01f)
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
								Position = new Vector3(0.1664f, -0.4f, 0.23f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(3.5f, 3.5f, 1.6f)
							}
						},
						{
							"runes_2", new GlyphTransformationsOnLocation {
								Position = new Vector3(-2.2809f, -0.4f, 0.23f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(3.5f, 3.5f, 1.6f)
							}
						}
					}
				},
				{
					"A_I_BasRelief2", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_1", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.7f, -0.51f, 0.07f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(4f, 4f, 1.6f),
								AdditionalOffsetBetweenGlyphs = new Vector3(0.03f,0f,0f)
							}
						},
						{
							"runes_2", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.97f, 1.27f, 0.15f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(7.5f, 7.5f, 3f)
							}
						}
					}
				},
				{
					"A_I_BasRelief3", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_1", new GlyphTransformationsOnLocation {
								Position = new Vector3(1.22f, -0.76f, 0.09f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(3.5f, 3.5f, 1.6f)
							}
						},
						{
							"runes_2", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.68f, -0.76f, 0.09f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(3.5f, 3.5f, 1.6f),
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
								Position = new Vector3(-0.34f, -0.47f, 0.06f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(3.5f, 3.5f, 1.6f)
							}
						},
						{
							"runes_2", new GlyphTransformationsOnLocation {
								Position = new Vector3(-2.12f, 1.75f, -0.01f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(6.6f, 6.6f, 1.6f)
							}
						},
						{
							"runes_3", new GlyphTransformationsOnLocation {
								Position = new Vector3(-1.59f, -0.47f, 0.06f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(3.5f, 3.5f, 1.6f)
							}
						}
					}
				},
				{
					"A_I_BasRelief5", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes", new GlyphTransformationsOnLocation{
								Position = new Vector3(-0.909f, -0.516f, 0.045f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(4f, 4f, 1.6f),
								AdditionalOffsetBetweenGlyphs = new Vector3(0.02f,0f,0f)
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
								Position = new Vector3(-0.025f, 0.0032f, 0.09323f),
								Rotation = new Vector3(270f, 0, 0),
								Scale = new Vector3(0.2f, 0.2f, 0.05f),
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
								Position = new Vector3(-0.025f, 0.0032f, 0.09323f),
								Rotation = new Vector3(270f, 0, 0),
								Scale = new Vector3(0.2f, 0.2f, 0.05f),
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
								Position = new Vector3(-0.025f, 0.0032f, 0.09323f),
								Rotation = new Vector3(270f, 0, 0),
								Scale = new Vector3(0.2f, 0.2f, 0.05f),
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
								Position = new Vector3(-0.025f, 0.0032f, 0.09323f),
								Rotation = new Vector3(270f, 0, 0),
								Scale = new Vector3(0.2f, 0.2f, 0.05f),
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
								Position = new Vector3(-3.5564f, 5.2318f, -0.4018f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(12f, 12f, 2f),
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
								Position = new Vector3(0.0042f, -0.0913f, 0.23f),
								Rotation = new Vector3(0, 90, 0),
								Scale = new Vector3(0.65f, 0.65f, 0.01f),
								AreGlyphsVertical = true,
								DisableMeshRenderer = true,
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
								Position = new Vector3(-3.4113f, -0.8182f, -0.0936f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(13f, 13f, 1f),
								NameOfMaterialToAssign = "DecorsCombined",
								Colors = SideColors.Uniform(ColorsList.Devotee_Bordo),
								BackplateMesh =
								[
									new MeshData
									{
										Mesh = BackPlateMeshes.CreateQuadMesh(1,1),
										NameOfMaterialToAssign = "DecorsCombined",
										Colors = SideColors.Uniform(ColorsList.Devotee_BrightYellow),
										Position = new(0.0964f, 0.13f, 0.09f),
										Scale = new(0.18f,0.08f,0.5f)
									},
								]
							}
						}
					}
				},
				{
					"A_098_Enseigne_Potier", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"A_098_rune_pot", new GlyphTransformationsOnLocation {
								Position = new Vector3(-1.021f, -1.11f, 0.098f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(9f, 9f, 1f),
								NameOfMaterialToAssign = "DecorsCombined",
								Colors = SideColors.Uniform(ColorsList.Devotee_BrightYellow),
								UseVisibleMeshRendererSettings = true,
								BackplateMesh =
								[
									new MeshData
									{
										Mesh = GlyphHandler.sSingleton.SpecialShapesStorage["Plaque"].Mesh,
										NameOfMaterialToAssign = "DecorsCombined",
										Colors = SideColors.Uniform(ColorsList.Devotee_Orange),
										Position = new(-0.0354f, 0.064f, -0.0255f),
										Scale = new(0.19f,0.33f,0.7f),
										UseVisibleMeshRendererSettings = true
									},
									new MeshData
									{
										Mesh = GlyphHandler.sSingleton.SpecialShapesStorage["Plaque"].Mesh,
										NameOfMaterialToAssign = "DecorsCombined",
										Colors = SideColors.Uniform(ColorsList.Devotee_BrightYellow),
										Position = new(-0.0469f, 0.0501f, -0.1025f),
										Scale = new(0.205f,0.39f,0.7f),
										UseVisibleMeshRendererSettings = true
									}
								],
								RelatedTransformations = new RelatedObjectTransformations[] {
									new RelatedObjectTransformations() {
										Path = "p/p/c.0",
										DisableMeshRenderer = true

									}
								}
							}
						}
					}
				},
				{
					"A_110_Enseigne_Potions", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"A_110_runes", new GlyphTransformationsOnLocation {
								Position = new Vector3(-1.9513f, -1.3f, -0.2f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(10f, 10f, 3f),
							}
						}
					}
				},
			}
		},
		{
			"A20_Carrefour", new Dictionary<string, Dictionary<string, GlyphTransformationsOnLocation>>()
			{
				{
					"A_088_Panneau_Directions", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"A_088_rune_eglise", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.0439f, 0.155f, 0.2955f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(0.25f, 0.25f, 0.25f),
								NameOfMaterialToAssign = "DecorsCombined",
								Colors = SideColors.Uniform(ColorsList.Devotee_Orange),
								UseVisibleMeshRendererSettings = true,
								BackplateMesh = new MeshData[] {BackPlateMeshes.CarrefourBackplateMesh}
							}
						},
						{
							"A_088_rune_jardin", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.0218f, 0.1542f, 0.2955f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(0.25f, 0.25f, 0.25f),
								NameOfMaterialToAssign = "DecorsCombined",
								Colors = SideColors.Uniform(ColorsList.Devotee_Orange),
								UseVisibleMeshRendererSettings = true,
								BackplateMesh = new MeshData[] {BackPlateMeshes.CarrefourBackplateMesh}
							}
						},
						{
							"A_088_rune_cimetiere", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.0409f, 0.1088f, 0.2955f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(0.25f, 0.25f, 0.25f),
								NameOfMaterialToAssign = "DecorsCombined",
								Colors = SideColors.Uniform(ColorsList.Devotee_Orange),
								UseVisibleMeshRendererSettings = true,
								BackplateMesh = new MeshData[] {BackPlateMeshes.CarrefourBackplateMesh}
							}
						}
					}
				}
			}
		},
		{
			"A15_Abbaye_Est", new Dictionary<string, Dictionary<string, GlyphTransformationsOnLocation>>()
			{
				{
					"A_087_Statue_Bouche", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"A_087_runes", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.0425f, 0.0383f, 0.0931f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(0.21f, 0.21f, 0.01f),
								DisableMeshRenderer = true,
								BackplateMesh = new MeshData[] {
									new MeshData() {
										IsMeshACutout = true,
										CutoutBase = GlyphHandler.sSingleton.SpecialShapesStorage["Plaque4Glyphs"],
										NameOfMaterialToAssign = "DecorsCombined",
										Colors = SideColors.Uniform(ColorsList.Devotee_BrightYellow),
										UseVisibleMeshRendererSettings = true,
										Scale = new(1f, 1f, 3f),
										Position = new(-0.12f, 0.043f, -0.2533f)
									}
								},
								RelatedTransformations = new RelatedObjectTransformations[] {
									new RelatedObjectTransformations() {
										Path = "p/p/c.0",
										DisableMeshRenderer = true

									}
								}
							}
						}
					}
				}
			}
		},
		{
			"A13_Parvis", new Dictionary<string, Dictionary<string, GlyphTransformationsOnLocation>>()
			{
				{
					"Portail_Eglise_Runes", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"portail_eglise_runes_1", new GlyphTransformationsOnLocation {
								Position = new Vector3(-2.7649f, -0.6905f, -0.02f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(5.5f, 5.5f, 1f),
							}

						},
						{
							"portail_eglise_runes_2", new GlyphTransformationsOnLocation {
								Position = new Vector3(0.253f, -0.4353f, -0.0896f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(3.5f, 3.5f, 1f),
							}
						}
					}
				}
			}
		},
		{
			"A14_ZoomParvis", new Dictionary<string, Dictionary<string, GlyphTransformationsOnLocation>>()
			{
				{
					"puzzle_parvis_bouton_1", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"bouton_1", new GlyphTransformationsOnLocation {
								DisableMeshRenderer = true,
								RelatedTransformations = new RelatedObjectTransformations[] {
									new RelatedObjectTransformations() {
										Path = "p/c.1",
										Scale = new(1f, 1f, 1f),
										MeshData = new MeshData[] {
											BackPlateMeshes.ChurchPuzzleBackplateMesh, 
											new MeshData() {
												UseGlyphMesh = true,
												NameOfMaterialToAssign = "DecorsCombined",
												Colors = SideColors.Uniform(ColorsList.Devotee_Bordo),
								
												Scale = new(0.45f,0.45f,0.1f),
												Rotation = new(90,0,0)
										}}
									}
								}

							}

						}
					}
				},
				{
					"puzzle_parvis_bouton_2", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"bouton_2", new GlyphTransformationsOnLocation {
								DisableMeshRenderer = true,
								RelatedTransformations = new RelatedObjectTransformations[] {
									new RelatedObjectTransformations() {
										Path = "p/c.1",
										Scale = new(1f, 1f, 1f),
										MeshData = new MeshData[] {
											BackPlateMeshes.ChurchPuzzleBackplateMesh, 
											new MeshData() {
												UseGlyphMesh = true,
												NameOfMaterialToAssign = "DecorsCombined",
												Colors = SideColors.Uniform(ColorsList.Devotee_Bordo),
								
												Scale = new(0.45f,0.45f,0.1f),
												Rotation = new(90,0,0)
										}}
									}
								}

							}

						}
					}
				},
				{
					"puzzle_parvis_bouton_3", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"bouton_3", new GlyphTransformationsOnLocation {
								DisableMeshRenderer = true,
								RelatedTransformations = new RelatedObjectTransformations[] {
									new RelatedObjectTransformations() {
										Path = "p/c.1",
										Scale = new(1f, 1f, 1f),
										MeshData = new MeshData[] {
											BackPlateMeshes.ChurchPuzzleBackplateMesh, 
											new MeshData() {
												UseGlyphMesh = true,
												NameOfMaterialToAssign = "DecorsCombined",
												Colors = SideColors.Uniform(ColorsList.Devotee_Bordo),
								
												Scale = new(0.45f,0.45f,0.1f),
												Rotation = new(90,0,0)
										}}
									}
								}

							}

						}
					}
				},
				{
					"puzzle_parvis_bouton_4", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"bouton_4", new GlyphTransformationsOnLocation {
								DisableMeshRenderer = true,
								RelatedTransformations = new RelatedObjectTransformations[] {
									new RelatedObjectTransformations() {
										Path = "p/c.1",
										Scale = new(1f, 1f, 1f),
										MeshData = new MeshData[] {
											BackPlateMeshes.ChurchPuzzleBackplateMesh, 
											new MeshData() {
												UseGlyphMesh = true,
												NameOfMaterialToAssign = "DecorsCombined",
												Colors = SideColors.Uniform(ColorsList.Devotee_Bordo),
								
												Scale = new(0.45f,0.45f,0.1f),
												Rotation = new(90,0,0)
										}}
									}
								}

							}

						}
					}
				}
			}
		},
		{
			"A27_Cimetiere", new Dictionary<string, Dictionary<string, GlyphTransformationsOnLocation>>()
			{
				{
					"Cimetiere_Statue", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"A_086_runes", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.0425f, 0.0383f, 0.0931f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(0.21f, 0.21f, 0.01f),
								DisableMeshRenderer = true,
								BackplateMesh = new MeshData[] {
									new MeshData()
	{
		IsMeshACutout = true,
										CutoutBase = GlyphHandler.sSingleton.SpecialShapesStorage["Plaque4Glyphs"],
										NameOfMaterialToAssign = "DecorsCombined",
										Colors = SideColors.Uniform(ColorsList.Devotee_BrightYellow),
										UseVisibleMeshRendererSettings = true,
										Scale = new(1f, 1f, 3f),
										Position = new(-0.12f, 0.043f, -0.2533f)
									}
},
								RelatedTransformations = new RelatedObjectTransformations[] {
									new RelatedObjectTransformations()
{
	Path = "p/p/c.0",
										DisableMeshRenderer = true

									}
								}
							}
						}
					}
				},
				{
	"A_Cimetiere_Portique", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"A_Cimetiere_portique_rune", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.5025f, 2.8338f, 0.0457f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(4f, 4f, 0.5f),
								NameOfMaterialToAssign = "DecorsCombined",
								Colors = SideColors.Uniform(ColorsList.Devotee_Yellow1),
								BackplateMesh = new MeshData[] {
									new MeshData() {
										Mesh = GlyphHandler.sSingleton.SpecialShapesStorage["Circle"].Mesh,
										NameOfMaterialToAssign = "DecorsCombined",
										Colors = SideColors.Uniform(ColorsList.Devotee_Orange),
										UseVisibleMeshRendererSettings = true,
										Scale = new(1.9f, 1.9f, 1f),
										Position = new(0.032f, 0.041f, -0.0986f)
									}
								},
							}
						}
					}
				},
				{
	"A_Cimetiere_Stele_Indice", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"A_Cimetiere_Stele_Indice_runes_1", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.337f, 0.6601f, 0.2037f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(2f, 2f, 0.01f),
								NameOfMaterialToAssign = "DecorsCombined",
								Colors = SideColors.Uniform(ColorsList.Devotee_Bordo),
								BackplateMesh = new MeshData[] {
									new MeshData() {
										Mesh = BackPlateMeshes.CreateQuadMesh(1f,1f),
										NameOfMaterialToAssign = "DecorsCombined",
										Colors = SideColors.Uniform(ColorsList.Devotee_BrightYellow),
										UseVisibleMeshRendererSettings = true,
										Scale = new(0.225f, 0.335f, 0.1f),
										Position = new(0.1691f, 0.0f, -0.0f)
									}
								},
							}
						},
						{
							"A_Cimetiere_Stele_Indice_runes_2", new GlyphTransformationsOnLocation {
								Position = new Vector3(-0.337f, 0.3501f, 0.2037f),
								Rotation = new Vector3(0, 0, 0),
								Scale = new Vector3(2f, 2f, 0.01f),
								NameOfMaterialToAssign = "DecorsCombined",
								Colors = SideColors.Uniform(ColorsList.Devotee_Bordo),

							}
						},
					}
				},
			}
		},
	};


}


public struct GlyphTransformationsOnLocation
{
	public Vector3 Position;
	public Vector3 Rotation;
	public Vector3 Scale;
	public Vector3 AdditionalOffsetBetweenGlyphs;
	public RelatedObjectTransformations[] RelatedTransformations;
	public string NameOfMaterialToAssign;
	public SideColors Colors;
	public bool AreGlyphsVertical; // default false
	internal MeshData[] BackplateMesh;
	public bool DisableMeshRenderer;
	public bool UseVisibleMeshRendererSettings;
	public float GlyphPhraseAngle;
	public float TargetLength;

}

public struct RelatedObjectTransformations
{
	public string Path; // path to the related object, e.g., "p/p/c.indexOfChild/c.2" - "p" is for parent, "c" is for child, indexOfChild is and int
	public Vector3 Position;
	public Vector3 Rotation;
	public Vector3 Scale;
	public bool DisableMeshRenderer;
	public bool UseVisibleMeshRendererSettings;
	internal MeshData[] MeshData;

}

public struct SideColors
{
	public Color Front;
	public Color Back;
	public Color Walls;
	public static SideColors Uniform(Color c) => new() { Front = c, Back = c, Walls = c };
}