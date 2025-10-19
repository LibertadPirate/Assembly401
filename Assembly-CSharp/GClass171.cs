using System;
using EFT;
using UnityEngine;

// Token: 0x0200036C RID: 876
public class GClass171 : GClass168
{
	// Token: 0x170004DA RID: 1242
	// (get) Token: 0x06001CB9 RID: 7353 RVA: 0x00189F93 File Offset: 0x00188193
	public float Single_1
	{
		get
		{
			return this.BotOwner_0.ShootData.LastTriggerPressd;
		}
	}

	// Token: 0x06001CBA RID: 7354 RVA: 0x002E7A00 File Offset: 0x002E5C00
	public GClass171(BotOwner bot, int priority) : base(bot, priority)
	{
		this.BotOwner_0.BotPersonalStats.OnKillTarget += this.method_20;
		this.BotOwner_0.BotPersonalStats.OnHitTarget += this.method_19;
	}

	// Token: 0x06001CBB RID: 7355 RVA: 0x00189FA5 File Offset: 0x001881A5
	public void method_19(IPlayer arg1, DamageInfoStruct arg2, EBodyPart arg3)
	{
		this.Bool_4 = true;
		this.Float_3 = Time.time;
	}

	// Token: 0x06001CBC RID: 7356 RVA: 0x002E7A50 File Offset: 0x002E5C50
	public void method_20(string arg1, DamageInfoStruct arg2)
	{
		this.BotOwner_0.Memory.Spotted(false, null, null);
	}

	// Token: 0x06001CBD RID: 7357 RVA: 0x00189FB9 File Offset: 0x001881B9
	public override void Dispose()
	{
		this.BotOwner_0.BotPersonalStats.OnHitTarget -= this.method_19;
		this.BotOwner_0.BotPersonalStats.OnKillTarget -= this.method_20;
		base.Dispose();
	}

	// Token: 0x06001CBE RID: 7358 RVA: 0x00189FF9 File Offset: 0x001881F9
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		return new AICoreActionEndStruct("noRun", true);
	}

	// Token: 0x06001CBF RID: 7359 RVA: 0x002E7A80 File Offset: 0x002E5C80
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!this.Bool_4 && goalEnemy.CanShoot)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.lay, "CanSh", null);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.lay, "inCover", null);
		}
		if (!this.Bool_5)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "runOnStart", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.crawl, "crawl_1", null);
	}

	// Token: 0x06001CC0 RID: 7360 RVA: 0x0018A006 File Offset: 0x00188206
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x06001CC1 RID: 7361 RVA: 0x0018A018 File Offset: 0x00188218
	public override string Name()
	{
		return "FlZryachFight";
	}

	// Token: 0x06001CC2 RID: 7362 RVA: 0x0018A01F File Offset: 0x0018821F
	public override AICoreActionEndStruct EndCrawlNode()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			if (this.Bool_4)
			{
				this.Bool_4 = false;
			}
			return new AICoreActionEndStruct("inCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001CC3 RID: 7363 RVA: 0x0018A054 File Offset: 0x00188254
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Mover.DistDestination < 10f)
		{
			this.Bool_5 = true;
			return new AICoreActionEndStruct("Close2Cov", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x06001CC4 RID: 7364 RVA: 0x0018A086 File Offset: 0x00188286
	public override AICoreActionEndStruct EndLayNode()
	{
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x040013B0 RID: 5040
	[NonSerialized]
	public float Float_3;

	// Token: 0x040013B1 RID: 5041
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040013B2 RID: 5042
	[NonSerialized]
	public bool Bool_5;
}
