using System;
using EFT;

// Token: 0x0200018C RID: 396
public class GClass248 : GClass200<GClass26>
{
	// Token: 0x0600098A RID: 2442 RVA: 0x0017BD14 File Offset: 0x00179F14
	public GClass248(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600098B RID: 2443 RVA: 0x0028CCC8 File Offset: 0x0028AEC8
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.SetPose(1f);
		if (this.BotOwner_0.BotFollower != null && this.BotOwner_0.BotFollower.PatrolDataFollower.IsInited)
		{
			this.BotOwner_0.BotFollower.PatrolDataFollower.ManualUpdate();
			return;
		}
		this.BotOwner_0.Sprint(false, true);
		if (this.BotOwner_0.PatrollingData.CurPatrolPoint == null)
		{
			this.BotOwner_0.PatrollingData.FindNextPoint(true, false, null);
			return;
		}
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.PatrollingData.ManualUpdate(true);
		this.BotOwner_0.PatrollingData.MoveUpdate();
	}
}
