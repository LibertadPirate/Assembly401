using System;
using Comfort.Common;

// Token: 0x02001589 RID: 5513
public class GClass2622 : GClass2613
{
	// Token: 0x0600AEA4 RID: 44708 RVA: 0x001EC3AC File Offset: 0x001EA5AC
	public GClass2622(uint[] keys = null) : base(keys)
	{
	}

	// Token: 0x17001AAC RID: 6828
	// (get) Token: 0x0600AEA5 RID: 44709 RVA: 0x001EC3B5 File Offset: 0x001EA5B5
	public override string Name
	{
		get
		{
			return "maxPacketsQueueTime";
		}
	}

	// Token: 0x0600AEA6 RID: 44710 RVA: 0x001EC3BC File Offset: 0x001EA5BC
	public override uint GetCurrentValue()
	{
		if (!Singleton<GClass1357>.Instantiated)
		{
			return 0U;
		}
		return (uint)Singleton<GClass1357>.Instance.NetworkQuality.MaxPacketsQueueTime.MeasureStatistics.LastValue;
	}
}
