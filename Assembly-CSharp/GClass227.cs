using System;
using EFT;

// Token: 0x02000173 RID: 371
public class GClass227 : GClass222
{
	// Token: 0x0600092E RID: 2350 RVA: 0x0017B978 File Offset: 0x00179B78
	public GClass227(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600092F RID: 2351 RVA: 0x0028B3B4 File Offset: 0x002895B4
	public override void UpdateNodeByBrain(GClass26 data)
	{
		bool flag = base.method_0(true) == DoorInteractionStatus.CanRun;
		this.BotOwner_0.SetTargetMoveSpeed(1f);
		this.NotMovingCheck();
		base.method_6();
		this.BotOwner_0.SetPose(1f);
		if (flag && this.BotOwner_0.Mover.HasPathAndNoComplete)
		{
			this.BotOwner_0.Steering.LookToMovingDirection();
			this.BotOwner_0.Sprint(true, true);
		}
		else
		{
			this.BotOwner_0.LookData.SetLookPointByHearing(null);
			this.BotOwner_0.Sprint(false, true);
		}
		if (!this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return;
		}
		this.method_7();
	}

	// Token: 0x06000930 RID: 2352 RVA: 0x0017B981 File Offset: 0x00179B81
	public void method_7()
	{
		this.BotOwner_0.StopMove();
	}
}
