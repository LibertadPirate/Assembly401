using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C43 RID: 3139
	[Serializable]
	public class GPUInstancerBillboard
	{
		// Token: 0x04005608 RID: 22024
		public BillboardQuality billboardQuality = BillboardQuality.Mid;

		// Token: 0x04005609 RID: 22025
		public int atlasResolution = 2048;

		// Token: 0x0400560A RID: 22026
		public int frameCount = 8;

		// Token: 0x0400560B RID: 22027
		public bool replaceLODCullWithBillboard;

		// Token: 0x0400560C RID: 22028
		public bool isOverridingOriginalCutoff;

		// Token: 0x0400560D RID: 22029
		public float cutoffOverride = -1f;

		// Token: 0x0400560E RID: 22030
		[Range(0f, 1f)]
		public float billboardBrightness = 0.5f;

		// Token: 0x0400560F RID: 22031
		[Range(0.01f, 1f)]
		public float billboardDistance = 0.8f;

		// Token: 0x04005610 RID: 22032
		public float quadSize;

		// Token: 0x04005611 RID: 22033
		public float yPivotOffset;

		// Token: 0x04005612 RID: 22034
		public Texture2D albedoAtlasTexture;

		// Token: 0x04005613 RID: 22035
		public Texture2D normalAtlasTexture;

		// Token: 0x04005614 RID: 22036
		public bool customBillboardInLODGroup;

		// Token: 0x04005615 RID: 22037
		public bool useCustomBillboard;

		// Token: 0x04005616 RID: 22038
		public Mesh customBillboardMesh;

		// Token: 0x04005617 RID: 22039
		public Material customBillboardMaterial;

		// Token: 0x04005618 RID: 22040
		public bool isBillboardShadowCasting;

		// Token: 0x04005619 RID: 22041
		public bool billboardFaceCamPos;
	}
}
