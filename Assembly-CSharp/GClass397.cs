using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020001CA RID: 458
public class GClass397
{
	// Token: 0x1700027A RID: 634
	// (get) Token: 0x06000A5E RID: 2654 RVA: 0x0017C769 File Offset: 0x0017A969
	public static GClass397 Instance { get; } = new GClass397();

	// Token: 0x06000A5F RID: 2655 RVA: 0x0017C770 File Offset: 0x0017A970
	public GClass397()
	{
		this.GameObject_0 = (GClass861.Load("NavMeshObstacleObj") as GameObject);
		this.Transform_0 = new GameObject("NavMesObs_Container").transform;
	}

	// Token: 0x06000A60 RID: 2656 RVA: 0x0017C7A2 File Offset: 0x0017A9A2
	public void SetObstacle(Vector3 pos)
	{
	}

	// Token: 0x040008B4 RID: 2228
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040008B5 RID: 2229
	[NonSerialized]
	public GameObject GameObject_0;

	// Token: 0x040008B6 RID: 2230
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x040008B7 RID: 2231
	[CompilerGenerated]
	[NonSerialized]
	public static GClass397 Gclass397_0;
}
