using System;
using System.Collections.Generic;

// Token: 0x02000CD8 RID: 3288
public class GClass1322 : CurrentStateAbstractClass
{
	// Token: 0x060065C8 RID: 26056 RVA: 0x001BC312 File Offset: 0x001BA512
	public GClass1322(string name, int hash, List<TransitionClass> outTransitions, float speedMultiplier, SpeedAnimParamClass speedAnimParam, GClass1326 clipInfo) : base(name, hash, outTransitions, speedMultiplier, speedAnimParam)
	{
		this.ClipInfo = clipInfo;
		this.Bool_4 = clipInfo.IsLooped;
	}

	// Token: 0x060065C9 RID: 26057 RVA: 0x001BC336 File Offset: 0x001BA536
	public GClass1322(string name, int hash, float speedMultiplier, SpeedAnimParamClass speedAnimParam, GClass1326 clipInfo) : base(name, hash, speedMultiplier, speedAnimParam)
	{
		this.ClipInfo = clipInfo;
		this.Bool_4 = clipInfo.IsLooped;
	}

	// Token: 0x17000E3F RID: 3647
	// (get) Token: 0x060065CA RID: 26058 RVA: 0x001BC358 File Offset: 0x001BA558
	public override float RealMotionDuration
	{
		get
		{
			return this.ClipInfo.Duration;
		}
	}

	// Token: 0x060065CB RID: 26059 RVA: 0x001BC365 File Offset: 0x001BA565
	public override string ToString()
	{
		return string.Format("{0}, ClipInfo: [{1}]", base.ToString(), this.ClipInfo);
	}

	// Token: 0x17000E40 RID: 3648
	// (get) Token: 0x060065CC RID: 26060 RVA: 0x001BC37D File Offset: 0x001BA57D
	public override bool Loop
	{
		get
		{
			return this.Bool_4;
		}
	}

	// Token: 0x0400598C RID: 22924
	public readonly GClass1326 ClipInfo;

	// Token: 0x0400598D RID: 22925
	[NonSerialized]
	public bool Bool_4;
}
