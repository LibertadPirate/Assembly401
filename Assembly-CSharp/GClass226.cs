using System;
using EFT;

// Token: 0x02000174 RID: 372
public class GClass226 : GClass224
{
	// Token: 0x06000931 RID: 2353 RVA: 0x0017B98E File Offset: 0x00179B8E
	public GClass226(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000932 RID: 2354 RVA: 0x0028B480 File Offset: 0x00289680
	public override void UpdateNodeByBrain(GClass26 data)
	{
		bool val = base.method_0(true) == DoorInteractionStatus.CanRun;
		this.BotOwner_0.Sprint(val, true);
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
