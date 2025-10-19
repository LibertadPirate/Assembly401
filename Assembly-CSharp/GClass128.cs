using System;
using EFT;
using UnityEngine;

// Token: 0x02000344 RID: 836
public class GClass128 : GClass125
{
	// Token: 0x06001A3F RID: 6719 RVA: 0x002D7BB4 File Offset: 0x002D5DB4
	public GClass128(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Gclass453_0 = new GClass453<GClass442>(bot);
		this.Gclass459_0 = new GClass459(bot);
		this.Gclass453_0.FindBoss(null);
	}

	// Token: 0x06001A40 RID: 6720 RVA: 0x00187E83 File Offset: 0x00186083
	public override void OnActivate()
	{
		base.OnActivate();
	}

	// Token: 0x06001A41 RID: 6721 RVA: 0x002D7C1C File Offset: 0x002D5E1C
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (goalEnemy.Distance < this.Float_6)
			{
				if (this.Float_9 < Time.time)
				{
					BotLogicDecision botLogicDecision = this.Gclass459_0.DoMeleeAssault();
					if (botLogicDecision == BotLogicDecision.oneMeleeAttack)
					{
						this.BotOwner_0.Mover.Stop();
						this.BotOwner_0.BotTalk.Say(EPhraseTrigger.Greetings, true, null);
						this.Float_8 = Time.time;
						this.Float_9 = Time.time + 150f;
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(botLogicDecision, "cls", null);
					}
					this.BotOwner_0.BotTalk.Say(EPhraseTrigger.Greetings, true, null);
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(botLogicDecision, "cls", null);
				}
				else if (goalEnemy.IsVisible && goalEnemy.CanShoot)
				{
					base.method_14();
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "h6", null);
				}
			}
			this.Float_7 = Time.time;
			this.method_16();
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "fr", null);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "first aid", null);
		}
		if (base.method_12(20f))
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "goforheal", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal now", null);
	}

	// Token: 0x06001A42 RID: 6722 RVA: 0x002D7D8C File Offset: 0x002D5F8C
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemynull", true);
		}
		if (!goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("!S", true);
		}
		if (!goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("!V", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A43 RID: 6723 RVA: 0x002D7DE8 File Offset: 0x002D5FE8
	public void method_16()
	{
		float num = Time.time - this.BotOwner_0.Memory.GoalEnemy.LastChangeVisionTime;
		if (this.BotOwner_0.Memory.GoalEnemy.IsVisible && num > 45f)
		{
			return;
		}
		if (Time.time - this.BotOwner_0.Memory.LastTimeHit > 30f && this.Float_9 < Time.time)
		{
			this.BotOwner_0.Memory.GoalEnemy.SetCanShoot(false);
		}
	}

	// Token: 0x06001A44 RID: 6724 RVA: 0x002D7E74 File Offset: 0x002D6074
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		this.method_16();
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		float num = Time.time - this.Float_7;
		if (goalEnemy.Distance < this.Float_6 && num > 1f)
		{
			return new AICoreActionEndStruct("cls2trg", true);
		}
		return base.EndGoToEnemy();
	}

	// Token: 0x06001A45 RID: 6725 RVA: 0x00187E8B File Offset: 0x0018608B
	public override AICoreActionEndStruct EndHoldPosition()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A46 RID: 6726 RVA: 0x00187E93 File Offset: 0x00186093
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A47 RID: 6727 RVA: 0x00187E9B File Offset: 0x0018609B
	public override AICoreActionEndStruct EndShootFromCover()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A48 RID: 6728 RVA: 0x00187EA3 File Offset: 0x001860A3
	public override AICoreActionEndStruct EndRunToCover()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A49 RID: 6729 RVA: 0x00187EAB File Offset: 0x001860AB
	public override AICoreActionEndStruct EndGoToPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A4A RID: 6730 RVA: 0x002D7ECC File Offset: 0x002D60CC
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		if (Time.time - this.Float_8 > 15f)
		{
			this.Float_9 = Time.time + 150f;
			return new AICoreActionEndStruct("tooLong", true);
		}
		AICoreActionEndStruct aicoreActionEndStruct = this.Gclass459_0.EndOneMeleeAttack();
		if (aicoreActionEndStruct.Value)
		{
			this.Float_9 = Time.time + 150f;
		}
		return aicoreActionEndStruct;
	}

	// Token: 0x06001A4B RID: 6731 RVA: 0x002D7F30 File Offset: 0x002D6130
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && Time.time - this.BotOwner_0.Memory.LastTimeHit >= 40f && this.BotOwner_0.WeaponManager.Melee.HaveMelee && (this.Gclass453_0 != null && this.Gclass453_0.HaveLogic()) && this.Gclass453_0.BossLogic.PartisanEnemyType == EBossPartisanEnemyType.ZeroSavage;
	}

	// Token: 0x06001A4C RID: 6732 RVA: 0x00187EB3 File Offset: 0x001860B3
	public override string Name()
	{
		return "PrtZrSvg";
	}

	// Token: 0x0400122E RID: 4654
	[NonSerialized]
	public GClass453<GClass442> Gclass453_0;

	// Token: 0x0400122F RID: 4655
	[NonSerialized]
	public GClass25 Gclass25_0;

	// Token: 0x04001230 RID: 4656
	[NonSerialized]
	public AIMinePoint AiminePoint_0;

	// Token: 0x04001231 RID: 4657
	[NonSerialized]
	public const float Float_4 = 150f;

	// Token: 0x04001232 RID: 4658
	[NonSerialized]
	public const float Float_5 = 45f;

	// Token: 0x04001233 RID: 4659
	[NonSerialized]
	public float Float_6 = 10f;

	// Token: 0x04001234 RID: 4660
	[NonSerialized]
	public float Float_7 = -90f;

	// Token: 0x04001235 RID: 4661
	[NonSerialized]
	public float Float_8 = -90f;

	// Token: 0x04001236 RID: 4662
	[NonSerialized]
	public float Float_9 = -90f;

	// Token: 0x04001237 RID: 4663
	[NonSerialized]
	public GClass459 Gclass459_0;

	// Token: 0x04001238 RID: 4664
	[NonSerialized]
	public bool Bool_4;
}
