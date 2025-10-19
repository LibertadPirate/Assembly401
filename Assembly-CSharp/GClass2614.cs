using System;
using Comfort.Common;

// Token: 0x02001580 RID: 5504
public class GClass2614 : GClass2613
{
	// Token: 0x0600AE86 RID: 44678 RVA: 0x001EC242 File Offset: 0x001EA442
	public GClass2614(uint[] keys = null) : base(keys)
	{
	}

	// Token: 0x17001AA3 RID: 6819
	// (get) Token: 0x0600AE87 RID: 44679 RVA: 0x001EC24B File Offset: 0x001EA44B
	public override string Name
	{
		get
		{
			return "fixedUpdate";
		}
	}

	// Token: 0x0600AE88 RID: 44680 RVA: 0x001EC252 File Offset: 0x001EA452
	public override uint GetCurrentValue()
	{
		if (!Singleton<GClass1357>.Instantiated)
		{
			return 0U;
		}
		return (uint)Singleton<GClass1357>.Instance.SingleFixedUpdatesMeasurer.MeasureStatistics.LastValue;
	}
}
