using System;
using Comfort.Common;

// Token: 0x0200158E RID: 5518
public class GClass2624 : GClass2613
{
	// Token: 0x0600AEC1 RID: 44737 RVA: 0x001EC4DF File Offset: 0x001EA6DF
	public GClass2624(uint[] keys = null) : base(keys)
	{
	}

	// Token: 0x17001AB6 RID: 6838
	// (get) Token: 0x0600AEC2 RID: 44738 RVA: 0x001EC4E8 File Offset: 0x001EA6E8
	public override string Name
	{
		get
		{
			return "receivedPacketsCount";
		}
	}

	// Token: 0x0600AEC3 RID: 44739 RVA: 0x001EC4EF File Offset: 0x001EA6EF
	public override uint GetCurrentValue()
	{
		if (!Singleton<GClass1357>.Instantiated)
		{
			return 0U;
		}
		return (uint)Singleton<GClass1357>.Instance.NetworkQuality.ReceivedPacketsCount.MeasureStatistics.LastValue;
	}
}
