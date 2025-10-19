using System;
using System.Collections.Generic;

// Token: 0x0200157E RID: 5502
public class GClass2611
{
	// Token: 0x04008D63 RID: 36195
	public float TimeSpan;

	// Token: 0x04008D64 RID: 36196
	public GClass2611.GClass2612[] Timings;

	// Token: 0x04008D65 RID: 36197
	public Dictionary<string, GClass2611.GClass2612[]> BinTimings;

	// Token: 0x04008D66 RID: 36198
	public ulong[] Memory;

	// Token: 0x04008D67 RID: 36199
	public int RaidNum;

	// Token: 0x02002EFB RID: 12027
	public class GClass2612
	{
		// Token: 0x040103D1 RID: 66513
		public uint Key;

		// Token: 0x040103D2 RID: 66514
		public ulong Value;
	}
}
