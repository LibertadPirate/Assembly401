using System;
using Comfort.Common;

// Token: 0x02001587 RID: 5511
public class GClass2620 : GClass2613
{
	// Token: 0x0600AE9E RID: 44702 RVA: 0x001EC342 File Offset: 0x001EA542
	public GClass2620(uint[] keys = null) : base(keys)
	{
	}

	// Token: 0x17001AAA RID: 6826
	// (get) Token: 0x0600AE9F RID: 44703 RVA: 0x001EC34B File Offset: 0x001EA54B
	public override string Name
	{
		get
		{
			return "maxLoss";
		}
	}

	// Token: 0x0600AEA0 RID: 44704 RVA: 0x001EC352 File Offset: 0x001EA552
	public override uint GetCurrentValue()
	{
		if (!Singleton<GClass1357>.Instantiated)
		{
			return 0U;
		}
		return (uint)Singleton<GClass1357>.Instance.NetworkQuality.MaxLoss.MeasureStatistics.LastValue;
	}
}
