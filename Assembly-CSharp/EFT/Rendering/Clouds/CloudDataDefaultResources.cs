using System;
using UnityEngine;

namespace EFT.Rendering.Clouds
{
	// Token: 0x02001302 RID: 4866
	public class CloudDataDefaultResources : ScriptableObject
	{
		// Token: 0x1700173D RID: 5949
		// (get) Token: 0x06009C8D RID: 40077 RVA: 0x001DFC8D File Offset: 0x001DDE8D
		public Texture2D DefaultCloudMap
		{
			get
			{
				return this._defaultCloudMap;
			}
		}

		// Token: 0x1700173E RID: 5950
		// (get) Token: 0x06009C8E RID: 40078 RVA: 0x001DFC95 File Offset: 0x001DDE95
		public ComputeShader BakeCloudTextureCs
		{
			get
			{
				return this._bakeCloudTextureCs;
			}
		}

		// Token: 0x1700173F RID: 5951
		// (get) Token: 0x06009C8F RID: 40079 RVA: 0x001DFC9D File Offset: 0x001DDE9D
		public ComputeShader BakeCloudShadowsCs
		{
			get
			{
				return this._bakeCloudShadowsCs;
			}
		}

		// Token: 0x17001740 RID: 5952
		// (get) Token: 0x06009C90 RID: 40080 RVA: 0x001DFCA5 File Offset: 0x001DDEA5
		public Shader CloudLayerPS
		{
			get
			{
				return this._cloudLayerPS;
			}
		}

		// Token: 0x17001741 RID: 5953
		// (get) Token: 0x06009C91 RID: 40081 RVA: 0x001DFCAD File Offset: 0x001DDEAD
		public static CloudDataDefaultResources Instance
		{
			get
			{
				if (CloudDataDefaultResources.cloudDataDefaultResources_0)
				{
					return CloudDataDefaultResources.cloudDataDefaultResources_0;
				}
				CloudDataDefaultResources.cloudDataDefaultResources_0 = Resources.Load<CloudDataDefaultResources>("CloudDataDefaultResources");
				if (CloudDataDefaultResources.cloudDataDefaultResources_0 == null)
				{
					throw new NullReferenceException("There is no CloudDataDefaultResources!");
				}
				return CloudDataDefaultResources.cloudDataDefaultResources_0;
			}
		}

		// Token: 0x04007EF8 RID: 32504
		[SerializeField]
		private Texture2D _defaultCloudMap;

		// Token: 0x04007EF9 RID: 32505
		[SerializeField]
		private ComputeShader _bakeCloudTextureCs;

		// Token: 0x04007EFA RID: 32506
		[SerializeField]
		private ComputeShader _bakeCloudShadowsCs;

		// Token: 0x04007EFB RID: 32507
		[SerializeField]
		private Shader _cloudLayerPS;

		// Token: 0x04007EFC RID: 32508
		private static CloudDataDefaultResources cloudDataDefaultResources_0;
	}
}
