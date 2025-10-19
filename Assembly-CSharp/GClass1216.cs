using System;
using System.Collections;
using System.Collections.Generic;
using Koenigz.PerfectCulling;

// Token: 0x02000BBB RID: 3003
public abstract class GClass1216
{
	// Token: 0x17000D6A RID: 3434
	// (get) Token: 0x06005DB4 RID: 23988 RVA: 0x001B6A21 File Offset: 0x001B4C21
	public static bool IsBaking
	{
		get
		{
			return GClass1216.Ienumerator_0 != null;
		}
	}

	// Token: 0x06005DB5 RID: 23989 RVA: 0x001B6A2B File Offset: 0x001B4C2B
	public static void ScheduleBake(GClass1204 bakeInformation)
	{
		GClass1216.Queue_0.Enqueue(bakeInformation);
	}

	// Token: 0x06005DB6 RID: 23990 RVA: 0x001B6A38 File Offset: 0x001B4C38
	public static void BakeAllScheduled()
	{
	}

	// Token: 0x06005DB7 RID: 23991 RVA: 0x001B6A3A File Offset: 0x001B4C3A
	public static void smethod_0()
	{
	}

	// Token: 0x0400530D RID: 21261
	[NonSerialized]
	public static IEnumerator Ienumerator_0 = null;

	// Token: 0x0400530E RID: 21262
	[NonSerialized]
	public static PerfectCullingBakingBehaviour PerfectCullingBakingBehaviour_0 = null;

	// Token: 0x0400530F RID: 21263
	[NonSerialized]
	public static Queue<GClass1204> Queue_0 = new Queue<GClass1204>();
}
