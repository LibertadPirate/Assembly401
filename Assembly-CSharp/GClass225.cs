using System;
using EFT;

// Token: 0x02000162 RID: 354
public class GClass225 : GClass224
{
	// Token: 0x060008F4 RID: 2292 RVA: 0x0017B59A File Offset: 0x0017979A
	public GClass225(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008F5 RID: 2293 RVA: 0x0028A780 File Offset: 0x00288980
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.Sprint(false, true);
		if (this.BotOwner_0.BotLay.IsLay)
		{
			this.BotOwner_0.BotLay.GetUp(false);
		}
		this.NotMovingCheck();
		base.method_6();
		if (!this.BotOwner_0.Mover.HasPathAndNoComplete)
		{
			this.BotOwner_0.SetPose(0f);
			this.BotOwner_0.LookData.SetLookPointByHearing(null);
			this.BotOwner_0.StopMove();
			return;
		}
		this.BotOwner_0.Steering.LookToMovingDirection();
		this.BotOwner_0.SetTargetMoveSpeed(1f);
		this.BotOwner_0.SetPose(1f);
		if (!this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return;
		}
		base.method_7();
	}
}
