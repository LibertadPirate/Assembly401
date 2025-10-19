using System;
using EFT;

// Token: 0x0200018D RID: 397
public class GClass249 : GClass200<GClass26>
{
	// Token: 0x0600098C RID: 2444 RVA: 0x0017BD1D File Offset: 0x00179F1D
	public GClass249(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600098D RID: 2445 RVA: 0x0017BD26 File Offset: 0x00179F26
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.BotFollower.PatrolDataFollower.ManualUpdate();
	}
}
