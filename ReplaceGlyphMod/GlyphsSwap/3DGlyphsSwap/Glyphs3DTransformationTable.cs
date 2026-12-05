using System.Collections.Generic;
using UnityEngine;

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
							"objectName1", new GlyphTransformationsOnLocation(
								new Vector3(0f, 0f, 0f), 		//position
								new Vector3(0f, 0f, 0f), 		//rotation
								new Vector3(1f, 1f, 1f)  		//scale
								)
						},
						{
							"objectName2", new GlyphTransformationsOnLocation(
								new Vector3(0.1f, 0.2f, 0f), 	//position
								new Vector3(10f, 20f, 30f), 	//rotation
								new Vector3(1.5f, 1.5f, 1.5f), 	//scale
								new ParentObjectTransformations(
									new Vector3(0f, 0f, 0f), 	//parent position
									new Vector3(0f, 0f, 0f), 	//parent rotation
									new Vector3(1f, 1f, 1f)  	//parent scale
									)
							)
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
							"runes_1", new GlyphTransformationsOnLocation(
								new Vector3(-0.2871f, 0.06f, 0.0524f), 		//position
								new Vector3(0f, 0f, 0f), 		//rotation
								new Vector3(1f, 1f, 0.01f)  		//scale
								)
						},
						{
							"runes_2", new GlyphTransformationsOnLocation(
								new Vector3(-0.2671f, -0.3f, 0.0524f), 	//position
								new Vector3(0f, 0f, 0f), 	//rotation
								new Vector3(1f, 1f, 0.01f)	//scale
							)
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
							"runes", new GlyphTransformationsOnLocation(
								new Vector3(-0.2446f, 1.4627f, 0.0254f), 		//position
								new Vector3(356.3998f, 0.6f, 355.0f), 		//rotation
								new Vector3(0.48f, 0.48f, 0.01f)  		//scale
								)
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
							"runes_1", new GlyphTransformationsOnLocation(
								new Vector3(-0.21f, -0.33f, 0.23f), 		//position
								new Vector3(0, 0, 0), 		//rotation
								new Vector3(2.5f, 3f, 1.6f)  		//scale
								)
						},
						{
							"runes_2", new GlyphTransformationsOnLocation(
								new Vector3(-2.71f, -0.33f, 0.23f), 		//position
								new Vector3(0, 0, 0), 		//rotation
								new Vector3(3f, 3f, 1.6f)  		//scale
								)
						}
					}
				},
				{
					"A_I_BasRelief2", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_1", new GlyphTransformationsOnLocation(
								new Vector3(-1.22f, -0.45f, 0.07f), 		//position
								new Vector3(0, 0, 0), 		//rotation
								new Vector3(3.5f, 3.5f, 1.6f)  		//scale
								)
						},
						{
							"runes_2", new GlyphTransformationsOnLocation(
								new Vector3(-0.97f, 1.27f, 0.15f), 		//position
								new Vector3(0, 0, 0), 		//rotation
								new Vector3(7.5f, 7.5f, 3f)  		//scale
								)
						}
					}
				},
				{
					"A_I_BasRelief3", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_1", new GlyphTransformationsOnLocation(
								new Vector3(0.62f, -0.76f, 0.09f), 		//position
								new Vector3(0, 0, 0), 		//rotation
								new Vector3(3.5f, 3.5f, 1.6f)  		//scale
								)
						},
						{
							"runes_2", new GlyphTransformationsOnLocation(
								new Vector3(-0.78f, -0.76f, 0.09f), 		//position
								new Vector3(0, 0, 0), 		//rotation
								new Vector3(3.5f, 3.5f, 1.6f),  		//scale
								"runes_1" // assign material from runes_1
								)
						}
					}
				},
				{
					"A_I_BasRelief4", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_1", new GlyphTransformationsOnLocation(
								new Vector3(-0.64f, -0.47f, 0.06f), 		//position
								new Vector3(0, 0, 0), 		//rotation
								new Vector3(3.5f, 3.5f, 1.6f)  		//scale
								)
						},
						{
							"runes_2", new GlyphTransformationsOnLocation(
								new Vector3(-2.12f, 1.75f, -0.01f), 		//position
								new Vector3(0, 0, 0), 		//rotation
								new Vector3(6.6f, 6.6f, 1.6f)  		//scale
								)
						},
						{
							"runes_3", new GlyphTransformationsOnLocation(
								new Vector3(-1.59f, -0.47f, 0.06f), 		//position
								new Vector3(0, 0, 0), 		//rotation
								new Vector3(3.5f, 3.5f, 1.6f)  		//scale
								)
						}
					}
				},
				{
					"A_I_BasRelief5", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes", new GlyphTransformationsOnLocation(
								new Vector3(-1.189f, -0.456f, 0.045f), 		//position
								new Vector3(0, 0, 0), 		//rotation
								new Vector3(3.5f, 3.5f, 1.6f)  		//scale
								)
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
							"runes_devot", new GlyphTransformationsOnLocation(
								new Vector3(-0.025f, 0.0032f, 0.09323f), 		//position
								new Vector3(270f, 0, 0), 		//rotation
								new Vector3(0.2f, 0.2f, 0.05f),  		//scale
								new Vector3(4f, 1f, 0.01f) // backplate rect multiplier //TODO: make this screen based not glyph based
								)
						}
					}
				},
				{
					"Carte_Face_Dieu", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_dieu", new GlyphTransformationsOnLocation(
								new Vector3(-0.025f, 0.0032f, 0.09323f), 		//position
								new Vector3(270f, 0, 0), 		//rotation
								new Vector3(0.2f, 0.2f, 0.05f),  		//scale
								new Vector3(4f, 1f, 0.01f) // backplate rect multiplier //TODO: make this screen based not glyph based
								)
						}
					}
				},
				{
					"Carte_Face_Guerrier", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_guerrier", new GlyphTransformationsOnLocation(
								new Vector3(-0.025f, 0.0032f, 0.09323f), 		//position
								new Vector3(270f, 0, 0), 		//rotation
								new Vector3(0.2f, 0.2f, 0.05f),  		//scale
								new Vector3(4f, 1f, 0.01f) // backplate rect multiplier //TODO: make this screen based not glyph based
								)
						}
					}
				},
				{
					"Carte_Face_Homme", new Dictionary<string, GlyphTransformationsOnLocation>()
					{
						{
							"runes_homme", new GlyphTransformationsOnLocation(
								new Vector3(-0.025f, 0.0032f, 0.09323f), 		//position
								new Vector3(270f, 0, 0), 		//rotation
								new Vector3(0.2f, 0.2f, 0.05f),  		//scale
								new Vector3(4f, 1f, 0.01f) // backplate rect multiplier //TODO: make this screen based not glyph based
								)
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
							"runes", new GlyphTransformationsOnLocation(
								new Vector3(-3.5564f, 5.2318f, -0.4018f), 		//position
								new Vector3(0, 0, 0), 		//rotation
								new Vector3(12f, 12f, 2f)  		//scale
								)
						}
					}
				}
			}
		}
	};


}


