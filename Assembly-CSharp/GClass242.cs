using System;
using EFT;

// Token: 0x02000179 RID: 377
public class GClass242 : GClass200<GClass26>
{
	// Token: 0x06000961 RID: 2401 RVA: 0x0017BB13 File Offset: 0x00179D13
	public GClass242(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000962 RID: 2402 RVA: 0x0017BB1C File Offset: 0x00179D1C
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (base.method_0(true) != DoorInteractionStatus.CanRun)
		{
			return;
		}
		this.BotOwner_0.WeaponManager.Melee.RunToEnemyUpdate();
	}
}
