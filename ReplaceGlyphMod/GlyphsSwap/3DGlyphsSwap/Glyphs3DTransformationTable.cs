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
								new Vector3(-0.2871f, 0.06f, 0.0564f), 		//position
								new Vector3(0f, 0f, 0f), 		//rotation
								new Vector3(1f, 1f, 0.01f)  		//scale
								)
						},
						{
							"runes_2", new GlyphTransformationsOnLocation(
								new Vector3(-0.2671f, -0.3f, 0.0564f), 	//position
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
								new Vector3(-0.2446f, 1.4627f, 0.0264f), 		//position
								new Vector3(0, 0, 355f), 		//rotation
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