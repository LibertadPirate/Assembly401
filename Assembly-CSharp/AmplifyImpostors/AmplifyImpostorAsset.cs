using System;
using System.Collections.Generic;
using UnityEngine;

namespace AmplifyImpostors
{
	// Token: 0x020021D0 RID: 8656
	[CreateAssetMenu(fileName = "New Impostor", order = 85)]
	public class AmplifyImpostorAsset : ScriptableObject
	{
		// Token: 0x0400CE46 RID: 52806
		[SerializeField]
		public Material Material;

		// Token: 0x0400CE47 RID: 52807
		[SerializeField]
		public Mesh Mesh;

		// Token: 0x0400CE48 RID: 52808
		[HideInInspector]
		[SerializeField]
		public int Version;

		// Token: 0x0400CE49 RID: 52809
		[SerializeField]
		public ImpostorType ImpostorType = ImpostorType.Octahedron;

		// Token: 0x0400CE4A RID: 52810
		[HideInInspector]
		[SerializeField]
		public bool LockedSizes = true;

		// Token: 0x0400CE4B RID: 52811
		[HideInInspector]
		[SerializeField]
		public int SelectedSize = 2048;

		// Token: 0x0400CE4C RID: 52812
		[SerializeField]
		public Vector2 TexSize = new Vector2(2048f, 2048f);

		// Token: 0x0400CE4D RID: 52813
		[HideInInspector]
		[SerializeField]
		public bool DecoupleAxisFrames;

		// Token: 0x0400CE4E RID: 52814
		[SerializeField]
		[Range(1f, 32f)]
		public int HorizontalFrames = 16;

		// Token: 0x0400CE4F RID: 52815
		[SerializeField]
		[Range(1f, 33f)]
		public int VerticalFrames = 16;

		// Token: 0x0400CE50 RID: 52816
		[SerializeField]
		[Range(0f, 64f)]
		public int PixelPadding = 32;

		// Token: 0x0400CE51 RID: 52817
		[SerializeField]
		[Range(4f, 16f)]
		public int MaxVertices = 8;

		// Token: 0x0400CE52 RID: 52818
		[SerializeField]
		[Range(0f, 0.2f)]
		public float Tolerance = 0.15f;

		// Token: 0x0400CE53 RID: 52819
		[SerializeField]
		[Range(0f, 1f)]
		public float NormalScale = 0.01f;

		// Token: 0x0400CE54 RID: 52820
		[SerializeField]
		public Vector2[] ShapePoints = new Vector2[]
		{
			new Vector2(0.15f, 0f),
			new Vector2(0.85f, 0f),
			new Vector2(1f, 0.15f),
			new Vector2(1f, 0.85f),
			new Vector2(0.85f, 1f),
			new Vector2(0.15f, 1f),
			new Vector2(0f, 0.85f),
			new Vector2(0f, 0.15f)
		};

		// Token: 0x0400CE55 RID: 52821
		[SerializeField]
		public AmplifyImpostorBakePreset Preset;

		// Token: 0x0400CE56 RID: 52822
		[SerializeField]
		public List<TextureOutput> OverrideOutput = new List<TextureOutput>();
	}
}
