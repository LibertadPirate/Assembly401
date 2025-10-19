using System;
using EFT;
using UnityEngine;

// Token: 0x020002F2 RID: 754
public class GClass60 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001694 RID: 5780 RVA: 0x00184EED File Offset: 0x001830ED
	public GClass60(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001695 RID: 5781 RVA: 0x00184EF7 File Offset: 0x001830F7
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "basiclogic", null);
	}

	// Token: 0x06001696 RID: 5782 RVA: 0x002C457C File Offset: 0x002C277C
	public virtual bool CanUse()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null)
		{
			if (this.BotOwner_0.Boss.Followers.Count == 0)
			{
				return false;
			}
			if (goalEnemy.Person.Side == EPlayerSide.Savage && !this.BotOwner_0.Memory.IsUnderFire && (this.BotOwner_0.Memory.LastDamageData == null || Time.time - this.BotOwner_0.Memory.LastDamageData.TimeDamage >= this.BotOwner_0.Settings.FileSettings.Boss.WAIT_NO_ATTACK_SAVAGE) && Time.time - goalEnemy.AddTime < this.BotOwner_0.Settings.FileSettings.Boss.WAIT_NO_ATTACK_SAVAGE)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001697 RID: 5783 RVA: 0x00184F0F File Offset: 0x0018310F
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001698 RID: 5784 RVA: 0x002C4658 File Offset: 0x002C2858
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.IsVisible && goalEnemy.Distance < 10f)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			return new AICoreActionEndStruct("CLOSEANDVIS", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001699 RID: 5785 RVA: 0x00184F35 File Offset: 0x00183135
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && this.CanUse();
	}

	// Token: 0x0600169A RID: 5786 RVA: 0x00184F51 File Offset: 0x00183151
	public override string Name()
	{
		return "Bully Layer";
	}
}
