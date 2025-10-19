using System;
using EFT;

// Token: 0x020002F5 RID: 757
public class GClass70 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060016C0 RID: 5824 RVA: 0x00185069 File Offset: 0x00183269
	public GClass70(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060016C1 RID: 5825 RVA: 0x00185073 File Offset: 0x00183273
	public override string Name()
	{
		return "SuppressBTR";
	}

	// Token: 0x060016C2 RID: 5826 RVA: 0x0018507A File Offset: 0x0018327A
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x060016C3 RID: 5827 RVA: 0x0018507D File Offset: 0x0018327D
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressFire, "SuppressEnemy", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "NoEnemy", null);
	}

	// Token: 0x060016C4 RID: 5828 RVA: 0x002C5C8C File Offset: 0x002C3E8C
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.IsVisible)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("NoEnemy", true);
	}

	// Token: 0x060016C5 RID: 5829 RVA: 0x001850AB File Offset: 0x001832AB
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("HaveEnemy", true);
	}
}