public struct GlyphTransformationsOnLocation
{
	public Vector3 Position;
	public Vector3 Rotation;
	public Vector3 Scale;
	public ParentObjectTransformations ParentTransformations;
	public string AssignMaterialFromParentsChildObjectName;
	public Vector3 BackplateRectMultiplayer;

	public GlyphTransformationsOnLocation(Vector3 position, Vector3 rotation, Vector3 scale)
	{
		Position = position;
		Rotation = rotation;
		Scale = scale;
	}

	public GlyphTransformationsOnLocation(Vector3 position, Vector3 rotation, Vector3 scale, ParentObjectTransformations parentTransformations)
	{
		Position = position;
		Rotation = rotation;
		Scale = scale;
		ParentTransformations = parentTransformations;
	}
	public GlyphTransformationsOnLocation(Vector3 position, Vector3 rotation, Vector3 scale, string assignMaterialFromParentsChildObjectName)
	{
		Position = position;
		Rotation = rotation;
		Scale = scale;
		AssignMaterialFromParentsChildObjectName = assignMaterialFromParentsChildObjectName;
	}

	public GlyphTransformationsOnLocation(Vector3 position, Vector3 rotation, Vector3 scale, ParentObjectTransformations parentTransformations, string assignMaterialFromParentsChildObjectName)
	{
		Position = position;
		Rotation = rotation;
		Scale = scale;
		ParentTransformations = parentTransformations;
		AssignMaterialFromParentsChildObjectName = assignMaterialFromParentsChildObjectName;
	}

	public GlyphTransformationsOnLocation(Vector3 position, Vector3 rotation, Vector3 scale, ParentObjectTransformations parentTransformations, string assignMaterialFromParentsChildObjectName, Vector4 backplateRect)
	{
		Position = position;
		Rotation = rotation;
		Scale = scale;
		ParentTransformations = parentTransformations;
		AssignMaterialFromParentsChildObjectName = assignMaterialFromParentsChildObjectName;
		BackplateRectMultiplayer = backplateRect;
	}

	public GlyphTransformationsOnLocation(Vector3 position, Vector3 rotation, Vector3 scale, Vector4 backplateRect)
	{
		Position = position;
		Rotation = rotation;
		Scale = scale;
		ParentTransformations = new ParentObjectTransformations(Vector3.zero, Vector3.zero, Vector3.zero);
		AssignMaterialFromParentsChildObjectName = null;
		BackplateRectMultiplayer = backplateRect;
	}
}

public struct ParentObjectTransformations
{
	public Vector3 Position;
	public Vector3 Rotation;
	public Vector3 Scale;

	public ParentObjectTransformations(Vector3 position, Vector3 rotation, Vector3 scale)
	{
		Position = position;
		Rotation = rotation;
		Scale = scale;
	}
}