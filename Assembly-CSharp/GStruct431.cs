using System;
using EFT;
using UnityEngine;

// Token: 0x02001C75 RID: 7285
public struct GStruct431
{
	// Token: 0x0600DC89 RID: 56457 RVA: 0x00209DFC File Offset: 0x00207FFC
	public bool HasValidPath()
	{
		return this.WatchPrefab != null && !string.IsNullOrEmpty(this.WatchPrefab.path);
	}

	// Token: 0x0600DC8A RID: 56458 RVA: 0x00584880 File Offset: 0x00582A80
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}, {4}: {5}", new object[]
		{
			"WatchPrefab",
			this.WatchPrefab,
			"WatchPosition",
			this.WatchPosition.ToString("G5"),
			"WatchRotation",
			this.WatchRotation
		});
	}

	// Token: 0x0400A807 RID: 43015
	public ResourceKey WatchPrefab;

	// Token: 0x0400A808 RID: 43016
	public Vector3 WatchPosition;

	// Token: 0x0400A809 RID: 43017
	public Vector3 WatchRotation;
}
