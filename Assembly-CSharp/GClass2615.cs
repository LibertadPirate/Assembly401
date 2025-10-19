using System;
using Comfort.Common;

// Token: 0x02001581 RID: 5505
public class GClass2615 : GClass2613
{
	// Token: 0x0600AE89 RID: 44681 RVA: 0x001EC272 File Offset: 0x001EA472
	public GClass2615(uint[] keys = null) : base(keys)
	{
	}

	// Token: 0x17001AA4 RID: 6820
	// (get) Token: 0x0600AE8A RID: 44682 RVA: 0x001EC27B File Offset: 0x001EA47B
	public override string Name
	{
		get
		{
			return "frame";
		}
	}

	// Token: 0x0600AE8B RID: 44683 RVA: 0x001EC282 File Offset: 0x001EA482
	public override uint GetCurrentValue()
	{
		if (!Singleton<GClass1357>.Instantiated)
		{
			return 0U;
		}
		return (uint)Singleton<GClass1357>.Instance.GameFrameMeasurer.MeasureStatistics.LastValue;
	}
}
