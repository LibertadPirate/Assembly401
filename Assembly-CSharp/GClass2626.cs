using System;
using Comfort.Common;

// Token: 0x02001593 RID: 5523
public class GClass2626 : GClass2613
{
	// Token: 0x0600AED6 RID: 44758 RVA: 0x001EC5B4 File Offset: 0x001EA7B4
	public GClass2626(uint[] keys = null) : base(keys)
	{
	}

	// Token: 0x17001AC4 RID: 6852
	// (get) Token: 0x0600AED7 RID: 44759 RVA: 0x001EC5BD File Offset: 0x001EA7BD
	public override string Name
	{
		get
		{
			return "unprocessedPacketsCount";
		}
	}

	// Token: 0x0600AED8 RID: 44760 RVA: 0x001EC5C4 File Offset: 0x001EA7C4
	public override uint GetCurrentValue()
	{
		if (!Singleton<GClass1357>.Instantiated)
		{
			return 0U;
		}
		return (uint)Singleton<GClass1357>.Instance.NetworkQuality.UnprocessedPacketsCount.MeasureStatistics.LastValue;
	}
}
