using System;
using Comfort.Common;

// Token: 0x02001585 RID: 5509
public class GClass2618 : GClass2613
{
	// Token: 0x0600AE96 RID: 44694 RVA: 0x001EC2F8 File Offset: 0x001EA4F8
	public GClass2618(uint[] keys = null) : base(keys)
	{
	}

	// Token: 0x17001AA8 RID: 6824
	// (get) Token: 0x0600AE97 RID: 44695 RVA: 0x001EC301 File Offset: 0x001EA501
	public override string Name
	{
		get
		{
			return "maxClientServerTimeDiff";
		}
	}

	// Token: 0x0600AE98 RID: 44696 RVA: 0x001EC308 File Offset: 0x001EA508
	public override uint GetCurrentValue()
	{
		if (!Singleton<GClass1357>.Instantiated)
		{
			return 0U;
		}
		return (uint)Singleton<GClass1357>.Instance.NetworkQuality.MaxClientServerTimeDiff.MeasureStatistics.LastValue;
	}
}
