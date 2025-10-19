using System;
using EFT;

// Token: 0x02000366 RID: 870
public class GClass166 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001C82 RID: 7298 RVA: 0x00189C55 File Offset: 0x00187E55
	public GClass166(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001C83 RID: 7299 RVA: 0x00189C5F File Offset: 0x00187E5F
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.warnPlayer, "WPD", null);
	}

	// Token: 0x06001C84 RID: 7300 RVA: 0x00189C6D File Offset: 0x00187E6D
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.WarnData.WarnPlayerRequest != null;
	}

	// Token: 0x06001C85 RID: 7301 RVA: 0x00189C82 File Offset: 0x00187E82
	public override AICoreActionEndStruct EndWarnPlayer()
	{
		if (!this.BotOwner_0.WarnData.WarnPlayerRequest.CanProceed())
		{
			this.BotOwner_0.WarnData.StopWarn();
			return this.AICoreActionEndStruct;
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001C86 RID: 7302 RVA: 0x00189CB8 File Offset: 0x00187EB8
	public override string Name()
	{
		return "Warn";
	}
}
