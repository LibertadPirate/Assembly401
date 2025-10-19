using System;
using EFT;

// Token: 0x0200017F RID: 383
public class GClass243 : GClass200<GClass26>
{
	// Token: 0x0600096E RID: 2414 RVA: 0x0017BBBE File Offset: 0x00179DBE
	public GClass243(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600096F RID: 2415 RVA: 0x0017BBC7 File Offset: 0x00179DC7
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.LeaveData.UpdateByNode();
	}
}
