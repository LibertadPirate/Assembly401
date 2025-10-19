using System;
using EFT;

// Token: 0x02000178 RID: 376
public class GClass258 : GClass177<GClass26>
{
	// Token: 0x0600095F RID: 2399 RVA: 0x0017BB0A File Offset: 0x00179D0A
	public GClass258(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000960 RID: 2400 RVA: 0x0028C4F8 File Offset: 0x0028A6F8
	public override void UpdateNodeByBrain(GClass26 data)
	{
		CustomNavigationPoint customNavigationPoint = this.BotOwner_0.BotAttackManager.PointToGo();
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(customNavigationPoint, true);
		if (customNavigationPoint != null)
		{
			this.BotOwner_0.BotLay.DelayPosibleLayFor(1f);
			this.BotOwner_0.Mover.Teleport(customNavigationPoint.Position);
			this.BotOwner_0.Memory.ComeToPoint();
			this.BotOwner_0.StopMove();
		}
	}
}
