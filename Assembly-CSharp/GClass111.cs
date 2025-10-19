using System;
using EFT;
using UnityEngine;

// Token: 0x0200032B RID: 811
public class GClass111 : GClass109
{
	// Token: 0x06001923 RID: 6435 RVA: 0x00186C10 File Offset: 0x00184E10
	public GClass111(BotOwner bot, int priority) : base(bot, priority)
	{
		this.BotOwner_0.Memory.OnGoalEnemyChanged += this.method_19;
	}

	// Token: 0x06001924 RID: 6436 RVA: 0x00186C36 File Offset: 0x00184E36
	public void method_19(BotOwner obj)
	{
		if (!this.BotOwner_0.Memory.HaveEnemy)
		{
			this.Bool_5 = false;
		}
	}

	// Token: 0x06001925 RID: 6437 RVA: 0x002D2338 File Offset: 0x002D0538
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (Time.time < this.Float_11 + 1f)
		{
			if (goalEnemy.CanShoot)
			{
				return base.method_15("shtFar1");
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "gteFar1", null);
		}
		else if (!this.Bool_5 && !this.BotOwner_0.Memory.IsUnderFire)
		{
			if (this.method_20())
			{
				return base.method_16(goalEnemy, "sf3");
			}
			if (!goalEnemy.CanShoot || !goalEnemy.IsVisible)
			{
				return base.method_13();
			}
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromCover, "sfc", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "sfp", null);
		}
		else
		{
			if (goalEnemy.Distance < 15f)
			{
				return base.method_16(goalEnemy, "sf1");
			}
			if (goalEnemy.CanShoot && goalEnemy.IsVisible)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "sf", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToEnemy, "s2f", null);
		}
	}

	// Token: 0x06001926 RID: 6438 RVA: 0x002D2444 File Offset: 0x002D0644
	public bool method_20()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && !base.method_17() && (goalEnemy.Distance <= 5f || Time.time - this.BotOwner_0.Memory.LastTimeHit >= 1f) && (goalEnemy.Distance < 15f && goalEnemy.CanShoot) && goalEnemy.IsVisible;
	}

	// Token: 0x06001927 RID: 6439 RVA: 0x00186C51 File Offset: 0x00184E51
	public override void ManualUpdate()
	{
		if (this.Bool_5 && this.Float_10 < Time.time && !this.method_20())
		{
			this.Bool_5 = false;
		}
		base.ManualUpdate();
	}

	// Token: 0x06001928 RID: 6440 RVA: 0x00186C7D File Offset: 0x00184E7D
	public void UpdateLastFarShotTime()
	{
		this.Float_11 = Time.time;
		if (this.BotOwner_0.Brain.BaseBrain.CurLayerInfo == this)
		{
			this.BotOwner_0.Brain.BaseBrain.CalcActionNextFrame();
		}
	}

	// Token: 0x06001929 RID: 6441 RVA: 0x00186CB7 File Offset: 0x00184EB7
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.Boss.Followers.Count == 0;
	}

	// Token: 0x0600192A RID: 6442 RVA: 0x00186CE5 File Offset: 0x00184EE5
	public override string Name()
	{
		return "KlnSolo";
	}

	// Token: 0x0600192B RID: 6443 RVA: 0x002D24BC File Offset: 0x002D06BC
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.Memory.IsUnderFire)
		{
			this.Float_10 = Time.time + 20f;
			this.Bool_5 = true;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.CanShoot && goalEnemy.IsVisible)
		{
			if (goalEnemy.Distance < 15f)
			{
				this.Float_10 = Time.time + 20f;
				this.Bool_5 = true;
				return new AICoreActionEndStruct("cls1", true);
			}
			return new AICoreActionEndStruct("vsb", true);
		}
		else
		{
			if (goalEnemy.Distance < 15f)
			{
				this.Float_10 = Time.time + 20f;
				this.Bool_5 = true;
				return new AICoreActionEndStruct("cls2", true);
			}
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionEndStruct("IsInCover", true);
			}
			return this.AICoreActionEndStruct_1;
		}
	}

	// Token: 0x0600192C RID: 6444 RVA: 0x002D25A8 File Offset: 0x002D07A8
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemynull", true);
		}
		if (!goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("!enemy.CanS", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600192D RID: 6445 RVA: 0x00186CEC File Offset: 0x00184EEC
	public override void Dispose()
	{
		this.BotOwner_0.Memory.OnGoalEnemyChanged -= this.method_19;
		base.Dispose();
	}

	// Token: 0x040011AA RID: 4522
	[NonSerialized]
	public float Float_10;

	// Token: 0x040011AB RID: 4523
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x040011AC RID: 4524
	[NonSerialized]
	public float Float_11;

	// Token: 0x040011AD RID: 4525
	[NonSerialized]
	public const float Float_12 = 1f;
}
