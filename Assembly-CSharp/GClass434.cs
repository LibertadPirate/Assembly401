using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200026F RID: 623
public class GClass434 : GClass433
{
	// Token: 0x06001089 RID: 4233 RVA: 0x0018099C File Offset: 0x0017EB9C
	public GClass434([NotNull] BotOwner owner, [NotNull] BotBoss bossLogic) : base(owner, bossLogic)
	{
		this.Gclass25_0 = new GClass25(5f, new Action(this.method_7), false);
	}

	// Token: 0x0600108A RID: 4234 RVA: 0x002A9F08 File Offset: 0x002A8108
	public void method_7()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return;
		}
		if (Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal > 10f)
		{
			return;
		}
		this.BotOwner_0.BotsGroup.BotGame.BotsController.EventsController.BotsMinotaurLabirint.ReportInfo(goalEnemy.Person, this.BotOwner_0);
	}

	// Token: 0x0600108B RID: 4235 RVA: 0x001809C3 File Offset: 0x0017EBC3
	public override void BossLogicUpdate()
	{
		base.BossLogicUpdate();
		this.Gclass25_0.Update();
	}

	// Token: 0x04000D46 RID: 3398
	[NonSerialized]
	public GClass25 Gclass25_0;
}
