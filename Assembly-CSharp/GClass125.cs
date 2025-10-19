using System;
using EFT;
using UnityEngine;

// Token: 0x0200033C RID: 828
public abstract class GClass125 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060019DF RID: 6623 RVA: 0x00187860 File Offset: 0x00185A60
	public GClass125(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060019E0 RID: 6624 RVA: 0x002D5558 File Offset: 0x002D3758
	public void method_13()
	{
		if (this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + GClass856.Random(15f, 60f);
			this.BotOwner_0.BotTalk.Say(EPhraseTrigger.Provocation, true, null);
		}
	}

	// Token: 0x060019E1 RID: 6625 RVA: 0x002D55AC File Offset: 0x002D37AC
	public void method_14()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return;
		}
		if (goalEnemy.Person.Profile.KarmaValue < 0.5f)
		{
			this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.LowKarmaAttack, true);
		}
	}

	// Token: 0x060019E2 RID: 6626 RVA: 0x002D55F8 File Offset: 0x002D37F8
	public bool method_15()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return Time.time - this.BotOwner_0.Memory.UnderFireTime < 5f && !this.BotOwner_0.Memory.IsInCover && goalEnemy.IsVisible && goalEnemy.CanShoot;
	}

	// Token: 0x060019E3 RID: 6627 RVA: 0x0018786A File Offset: 0x00185A6A
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060019E4 RID: 6628 RVA: 0x002D565C File Offset: 0x002D385C
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.method_15())
		{
			return new AICoreActionEndStruct("underFire", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		if (!this.BotOwner_0.CanSprintPlayer)
		{
			return new AICoreActionEndStruct("CanSprintPl", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return new AICoreActionEndStruct("IsSpotted", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x040011F0 RID: 4592
	public const float LOW_KARMA = 0.5f;

	// Token: 0x040011F1 RID: 4593
	[NonSerialized]
	public float Float_3;
}
