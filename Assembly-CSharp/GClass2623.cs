using System;
using Comfort.Common;

// Token: 0x0200158A RID: 5514
public class GClass2623 : GClass2613
{
	// Token: 0x0600AEA7 RID: 44711 RVA: 0x001EC3E1 File Offset: 0x001EA5E1
	public GClass2623(uint[] keys = null) : base(keys)
	{
	}

	// Token: 0x17001AAD RID: 6829
	// (get) Token: 0x0600AEA8 RID: 44712 RVA: 0x001EC3EA File Offset: 0x001EA5EA
	public override string Name
	{
		get
		{
			return "maxRtt";
		}
	}

	// Token: 0x0600AEA9 RID: 44713 RVA: 0x001EC3F1 File Offset: 0x001EA5F1
	public override uint GetCurrentValue()
	{
		if (!Singleton<GClass1357>.Instantiated)
		{
			return 0U;
		}
		return (uint)Singleton<GClass1357>.Instance.NetworkQuality.MaxRtt.MeasureStatistics.LastValue;
	}
}
