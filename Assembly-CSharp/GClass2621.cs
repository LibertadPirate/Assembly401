using System;
using Comfort.Common;

// Token: 0x02001588 RID: 5512
public class GClass2621 : GClass2613
{
	// Token: 0x0600AEA1 RID: 44705 RVA: 0x001EC377 File Offset: 0x001EA577
	public GClass2621(uint[] keys = null) : base(keys)
	{
	}

	// Token: 0x17001AAB RID: 6827
	// (get) Token: 0x0600AEA2 RID: 44706 RVA: 0x001EC380 File Offset: 0x001EA580
	public override string Name
	{
		get
		{
			return "maxPacketsQueueCount";
		}
	}

	// Token: 0x0600AEA3 RID: 44707 RVA: 0x001EC387 File Offset: 0x001EA587
	public override uint GetCurrentValue()
	{
		if (!Singleton<GClass1357>.Instantiated)
		{
			return 0U;
		}
		return (uint)Singleton<GClass1357>.Instance.NetworkQuality.MaxPacketsQueueCount.MeasureStatistics.LastValue;
	}
}
