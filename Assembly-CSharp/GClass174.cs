using System;
using EFT;

// Token: 0x0200035A RID: 858
public class GClass174 : BaseLogicLayerAbstractClass
{
	// Token: 0x06001BA2 RID: 7074 RVA: 0x001892B8 File Offset: 0x001874B8
	public GClass174(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001BA3 RID: 7075 RVA: 0x001892C2 File Offset: 0x001874C2
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.standBy, "one reason", null);
	}

	// Token: 0x06001BA4 RID: 7076 RVA: 0x001892D1 File Offset: 0x001874D1
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.StandBy.StandByType != BotStandByType.none && this.BotOwner_0.StandBy.StandByType != BotStandByType.active;
	}

	// Token: 0x06001BA5 RID: 7077 RVA: 0x001892FD File Offset: 0x001874FD
	public override string Name()
	{
		return "StandBy";
	}

	// Token: 0x06001BA6 RID: 7078 RVA: 0x00189304 File Offset: 0x00187504
	public override AICoreActionEndStruct EndStandBy()
	{
		return this.AICoreActionEndStruct_1;
	}
}
