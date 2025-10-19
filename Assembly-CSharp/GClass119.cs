using System;
using EFT;

// Token: 0x02000338 RID: 824
public class GClass119 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060019C0 RID: 6592 RVA: 0x001875B7 File Offset: 0x001857B7
	public GClass119(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060019C1 RID: 6593 RVA: 0x002D52B8 File Offset: 0x002D34B8
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run", null);
		}
		if (this.BotOwner_0.BotLay.CanProne)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.lay, "inCov", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "inCov", null);
	}

	// Token: 0x060019C2 RID: 6594 RVA: 0x001875C1 File Offset: 0x001857C1
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveGoal;
	}

	// Token: 0x060019C3 RID: 6595 RVA: 0x001875D3 File Offset: 0x001857D3
	public override string Name()
	{
		return "MarksmanTarget";
	}

	// Token: 0x060019C4 RID: 6596 RVA: 0x001875DA File Offset: 0x001857DA
	public override AICoreActionEndStruct EndRunToCover()
	{
		return base.EndRunToCover();
	}

	// Token: 0x060019C5 RID: 6597 RVA: 0x001875E2 File Offset: 0x001857E2
	public override AICoreActionEndStruct EndLayNode()
	{
		if (base.method_12(5f))
		{
			return new AICoreActionEndStruct("getHitLay", true);
		}
		return this.AICoreActionEndStruct_1;
	}
}
