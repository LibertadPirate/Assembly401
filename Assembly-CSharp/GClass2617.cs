using System;
using Comfort.Common;

// Token: 0x02001583 RID: 5507
public class GClass2617 : GClass2613
{
	// Token: 0x0600AE8F RID: 44687 RVA: 0x001EC2C8 File Offset: 0x001EA4C8
	public GClass2617(uint[] keys = null) : base(keys)
	{
	}

	// Token: 0x17001AA6 RID: 6822
	// (get) Token: 0x0600AE90 RID: 44688 RVA: 0x001EC2D1 File Offset: 0x001EA4D1
	public override string Name
	{
		get
		{
			return "gameUpdate";
		}
	}

	// Token: 0x0600AE91 RID: 44689 RVA: 0x001EC2D8 File Offset: 0x001EA4D8
	public override uint GetCurrentValue()
	{
		if (!Singleton<GClass1357>.Instantiated)
		{
			return 0U;
		}
		return (uint)Singleton<GClass1357>.Instance.GameUpdateMeasurer.MeasureStatistics.LastValue;
	}
}
