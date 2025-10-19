using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000F90 RID: 3984
public abstract class GClass1803
{
	// Token: 0x17001247 RID: 4679
	// (get) Token: 0x06007C85 RID: 31877 RVA: 0x001CB26A File Offset: 0x001C946A
	// (set) Token: 0x06007C86 RID: 31878 RVA: 0x001CB271 File Offset: 0x001C9471
	public static GClass1378 UsualPositionQuantizer { get; set; }

	// Token: 0x17001248 RID: 4680
	// (get) Token: 0x06007C87 RID: 31879 RVA: 0x001CB279 File Offset: 0x001C9479
	// (set) Token: 0x06007C88 RID: 31880 RVA: 0x001CB280 File Offset: 0x001C9480
	public static GClass1378 PrecisePositionQuantizer { get; set; }

	// Token: 0x06007C89 RID: 31881 RVA: 0x0046BB84 File Offset: 0x00469D84
	public static void SetupPositionQuantizer(Bounds levelBounds)
	{
		Vector3 min = levelBounds.min;
		Vector3 max = levelBounds.max;
		GClass1803.UsualPositionQuantizer = new GClass1378(min.x, max.x, 0.001953125f, min.y, max.y, 0.0009765625f, min.z, max.z, 0.001953125f, true);
		GClass1803.PrecisePositionQuantizer = new GClass1378(min.x, max.x, 0.0001953125f, min.y, max.y, 9.765625E-05f, min.z, max.z, 0.0001953125f, true);
	}

	// Token: 0x040069D1 RID: 27089
	[CompilerGenerated]
	[NonSerialized]
	public static GClass1378 Gclass1378_0;

	// Token: 0x040069D2 RID: 27090
	[CompilerGenerated]
	[NonSerialized]
	public static GClass1378 Gclass1378_1;
}
