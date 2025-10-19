using System;
using UnityEngine;

namespace Koenigz.PerfectCulling
{
	// Token: 0x02000BBF RID: 3007
	[CreateAssetMenu(menuName = "Perfect Culling/PerfectCullingSettings")]
	public class PerfectCullingSettings : ScriptableObject
	{
		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06005DC6 RID: 24006 RVA: 0x001B6A88 File Offset: 0x001B4C88
		public static PerfectCullingSettings Instance
		{
			get
			{
				return PerfectCullingResourcesLocator.Instance.Settings;
			}
		}

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06005DC7 RID: 24007 RVA: 0x001B6A94 File Offset: 0x001B4C94
		public int bakeCameraResolutionWidth
		{
			get
			{
				return this.bakeCameraResolution;
			}
		}

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06005DC8 RID: 24008 RVA: 0x001B6A9C File Offset: 0x001B4C9C
		public int bakeCameraResolutionHeight
		{
			get
			{
				return this.bakeCameraResolution;
			}
		}

		// Token: 0x0400532B RID: 21291
		[Range(16f, 2048f)]
		[Tooltip("Resolution for the actual rendering of a single camera perspective (1 out of 6). Increase this if you are experiencing distant object popping. Decrease this if you are memory constrained on your baking system.")]
		public int bakeCameraResolution = 1024;

		// Token: 0x0400532C RID: 21292
		public bool debugBakeMode;

		// Token: 0x0400532D RID: 21293
		public bool outputPixelData;

		// Token: 0x0400532E RID: 21294
		public bool supportOldDataFormat;

		// Token: 0x0400532F RID: 21295
		public Material proxyTransparentMaterial;

		// Token: 0x04005330 RID: 21296
		public Material sharedOccluderMaterial;

		// Token: 0x04005331 RID: 21297
		public float minCullingOccluderSize;

		// Token: 0x04005332 RID: 21298
		public int numActivationsPerVolume;

		// Token: 0x04005333 RID: 21299
		public bool saveRawBakeData;
	}
}
