using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C4B RID: 3147
	[Serializable]
	public class GPUInstancerDetailPrototype : GPUInstancerPrototype
	{
		// Token: 0x06006184 RID: 24964 RVA: 0x001B921E File Offset: 0x001B741E
		public override string ToString()
		{
			if (this.prototypeTexture != null)
			{
				return this.prototypeTexture.name;
			}
			return base.ToString();
		}

		// Token: 0x06006185 RID: 24965 RVA: 0x00407054 File Offset: 0x00405254
		public Texture2DArray CreateTextureArray(Texture2D[] textureList)
		{
			Texture2D texture2D = textureList[0];
			Texture2DArray texture2DArray = new Texture2DArray(texture2D.width, texture2D.height, textureList.Length, TextureFormat.RGBA32, true, false)
			{
				filterMode = FilterMode.Bilinear,
				wrapMode = TextureWrapMode.Repeat
			};
			for (int i = 0; i < textureList.Length; i++)
			{
				Graphics.CopyTexture(textureList[i], 0, 0, texture2DArray, i, 0);
			}
			return texture2DArray;
		}

		// Token: 0x06006186 RID: 24966 RVA: 0x004070A8 File Offset: 0x004052A8
		public float[] CreateAlphaMaskArray()
		{
			if (!this.alphaChannelMask.Any<Vector4>())
			{
				this.alphaChannelMask = new List<Vector4>
				{
					Vector4.zero,
					Vector4.zero,
					Vector4.zero,
					Vector4.zero
				};
			}
			List<float> list = new List<float>();
			foreach (Vector4 vector in this.alphaChannelMask)
			{
				list.Add(vector.x);
				list.Add(vector.y);
				list.Add(vector.z);
				list.Add(vector.w);
			}
			return list.ToArray();
		}

		// Token: 0x040056AE RID: 22190
		public int prototypeIndex;

		// Token: 0x040056AF RID: 22191
		public DetailRenderMode detailRenderMode;

		// Token: 0x040056B0 RID: 22192
		public bool usePrototypeMesh;

		// Token: 0x040056B1 RID: 22193
		public Texture2D prototypeTexture;

		// Token: 0x040056B2 RID: 22194
		public Texture2D bumpMap;

		// Token: 0x040056B3 RID: 22195
		public bool useCustomMaterialForTextureDetail;

		// Token: 0x040056B4 RID: 22196
		public Material textureDetailCustomMaterial;

		// Token: 0x040056B5 RID: 22197
		public int detailResolution;

		// Token: 0x040056B6 RID: 22198
		[Range(0f, 1f)]
		public float detailDensity = 1f;

		// Token: 0x040056B7 RID: 22199
		[Range(0f, 1f)]
		public float detailGrowDirection;

		// Token: 0x040056B8 RID: 22200
		public bool useCrossQuads = true;

		// Token: 0x040056B9 RID: 22201
		[Range(1f, 4f)]
		public int quadCount = 2;

		// Token: 0x040056BA RID: 22202
		public bool isBillboard;

		// Token: 0x040056BB RID: 22203
		[Range(0.5f, 1f)]
		public float billboardDistance = 0.985f;

		// Token: 0x040056BC RID: 22204
		public bool billboardDistanceDebug;

		// Token: 0x040056BD RID: 22205
		public Color billboardDistanceDebugColor = Color.red;

		// Token: 0x040056BE RID: 22206
		public bool billboardFaceCamPos;

		// Token: 0x040056BF RID: 22207
		public Color detailHealthyColor;

		// Token: 0x040056C0 RID: 22208
		public Color detailDryColor;

		// Token: 0x040056C1 RID: 22209
		public float noiseSpread = 0.2f;

		// Token: 0x040056C2 RID: 22210
		[Range(0f, 1f)]
		public float ambientOcclusion = 0.3f;

		// Token: 0x040056C3 RID: 22211
		[Range(0f, 1f)]
		public float gradientPower = 0.3f;

		// Token: 0x040056C4 RID: 22212
		public Color windWaveTintColor;

		// Token: 0x040056C5 RID: 22213
		[Range(0f, 1f)]
		public float windIdleSway = 0.3f;

		// Token: 0x040056C6 RID: 22214
		public bool windWavesOn = true;

		// Token: 0x040056C7 RID: 22215
		[Range(0f, 1f)]
		public float windWaveTint = 0.5f;

		// Token: 0x040056C8 RID: 22216
		[Range(0f, 1f)]
		public float windWaveSway = 0.15f;

		// Token: 0x040056C9 RID: 22217
		public Vector4 detailScale;

		// Token: 0x040056CA RID: 22218
		public int[] cachedDensityMapForInstance;

		// Token: 0x040056CB RID: 22219
		public float densityFadeFactor = 10f;

		// Token: 0x040056CC RID: 22220
		public int densityMapIndex;

		// Token: 0x040056CD RID: 22221
		public Vector4 densityChanelMask;

		// Token: 0x040056CE RID: 22222
		public Vector2 densityMinMax;

		// Token: 0x040056CF RID: 22223
		public bool useDensityMask;

		// Token: 0x040056D0 RID: 22224
		public bool useCustomHealthyDryNoiseTexture;

		// Token: 0x040056D1 RID: 22225
		public Texture2D healthyDryNoiseTexture;

		// Token: 0x040056D2 RID: 22226
		public List<Vector4> alphaChannelMask = new List<Vector4>
		{
			Vector4.zero,
			Vector4.zero,
			Vector4.zero,
			Vector4.zero
		};

		// Token: 0x040056D3 RID: 22227
		public bool useAlphaMask;

		// Token: 0x040056D4 RID: 22228
		public bool useVertexFit;

		// Token: 0x040056D5 RID: 22229
		public bool useTerrainNormal = true;

		// Token: 0x040056D6 RID: 22230
		[Range(0f, 5f)]
		public float gradientNormalHeight = 1f;
	}
}
