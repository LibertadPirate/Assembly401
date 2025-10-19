using System;
using EFT;
using EFT.HealthSystem;
using UnityEngine;

// Token: 0x02000329 RID: 809
public abstract class GClass109 : GClass108
{
	// Token: 0x06001907 RID: 6407 RVA: 0x00186AED File Offset: 0x00184CED
	public GClass109(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Gclass459_0 = GClass459.Create(bot);
	}

	// Token: 0x06001908 RID: 6408 RVA: 0x002D1668 File Offset: 0x002CF868
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_16(EnemyInfo enemy, string info)
	{
		if (this.Float_8 < Time.time && !this.method_17())
		{
			this.Float_9 = Time.time;
			this.Gclass459_0.SetLastStartAttack();
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.oneMeleeAttack, info, null);
		}
		if (enemy.CanShoot)
		{
			return base.method_15(info);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, info, null);
	}

	// Token: 0x06001909 RID: 6409 RVA: 0x002D16C4 File Offset: 0x002CF8C4
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		if (this.Float_7 < Time.time)
		{
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (goalEnemy != null && goalEnemy.Distance < 10f)
			{
				ActiveHealthController activeHealthController = goalEnemy.Person.HealthController as ActiveHealthController;
				if (activeHealthController != null)
				{
					activeHealthController.AddMisfireEffect(new float?(5f), true);
				}
				this.Float_7 = Time.time + 4f;
			}
		}
		AICoreActionEndStruct aicoreActionEndStruct = this.method_18();
		if (aicoreActionEndStruct.Value)
		{
			this.Float_8 = Time.time + 15f;
		}
		return aicoreActionEndStruct;
	}

	// Token: 0x0600190A RID: 6410 RVA: 0x00186B03 File Offset: 0x00184D03
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (base.method_14())
		{
			this.Float_4 = Time.time;
			return new AICoreActionEndStruct("CvrNtFnd", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x0600190B RID: 6411 RVA: 0x002D1754 File Offset: 0x002CF954
	public bool method_17()
	{
		int num = 0;
		foreach (EnemyInfo enemyInfo in this.BotOwner_0.EnemiesController.EnemyInfos.Values)
		{
			if (enemyInfo.Distance < 30f && Time.time - enemyInfo.GroupInfo.EnemyLastSeenTimeSense < 20f)
			{
				num++;
			}
		}
		return num > 1;
	}

	// Token: 0x0600190C RID: 6412 RVA: 0x002D17E4 File Offset: 0x002CF9E4
	public AICoreActionEndStruct method_18()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemy null", true);
		}
		if (goalEnemy.Distance > 5f && Time.time - this.BotOwner_0.Memory.LastTimeHit < 1f)
		{
			this.Bool_4 = false;
			return new AICoreActionEndStruct("getHit", true);
		}
		if (this.Float_6 < Time.time)
		{
			this.Float_6 = Time.time + 0.5f;
			foreach (BotOwner botOwner in this.BotOwner_0.Boss.Followers)
			{
				if (botOwner.Memory.HaveEnemy && botOwner.Memory.GoalEnemy.Person.Id == goalEnemy.Person.Id)
				{
					botOwner.ShootData.BlockFor(0.6f);
				}
			}
		}
		if (this.Bool_4 && Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal > 2f)
		{
			this.Bool_4 = false;
			return new AICoreActionEndStruct("no vision gr", true);
		}
		return this.Gclass459_0.EndOneMeleeAttack();
	}

	// Token: 0x04001195 RID: 4501
	[NonSerialized]
	public float Float_6;

	// Token: 0x04001196 RID: 4502
	[NonSerialized]
	public float Float_7;

	// Token: 0x04001197 RID: 4503
	[NonSerialized]
	public float Float_8;

	// Token: 0x04001198 RID: 4504
	[NonSerialized]
	public float Float_9;

	// Token: 0x04001199 RID: 4505
	[NonSerialized]
	public GClass459 Gclass459_0;

	// Token: 0x0400119A RID: 4506
	public const float DIST_TO_ATTACK_CLOSE = 15f;

	// Token: 0x0400119B RID: 4507
	public const float DIST_TO_GET_HIT_NO_ATTACK = 5f;

	// Token: 0x0400119C RID: 4508
	public const int MAX_ENEMIES_TO_MELEE = 1;

	// Token: 0x0400119D RID: 4509
	[NonSerialized]
	public bool Bool_4;
}
