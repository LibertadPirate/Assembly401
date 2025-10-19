using System;
using EFT;
using UnityEngine;

// Token: 0x0200031D RID: 797
public class GClass98 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004B5 RID: 1205
	// (get) Token: 0x06001880 RID: 6272 RVA: 0x001865CA File Offset: 0x001847CA
	public GClass98.EZombieMode CurrentZombieMode
	{
		get
		{
			return this.EzombieMode_0;
		}
	}

	// Token: 0x06001881 RID: 6273 RVA: 0x001865D2 File Offset: 0x001847D2
	public GClass98(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001882 RID: 6274 RVA: 0x002CF298 File Offset: 0x002CD498
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.Float_9 > 0f)
		{
			float float_ = this.Float_9;
			this.Float_9 = 0f;
			this.HoldFor(float_);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "wf", null);
		}
		this.Float_6 = GClass856.Random(3f, 5f);
		this.Float_5 = GClass856.Random(2f, 4f);
		switch (this.EzombieMode_0)
		{
		case GClass98.EZombieMode.Slow:
			return this.method_13();
		case GClass98.EZombieMode.Fast:
			return this.method_14();
		case GClass98.EZombieMode.Shooting:
			return this.method_15();
		default:
			return this.method_13();
		}
	}

	// Token: 0x06001883 RID: 6275 RVA: 0x002CF33C File Offset: 0x002CD53C
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_13()
	{
		this.method_16();
		if (this.BotOwner_0.Memory.GoalEnemy.Distance < 4f)
		{
			if (this.BotOwner_0.WeaponManager.Selector.CanChangeToMeleeWeapons)
			{
				this.BotOwner_0.WeaponManager.Selector.ChangeToMelee();
			}
			this.Float_7 = Time.time;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.oneMeleeAttack, "atk1", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemyZigZag, "gzz1", null);
	}

	// Token: 0x06001884 RID: 6276 RVA: 0x002CF3C0 File Offset: 0x002CD5C0
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_14()
	{
		this.method_16();
		if (this.BotOwner_0.Memory.GoalEnemy.Distance < 4f)
		{
			if (this.BotOwner_0.WeaponManager.Selector.CanChangeToMeleeWeapons)
			{
				this.BotOwner_0.WeaponManager.Selector.ChangeToMelee();
			}
			this.Float_7 = Time.time;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.oneMeleeAttack, "atk2", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToEnemyZigZag, "rzz2", null);
	}

	// Token: 0x06001885 RID: 6277 RVA: 0x002CF444 File Offset: 0x002CD644
	public override void ManualUpdate()
	{
		base.ManualUpdate();
		if (this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + GClass856.Random(1f, 3f);
			this.BotOwner_0.BotTalk.DropNextSayPeriod();
			this.BotOwner_0.BotTalk.Say(EPhraseTrigger.OnEnemyConversation, true, null);
		}
	}

	// Token: 0x06001886 RID: 6278 RVA: 0x002CF4AC File Offset: 0x002CD6AC
	public override AICoreActionEndStruct EndGoToEnemyZigZag()
	{
		this.method_16();
		if (this.EzombieMode_0 == GClass98.EZombieMode.Shooting)
		{
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (goalEnemy != null && (!goalEnemy.IsVisible || !goalEnemy.CanShoot))
			{
				return this.AICoreActionEndStruct_1;
			}
			return new AICoreActionEndStruct("gh3k", true);
		}
		else
		{
			if (this.BotOwner_0.Memory.GoalEnemy.Distance < 2.8f)
			{
				return this.AICoreActionEndStruct;
			}
			return this.AICoreActionEndStruct_1;
		}
	}

	// Token: 0x06001887 RID: 6279 RVA: 0x002CF528 File Offset: 0x002CD728
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_15()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!goalEnemy.CanShoot)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemyZigZag, "gzz3", null);
		}
		this.method_16();
		if (this.BotOwner_0.WeaponManager.Selector.CanChangeToMeleeWeapons)
		{
			this.BotOwner_0.WeaponManager.Selector.TryChangeToMain();
		}
		if (goalEnemy.IsVisible && goalEnemy.Distance < 15f)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "jh3p", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "sht3", null);
	}

	// Token: 0x06001888 RID: 6280 RVA: 0x001865EE File Offset: 0x001847EE
	public void SetZombieMode(GClass98.EZombieMode mode)
	{
		this.EzombieMode_0 = mode;
	}

	// Token: 0x06001889 RID: 6281 RVA: 0x002CF5C0 File Offset: 0x002CD7C0
	public void method_16()
	{
		if (this.BotOwner_0.Memory.LastEnemyTimeSeen > Time.time - 1f && Time.time > this.Float_8 + 10f)
		{
			this.BotOwner_0.GameEventsData.HalloweenGameEvent.ReportSeenEnemy(this.BotOwner_0.Memory.GoalEnemy.Person);
			this.Float_8 = Time.time;
		}
	}

	// Token: 0x0600188A RID: 6282 RVA: 0x002CF634 File Offset: 0x002CD834
	public override AICoreActionEndStruct EndRunToEnemyZigZag()
	{
		this.method_16();
		if (this.EzombieMode_0 == GClass98.EZombieMode.Shooting)
		{
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (goalEnemy != null && (!goalEnemy.IsVisible || !goalEnemy.CanShoot))
			{
				return this.AICoreActionEndStruct_1;
			}
			return new AICoreActionEndStruct("errzz", true);
		}
		else
		{
			if (this.BotOwner_0.Memory.GoalEnemy.Distance < 2.8f)
			{
				return this.AICoreActionEndStruct;
			}
			return this.AICoreActionEndStruct_1;
		}
	}

	// Token: 0x0600188B RID: 6283 RVA: 0x002CF6B0 File Offset: 0x002CD8B0
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemynull", true);
		}
		this.method_16();
		if (goalEnemy.CanShoot && goalEnemy.IsVisible)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("!VanS", true);
	}

	// Token: 0x0600188C RID: 6284 RVA: 0x002CF708 File Offset: 0x002CD908
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		this.method_16();
		if (this.Float_6 > 0f && Time.time - this.Float_7 > this.Float_6)
		{
			if (this.Float_5 > 0f)
			{
				this.Float_9 = GClass856.Random(1f, this.Float_5);
			}
			return new AICoreActionEndStruct("rndTimer", true);
		}
		if (this.BotOwner_0.Memory.LastEnemyTimeSeen > Time.time - 1f && Time.time > this.Float_8 + 10f)
		{
			this.BotOwner_0.GameEventsData.HalloweenGameEvent.ReportSeenEnemy(this.BotOwner_0.Memory.GoalEnemy.Person);
			this.Float_8 = Time.time;
		}
		return base.EndOneMeleeAttack();
	}

	// Token: 0x0600188D RID: 6285 RVA: 0x001865F7 File Offset: 0x001847F7
	public override AICoreActionEndStruct EndRunToCover()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600188E RID: 6286 RVA: 0x001865FF File Offset: 0x001847FF
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600188F RID: 6287 RVA: 0x00186607 File Offset: 0x00184807
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (!this.Bool_2)
		{
			return this.AICoreActionEndStruct;
		}
		if (this.Float_2 > Time.time)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001890 RID: 6288 RVA: 0x00186632 File Offset: 0x00184832
	public override AICoreActionEndStruct EndAttackMoving()
	{
		this.method_16();
		if (this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001891 RID: 6289 RVA: 0x0018665E File Offset: 0x0018485E
	public void Call()
	{
		this.Float_11 = Time.time;
	}

	// Token: 0x06001892 RID: 6290 RVA: 0x002CF7D8 File Offset: 0x002CD9D8
	public bool method_17()
	{
		return this.BotOwner_0.Memory.GoalEnemy != null && (this.BotOwner_0.Memory.LastEnemyTimeSeen > Time.time - 20f || this.Float_11 > Time.time - 20f);
	}

	// Token: 0x06001893 RID: 6291 RVA: 0x0018666B File Offset: 0x0018486B
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && this.method_17();
	}

	// Token: 0x06001894 RID: 6292 RVA: 0x002CF82C File Offset: 0x002CDA2C
	public override string Name()
	{
		switch (this.EzombieMode_0)
		{
		case GClass98.EZombieMode.Slow:
			return "ZombieSlow";
		case GClass98.EZombieMode.Fast:
			return "ZombieFast";
		case GClass98.EZombieMode.Shooting:
			return "ZombieShooting";
		default:
			return "Zombie[?]";
		}
	}

	// Token: 0x0400116B RID: 4459
	[NonSerialized]
	public float Float_3;

	// Token: 0x0400116C RID: 4460
	[NonSerialized]
	public const float Float_4 = 4f;

	// Token: 0x0400116D RID: 4461
	[NonSerialized]
	public GClass98.EZombieMode EzombieMode_0 = GClass98.EZombieMode.Fast;

	// Token: 0x0400116E RID: 4462
	[NonSerialized]
	public float Float_5 = 1f;

	// Token: 0x0400116F RID: 4463
	[NonSerialized]
	public float Float_6;

	// Token: 0x04001170 RID: 4464
	[NonSerialized]
	public float Float_7;

	// Token: 0x04001171 RID: 4465
	[NonSerialized]
	public float Float_8;

	// Token: 0x04001172 RID: 4466
	[NonSerialized]
	public float Float_9;

	// Token: 0x04001173 RID: 4467
	[NonSerialized]
	public const float Float_10 = 10f;

	// Token: 0x04001174 RID: 4468
	public const float MIN_TALK_DELAY = 1f;

	// Token: 0x04001175 RID: 4469
	public const float MAX_TALK_DELAY = 3f;

	// Token: 0x04001176 RID: 4470
	[NonSerialized]
	public float Float_11;

	// Token: 0x02002299 RID: 8857
	public enum EZombieMode
	{
		// Token: 0x0400D127 RID: 53543
		Slow = 1,
		// Token: 0x0400D128 RID: 53544
		Fast,
		// Token: 0x0400D129 RID: 53545
		Shooting
	}
}
