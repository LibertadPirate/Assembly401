using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C5C RID: 3164
	public class GPUInstancerTerrainSettings : ScriptableObject
	{
		// Token: 0x060061C6 RID: 25030 RVA: 0x001B9519 File Offset: 0x001B7719
		public Texture2D GetHealthyDryNoiseTexture(GPUInstancerDetailPrototype detailPrototype)
		{
			if (detailPrototype.useCustomHealthyDryNoiseTexture && detailPrototype.healthyDryNoiseTexture != null)
			{
				return detailPrototype.healthyDryNoiseTexture;
			}
			return this.healthyDryNoiseTexture;
		}

		// Token: 0x0400574B RID: 22347
		public bool isOptic;

		// Token: 0x0400574C RID: 22348
		public string terrainDataGUID;

		// Token: 0x0400574D RID: 22349
		public float maxDetailDistance = 350f;

		// Token: 0x0400574E RID: 22350
		public float maxDetailDistanceLegacy = 50f;

		// Token: 0x0400574F RID: 22351
		[Range(0f, 2500f)]
		public float maxTreeDistance = 500f;

		// Token: 0x04005750 RID: 22352
		public Texture2D healthyDryNoiseTexture;

		// Token: 0x04005751 RID: 22353
		public Texture2D windWaveNormalTexture;

		// Token: 0x04005752 RID: 22354
		public bool autoSPCellSize;

		// Token: 0x04005753 RID: 22355
		[Range(25f, 500f)]
		public int preferedSPCellSize = 50;

		// Token: 0x04005754 RID: 22356
		[Range(0f, 1f)]
		public float detailDensity = 1f;

		// Token: 0x04005755 RID: 22357
		[Range(1f, 10f)]
		public int resizeDensityCount = 1;

		// Token: 0x04005756 RID: 22358
		public string warningText;

		// Token: 0x04005757 RID: 22359
		public Color wavingGrassTint;

		// Token: 0x04005758 RID: 22360
		public float frustumOffset = 0.6f;

		// Token: 0x04005759 RID: 22361
		public Texture2DArray densityMapArray;
	}
}
