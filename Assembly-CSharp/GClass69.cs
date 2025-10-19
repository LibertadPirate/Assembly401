using System;
using EFT;

// Token: 0x020002F4 RID: 756
public class GClass69 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060016BA RID: 5818 RVA: 0x00185055 File Offset: 0x00183255
	public GClass69(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060016BB RID: 5819 RVA: 0x0018505F File Offset: 0x0018325F
	public override string Name()
	{
		return "BaseBTR";
	}

	// Token: 0x060016BC RID: 5820 RVA: 0x00185066 File Offset: 0x00183266
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x060016BD RID: 5821 RVA: 0x002C5BD0 File Offset: 0x002C3DD0
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.IsVisible)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "ShootEnemy", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "NoEnemy", null);
	}

	// Token: 0x060016BE RID: 5822 RVA: 0x002C5C14 File Offset: 0x002C3E14
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.IsVisible)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("NoEnemy", true);
	}

	// Token: 0x060016BF RID: 5823 RVA: 0x002C5C50 File Offset: 0x002C3E50
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("HaveEnemy", true);
		}
		return this.AICoreActionEndStruct_1;
	}
}
