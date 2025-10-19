using System;
using EFT;

// Token: 0x02000265 RID: 613
public class GClass450 : ABossLogic
{
	// Token: 0x06001019 RID: 4121 RVA: 0x00180595 File Offset: 0x0017E795
	public GClass450(BotOwner owner, BotBoss bossLogic) : base(owner, bossLogic)
	{
	}

	// Token: 0x0600101A RID: 4122 RVA: 0x0018059F File Offset: 0x0017E79F
	public override void SetPatrolMode()
	{
	}

	// Token: 0x0600101B RID: 4123 RVA: 0x001805A1 File Offset: 0x0017E7A1
	public override void Activate()
	{
		this.BotOwner_0.GetPlayer.BeingHitAction += this.method_1;
		this.BotOwner_0.GetPlayer.OnPlayerDead += this.method_0;
	}

	// Token: 0x0600101C RID: 4124 RVA: 0x001805DB File Offset: 0x0017E7DB
	public void method_0(Player player, IPlayer lastaggressor, DamageInfoStruct damageinfo, EBodyPart part)
	{
		this.BotOwner_0.BotsGroup.BotGame.BotsController.EventsController.BotHalloweenEvent.AddToKill(lastaggressor);
	}

	// Token: 0x0600101D RID: 4125 RVA: 0x002A8F8C File Offset: 0x002A718C
	public void method_1(DamageInfoStruct info, EBodyPart arg2, float arg3)
	{
		if (!info.HaveOwner || info.Player.IsAI)
		{
			return;
		}
		this.BotOwner_0.BotsGroup.BotGame.BotsController.EventsController.BotHalloweenEvent.AddToKill(info.Player.iPlayer);
		if (this.BotOwner_0.HealthController.IsAlive)
		{
			return;
		}
		this.BotOwner_0.BotsController.EventsController.BotHalloweenEvent.PeaceZryachiyKilled();
	}

	// Token: 0x0600101E RID: 4126 RVA: 0x00180602 File Offset: 0x0017E802
	public override void BossLogicUpdate()
	{
	}

	// Token: 0x0600101F RID: 4127 RVA: 0x002A900C File Offset: 0x002A720C
	public override void Dispose()
	{
		this.BotOwner_0.GetPlayer.BeingHitAction -= this.method_1;
		if (this.BotOwner_0.HealthController.IsAlive)
		{
			return;
		}
		this.BotOwner_0.GetPlayer.OnPlayerDead -= this.method_0;
		this.BotOwner_0.BotsController.EventsController.BotHalloweenEvent.PeaceZryachiyKilled();
	}
}
