using System;

// Token: 0x02000D58 RID: 3416
public class GClass1434
{
	// Token: 0x17000ED4 RID: 3796
	// (get) Token: 0x06006910 RID: 26896 RVA: 0x001BDFB0 File Offset: 0x001BC1B0
	public DateTime DateTime
	{
		get
		{
			return EFTDateTimeClass.LocalDateTimeFromUnixTime(this.date);
		}
	}

	// Token: 0x04005CA1 RID: 23713
	public double date;

	// Token: 0x04005CA2 RID: 23714
	public int placed;

	// Token: 0x04005CA3 RID: 23715
	public int sold;

	// Token: 0x04005CA4 RID: 23716
	public int expired;
}
