using System;

// Token: 0x020010BD RID: 4285
public abstract class GClass2075
{
	// Token: 0x17001473 RID: 5235
	// (get) Token: 0x06008624 RID: 34340 RVA: 0x001D15EB File Offset: 0x001CF7EB
	public static int Count
	{
		get
		{
			return GClass2075.Array_0.Length;
		}
	}

	// Token: 0x04006FDF RID: 28639
	[NonSerialized]
	public static Array Array_0 = Enum.GetValues(typeof(EInteraction));
}
