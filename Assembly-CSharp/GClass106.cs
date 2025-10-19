using System;
using EFT;

// Token: 0x02000328 RID: 808
public class GClass106 : GClass102
{
	// Token: 0x06001901 RID: 6401 RVA: 0x00186AC7 File Offset: 0x00184CC7
	public GClass106(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001902 RID: 6402 RVA: 0x002D1568 File Offset: 0x002CF768
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Memory.IsInCover && !this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hold", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run", null);
	}

	// Token: 0x06001903 RID: 6403 RVA: 0x00186AD1 File Offset: 0x00184CD1
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveGoal;
	}

	// Token: 0x06001904 RID: 6404 RVA: 0x00186AE3 File Offset: 0x00184CE3
	public override string Name()
	{
		return "Kojaniy Target";
	}

	// Token: 0x06001905 RID: 6405 RVA: 0x002D15B8 File Offset: 0x002CF7B8
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHol", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return this.AICoreActionEndStruct_1;
		}
		if ((goalEnemy.IsVisible && goalEnemy.CanShoot) || !this.BotOwner_0.Memory.IsInCover || this.CanSearchEnemy())
		{
			return new AICoreActionEndStruct("enemynull", true);
		}
		if (goalEnemy.IsVisible && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Cover.END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE)
		{
			return new AICoreActionEndStruct("enemy.Visib", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001906 RID: 6406 RVA: 0x00186AEA File Offset: 0x00184CEA
	public override bool ShallAttack()
	{
		return false;
	}
}
