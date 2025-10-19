using System;
using EFT;

// Token: 0x0200017B RID: 379
public class GClass260 : GClass177<GClass26>
{
	// Token: 0x06000966 RID: 2406 RVA: 0x0017BB6B File Offset: 0x00179D6B
	public GClass260(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000967 RID: 2407 RVA: 0x0028C5E4 File Offset: 0x0028A7E4
	public override void UpdateNodeByBrain(GClass26 data)
	{
		float panicPower = this.BotOwner_0.DangerPointsData.PanicPower;
		this.BotOwner_0.Sprint(false, true);
		this.BotOwner_0.GetPlayer.MovementContext.SetPoseLevel(panicPower, false);
		this.BotOwner_0.StopMove();
		if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.IsVisible)
		{
			this.BotOwner_0.Steering.LookToPoint(this.BotOwner_0.Memory.GoalEnemy.CurrPosition);
			return;
		}
		this.BotOwner_0.LookData.SetLookPointByHearing(this.BotOwner_0.Memory.CurCustomCoverPoint);
	}
}
