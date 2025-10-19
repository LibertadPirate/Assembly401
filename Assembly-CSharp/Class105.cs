using System;
using EFT;
using UnityEngine;

// Token: 0x0200034E RID: 846
public class Class105 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001AF3 RID: 6899 RVA: 0x00188AA7 File Offset: 0x00186CA7
	public Class105(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001AF4 RID: 6900 RVA: 0x002DB940 File Offset: 0x002D9B40
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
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
		else
		{
			if (this.BotOwner_0.EnemiesController.HavePursuitableEnemy && this.BotOwner_0.PriorityAxeTarget.IsInPossibleRadius() && this.BotOwner_0.PriorityAxeTarget.HavePointToGo)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.axeTarget, "axe", null);
			}
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "beRdy", null);
			}
			this.HoldFor(3f);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "waitaxeman", null);
		}
	}

	// Token: 0x06001AF5 RID: 6901 RVA: 0x002DBA28 File Offset: 0x002D9C28
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && (goalEnemy.IsVisible || goalEnemy.CanShoot))
		{
			this.Bool_2 = false;
			return new AICoreActionEndStruct("Visible", true);
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("CauseTime", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("!InCover", true);
		}
		if (!this.Bool_2 && Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 10f)
		{
			return new AICoreActionEndStruct("time2leave", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001AF6 RID: 6902 RVA: 0x00188AB1 File Offset: 0x00186CB1
	public override bool ShallUseNow()
	{
		this.BotOwner_0.PriorityAxeTarget.FindTarget();
		return this.BotOwner_0.EnemiesController.HavePursuitableEnemy && this.BotOwner_0.PriorityAxeTarget.IsInPossibleRadius();
	}

	// Token: 0x06001AF7 RID: 6903 RVA: 0x00188AE7 File Offset: 0x00186CE7
	public override string Name()
	{
		return "Pursuit";
	}

	// Token: 0x06001AF8 RID: 6904 RVA: 0x002DBAD8 File Offset: 0x002D9CD8
	public override AICoreActionEndStruct EndAxeTarget()
	{
		if (!this.BotOwner_0.EnemiesController.HavePursuitableEnemy)
		{
			return new AICoreActionEndStruct("HavePursuit", true);
		}
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return new AICoreActionEndStruct("FirstAid", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001AF9 RID: 6905 RVA: 0x00188AEE File Offset: 0x00186CEE
	public override AICoreActionEndStruct EndRunToCover()
	{
		return base.EndRunToCover();
	}
}
