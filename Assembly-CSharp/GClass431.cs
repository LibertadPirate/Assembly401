using System;
using EFT;
using UnityEngine;

// Token: 0x02000250 RID: 592
public class GClass431 : ABossLogic
{
	// Token: 0x06000EAF RID: 3759 RVA: 0x0017F8CB File Offset: 0x0017DACB
	public GClass431(BotOwner owner, BotBoss bossLogic) : base(owner, bossLogic)
	{
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x002A2E7C File Offset: 0x002A107C
	public override void SetPatrolMode()
	{
		PatrolPointChooserBasic pointChooser = PatrollingData.GetPointChooser(this.BotOwner_0, PatrolMode.bossCoverScouts, this.BotOwner_0.SpawnProfileData);
		this.BotOwner_0.PatrollingData.SetMode(PatrolMode.bossCoverScouts, pointChooser);
	}

	// Token: 0x06000EB1 RID: 3761 RVA: 0x0017F8D5 File Offset: 0x0017DAD5
	public override void Activate()
	{
		this.method_0();
	}

	// Token: 0x06000EB2 RID: 3762 RVA: 0x0017F8DD File Offset: 0x0017DADD
	public override void BossLogicUpdate()
	{
	}

	// Token: 0x06000EB3 RID: 3763 RVA: 0x002A2EB4 File Offset: 0x002A10B4
	public void method_0()
	{
		foreach (BotOwner botOwner in this.BotOwner_0.BotsGroup.BotGame.BotsController.Bots.BotOwners)
		{
			if (botOwner.Profile.Info.Settings.Role == WildSpawnType.bossBoar)
			{
				this.method_1(botOwner);
				break;
			}
		}
	}

	// Token: 0x06000EB4 RID: 3764 RVA: 0x002A2F38 File Offset: 0x002A1138
	public void method_1(BotOwner bot)
	{
		this.BotOwner_1 = bot;
		this.Ginterface8_0 = (bot.Boss.BossLogic as GInterface8);
		this.BotOwner_1.BotsGroup.OnReportEnemy += this.method_2;
		this.BotOwner_0.BotsGroup.OnReportEnemy += this.method_4;
		this.BotOwner_1.OnBotStateChange += this.method_3;
	}

	// Token: 0x06000EB5 RID: 3765 RVA: 0x0017F8DF File Offset: 0x0017DADF
	public void method_2(IPlayer enemy, Vector3 enemypos, Vector3 weaponrootlast, EEnemyPartVisibleType visibleType, BotOwner reporter)
	{
		this.BotOwner_0.BotsGroup.SetEnemyPos(enemy, enemypos, weaponrootlast, visibleType);
	}

	// Token: 0x06000EB6 RID: 3766 RVA: 0x0017F8F6 File Offset: 0x0017DAF6
	public void method_3(EBotState obj)
	{
		if (obj == EBotState.Disposed)
		{
			this.Dispose();
		}
	}

	// Token: 0x06000EB7 RID: 3767 RVA: 0x0017F902 File Offset: 0x0017DB02
	public void method_4(IPlayer enemy, Vector3 enemypos, Vector3 weaponrootlast, EEnemyPartVisibleType visibleType, BotOwner reporter)
	{
		this.Ginterface8_0.ReportEnemy(enemy, enemypos, visibleType);
		this.Ginterface8_0.SetWantSuppress();
	}

	// Token: 0x06000EB8 RID: 3768 RVA: 0x002A2FB4 File Offset: 0x002A11B4
	public override void Dispose()
	{
		this.BotOwner_0.BotsGroup.OnReportEnemy -= this.method_4;
		if (this.BotOwner_1 != null)
		{
			this.BotOwner_1.BotsGroup.OnReportEnemy -= this.method_2;
			this.BotOwner_1.OnBotStateChange -= this.method_3;
			this.BotOwner_1 = null;
		}
	}

	// Token: 0x04000C81 RID: 3201
	[NonSerialized]
	public BotOwner BotOwner_1;

	// Token: 0x04000C82 RID: 3202
	[NonSerialized]
	public GInterface8 Ginterface8_0;
}
