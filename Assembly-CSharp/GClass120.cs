using System;
using EFT;

// Token: 0x02000339 RID: 825
public class GClass120 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060019C6 RID: 6598 RVA: 0x00187603 File Offset: 0x00185803
	public GClass120(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060019C7 RID: 6599 RVA: 0x0018760D File Offset: 0x0018580D
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.DangerPointsData.IsPanic)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.panicSitting, "panicSittin", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "HoldOrCover", null);
	}

	// Token: 0x060019C8 RID: 6600 RVA: 0x00187645 File Offset: 0x00185845
	public override string Name()
	{
		return "Panic";
	}

	// Token: 0x060019C9 RID: 6601 RVA: 0x0018764C File Offset: 0x0018584C
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.DangerPointsData.IsPanic;
	}

	// Token: 0x060019CA RID: 6602 RVA: 0x0018765E File Offset: 0x0018585E
	public override AICoreActionEndStruct EndRunAwayGrenade()
	{
		if (!this.BotOwner_0.DangerPointsData.IsPanic)
		{
			return new AICoreActionEndStruct("IsPanic", true);
		}
		return this.AICoreActionEndStruct_1;
	}
}
