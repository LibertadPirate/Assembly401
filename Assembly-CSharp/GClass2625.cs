using System;
using Comfort.Common;

// Token: 0x0200158F RID: 5519
public class GClass2625 : GClass2613
{
	// Token: 0x0600AEC4 RID: 44740 RVA: 0x001EC514 File Offset: 0x001EA714
	public GClass2625(uint[] keys = null) : base(keys)
	{
	}

	// Token: 0x17001AB7 RID: 6839
	// (get) Token: 0x0600AEC5 RID: 44741 RVA: 0x001EC51D File Offset: 0x001EA71D
	public override string Name
	{
		get
		{
			return "render";
		}
	}

	// Token: 0x0600AEC6 RID: 44742 RVA: 0x001EC524 File Offset: 0x001EA724
	public override uint GetCurrentValue()
	{
		if (!Singleton<GClass1357>.Instantiated)
		{
			return 0U;
		}
		return (uint)Singleton<GClass1357>.Instance.RenderMeasurer.MeasureStatistics.LastValue;
	}
}
