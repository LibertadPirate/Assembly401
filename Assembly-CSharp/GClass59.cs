using System;
using EFT;

// Token: 0x020002ED RID: 749
public class GClass59 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001672 RID: 5746 RVA: 0x00184DB5 File Offset: 0x00182FB5
	public GClass59(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001673 RID: 5747 RVA: 0x002C3B28 File Offset: 0x002C1D28
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Memory.IsInCover && !this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hold", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run", null);
	}

	// Token: 0x06001674 RID: 5748 RVA: 0x00184DBF File Offset: 0x00182FBF
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveGoal;
	}

	// Token: 0x06001675 RID: 5749 RVA: 0x00184DD1 File Offset: 0x00182FD1
	public override string Name()
	{
		return "Boar sn tg";
	}

	// Token: 0x06001676 RID: 5750 RVA: 0x002C3B78 File Offset: 0x002C1D78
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
}
