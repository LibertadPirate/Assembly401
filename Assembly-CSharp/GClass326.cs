using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000383 RID: 899
public abstract class GClass326 : BaseBrain
{
	// Token: 0x06001D23 RID: 7459 RVA: 0x0018A3E5 File Offset: 0x001885E5
	public GClass326(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001D24 RID: 7460 RVA: 0x002E9478 File Offset: 0x002E7678
	public void method_6()
	{
		BotsController botsController = this.Owner.BotsGroup.BotGame.BotsController;
		botsController.Bots.OnBotAdd += this.method_7;
		foreach (BotOwner botOwner in botsController.Bots.BotOwners)
		{
			this.method_8(botOwner.BotsGroup);
		}
	}

	// Token: 0x06001D25 RID: 7461 RVA: 0x0018A3F9 File Offset: 0x001885F9
	public void method_7(BotOwner bot)
	{
		this.method_8(bot.BotsGroup);
	}

	// Token: 0x06001D26 RID: 7462 RVA: 0x002E94FC File Offset: 0x002E76FC
	public void method_8(BotsGroup botsGroup)
	{
		BotOwner botOwner;
		if (botsGroup != this.Owner.BotsGroup && botsGroup.HaveBoss(out botOwner))
		{
			WildSpawnType role = botOwner.Profile.Info.Settings.Role;
			if ((role == WildSpawnType.exUsec || role == WildSpawnType.bossKnight) && this.HashSet_0.Add(botsGroup))
			{
				botsGroup.OnReportEnemy += this.method_9;
			}
		}
	}

	// Token: 0x06001D27 RID: 7463 RVA: 0x0018A407 File Offset: 0x00188607
	public void method_9(IPlayer enemy, Vector3 enemyPos, Vector3 weaponRootLast, EEnemyPartVisibleType isVisibleOnlyBySense, BotOwner reporter)
	{
		this.Owner.BotsGroup.SetEnemyPos(enemy, enemyPos, weaponRootLast, EEnemyPartVisibleType.Sence);
	}

	// Token: 0x06001D28 RID: 7464 RVA: 0x0018A41D File Offset: 0x0018861D
	public override void Dispose()
	{
		this.method_10();
		base.Dispose();
	}

	// Token: 0x06001D29 RID: 7465 RVA: 0x002E9564 File Offset: 0x002E7764
	public void method_10()
	{
		foreach (BotsGroup botsGroup in this.HashSet_0)
		{
			botsGroup.OnReportEnemy -= this.method_9;
		}
		this.Owner.BotsGroup.BotGame.BotsController.Bots.OnBotAdd -= this.method_7;
		this.HashSet_0.Clear();
	}

	// Token: 0x04001459 RID: 5209
	[NonSerialized]
	public HashSet<BotsGroup> HashSet_0 = new HashSet<BotsGroup>();
}
