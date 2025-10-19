using System;
using EFT;

// Token: 0x020002DE RID: 734
public class GClass42 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001595 RID: 5525 RVA: 0x002BFE60 File Offset: 0x002BE060
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "shoot", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToEnemy, "toEnemy", null);
	}

	// Token: 0x06001596 RID: 5526 RVA: 0x002BFEA8 File Offset: 0x002BE0A8
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.AssaultBuildingData.IsActive && this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.Memory.GoalEnemy.Person.AIData.EnvironmentId > 0;
	}

	// Token: 0x06001597 RID: 5527 RVA: 0x002BFF04 File Offset: 0x002BE104
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("canSht", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001598 RID: 5528 RVA: 0x001843E2 File Offset: 0x001825E2
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.Memory.HaveEnemy)
		{
			return this.AICoreActionEndStruct;
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001599 RID: 5529 RVA: 0x00184403 File Offset: 0x00182603
	public override AICoreActionEndStruct EndRunToCover()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600159A RID: 5530 RVA: 0x0018440B File Offset: 0x0018260B
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600159B RID: 5531 RVA: 0x002BFF44 File Offset: 0x002BE144
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("cantShoot", true);
	}

	// Token: 0x0600159C RID: 5532 RVA: 0x00184413 File Offset: 0x00182613
	public override string Name()
	{
		return "Assault Building";
	}

	// Token: 0x0600159D RID: 5533 RVA: 0x0018441A File Offset: 0x0018261A
	public GClass42(BotOwner bot, int priority) : base(bot, priority)
	{
	}
}
