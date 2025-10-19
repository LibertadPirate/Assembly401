using System;
using EFT;

// Token: 0x02000194 RID: 404
public class GClass233 : GClass228
{
	// Token: 0x0600099A RID: 2458 RVA: 0x0017BDFB File Offset: 0x00179FFB
	public GClass233(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600099B RID: 2459 RVA: 0x0028CF00 File Offset: 0x0028B100
	public override void UpdateNodeByBrain(GClass31 data)
	{
		bool notOpeningDoor = base.method_0(true) != DoorInteractionStatus.OpeningDoor;
		GClass597 gclass = this.BotOwner_0.BotRequestController.CurRequest as GClass597;
		if (gclass == null)
		{
			return;
		}
		ShootPointClass shootPos = gclass.GetShootPos();
		this.BotOwner_0.BotRun.Run(CoverShootType.shoot, shootPos, this.BotOwner_0.Settings.FileSettings.Cover.CHANGE_RUN_TO_COVER_SEC, notOpeningDoor, false, false);
	}
}
