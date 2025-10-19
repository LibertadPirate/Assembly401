using System;
using Koenigz.PerfectCulling.EFT.Autotest;
using UnityEngine;

namespace Koenigz.PerfectCulling
{
	// Token: 0x02000BBD RID: 3005
	public class PerfectCullingResourcesLocator : ScriptableObject
	{
		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x06005DBD RID: 23997 RVA: 0x003F64AC File Offset: 0x003F46AC
		public static PerfectCullingResourcesLocator Instance
		{
			get
			{
				if (PerfectCullingResourcesLocator.perfectCullingResourcesLocator_0 == null)
				{
					PerfectCullingResourcesLocator[] array = Resources.LoadAll<PerfectCullingResourcesLocator>(GClass1224.ResourcesFolder);
					if (array.Length == 0)
					{
						return null;
					}
					PerfectCullingResourcesLocator.perfectCullingResourcesLocator_0 = array[0];
				}
				return PerfectCullingResourcesLocator.perfectCullingResourcesLocator_0;
			}
		}

		// Token: 0x04005311 RID: 21265
		private static PerfectCullingResourcesLocator perfectCullingResourcesLocator_0;

		// Token: 0x04005312 RID: 21266
		public Material UnlitTagMaterial;

		// Token: 0x04005313 RID: 21267
		public PerfectCullingSettings Settings;

		// Token: 0x04005314 RID: 21268
		public PerfectCullingColorTable ColorTable;

		// Token: 0x04005315 RID: 21269
		public PerfectCullingVolumeBakeData tempVolumeBakeData;

		// Token: 0x04005316 RID: 21270
		public Shader[] ExcludeTransparentShaders;

		// Token: 0x04005317 RID: 21271
		public Shader[] ValidTransparentShaders;

		// Token: 0x04005318 RID: 21272
		public Material ProxyLightMaterial;

		// Token: 0x04005319 RID: 21273
		public Material RainbowProxyMaterial;

		// Token: 0x0400531A RID: 21274
		public GameObject QuadPrefab;

		// Token: 0x0400531B RID: 21275
		public Mesh[] LightSpheres;

		// Token: 0x0400531C RID: 21276
		public Material AutotestRendererMaterialOpaque;

		// Token: 0x0400531D RID: 21277
		public Material AutotestRendererMaterialTransparent;

		// Token: 0x0400531E RID: 21278
		public Material AutotestProxyMaterialOpaque;

		// Token: 0x0400531F RID: 21279
		public Material AutotestProxyMaterialTransparent;

		// Token: 0x04005320 RID: 21280
		public PerfectCullingAutoTestCamera AutoTestCameraPrefab;

		// Token: 0x04005321 RID: 21281
		public ComputeShader PointExtractorComputeShader;

		// Token: 0x04005322 RID: 21282
		public GameObject AutotestProxyPrefab;

		// Token: 0x04005323 RID: 21283
		public Material AutotestTerrainMaterial;
	}
}
