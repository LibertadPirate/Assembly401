using System;
using Comfort.Common;

// Token: 0x02001586 RID: 5510
public class GClass2619 : GClass2613
{
	// Token: 0x0600AE99 RID: 44697 RVA: 0x001EC32D File Offset: 0x001EA52D
	public GClass2619(uint[] keys = null) : base(keys)
	{
	}

	// Token: 0x17001AA9 RID: 6825
	// (get) Token: 0x0600AE9A RID: 44698 RVA: 0x001EC336 File Offset: 0x001EA536
	public override string Name
	{
		get
		{
			return "maxClientServerTimeDiffByPlayer";
		}
	}

	// Token: 0x0600AE9B RID: 44699 RVA: 0x001EC33D File Offset: 0x001EA53D
	public override uint GetCurrentValue()
	{
		return 0U;
	}

	// Token: 0x0600AE9C RID: 44700 RVA: 0x001EC340 File Offset: 0x001EA540
	public override void LateUpdate()
	{
	}

	// Token: 0x0600AE9D RID: 44701 RVA: 0x0050D528 File Offset: 0x0050B728
	public override GClass2611.GClass2612[] GetTimings()
	{
		foreach (uint value in Singleton<GClass1357>.Instance.NetworkQuality.MaxClientServerTimeDiffByPlayerValues)
		{
			base.method_0(value);
		}
		return base.GetTimings();
	}
}
