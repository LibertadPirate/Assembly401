using System;
using System.Globalization;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C47 RID: 3143
	[Serializable]
	public class BillboardAtlasBinding
	{
		// Token: 0x06006175 RID: 24949 RVA: 0x004068C0 File Offset: 0x00404AC0
		public BillboardAtlasBinding(GameObject prefab, int atlasResolution, int frameCount, Texture2D albedoAtlasTexture, Texture2D normalAtlasTexture, float quadSize, float yPivotOffset)
		{
			this.prefab = prefab;
			this.atlasResolution = atlasResolution;
			this.frameCount = frameCount;
			this.albedoAtlasTexture = albedoAtlasTexture;
			this.normalAtlasTexture = normalAtlasTexture;
			this.quadSize = quadSize;
			this.yPivotOffset = yPivotOffset;
			this.modifiedDate = EFTDateTimeClass.Now.ToString("MM/dd/yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture);
		}

		// Token: 0x04005623 RID: 22051
		public GameObject prefab;

		// Token: 0x04005624 RID: 22052
		public int atlasResolution;

		// Token: 0x04005625 RID: 22053
		public int frameCount;

		// Token: 0x04005626 RID: 22054
		public Texture2D albedoAtlasTexture;

		// Token: 0x04005627 RID: 22055
		public Texture2D normalAtlasTexture;

		// Token: 0x04005628 RID: 22056
		public float quadSize;

		// Token: 0x04005629 RID: 22057
		public float yPivotOffset;

		// Token: 0x0400562A RID: 22058
		public string modifiedDate;
	}
}
