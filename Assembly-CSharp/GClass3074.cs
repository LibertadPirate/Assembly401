using System;

// Token: 0x02001888 RID: 6280
public abstract class GClass3074
{
	// Token: 0x04009B20 RID: 39712
	public static GClass3074.GStruct417 DefaultOptions = new GClass3074.GStruct417
	{
		DynamicAdjustmentTolerance = 1f,
		DeliveryTimeEmaDuration = 2,
		CatchupNegativeThreshold = 0f,
		CatchupPositiveThreshold = 2f,
		CatchupSpeed = 0.05000000074505806,
		SlowdownSpeed = 0.05000000074505806
	};

	// Token: 0x04009B21 RID: 39713
	public static readonly int DefaultRemoteFramerate = 50;

	// Token: 0x020030C4 RID: 12484
	public struct GStruct417
	{
		// Token: 0x040108E7 RID: 67815
		public float DynamicAdjustmentTolerance;

		// Token: 0x040108E8 RID: 67816
		public int DeliveryTimeEmaDuration;

		// Token: 0x040108E9 RID: 67817
		public float CatchupNegativeThreshold;

		// Token: 0x040108EA RID: 67818
		public float CatchupPositiveThreshold;

		// Token: 0x040108EB RID: 67819
		public double CatchupSpeed;

		// Token: 0x040108EC RID: 67820
		public double SlowdownSpeed;
	}
}
