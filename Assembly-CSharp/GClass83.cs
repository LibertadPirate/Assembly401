using System;
using EFT;

// Token: 0x02000307 RID: 775
public class GClass83 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060017A8 RID: 6056 RVA: 0x00185B92 File Offset: 0x00183D92
	public GClass83(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060017A9 RID: 6057 RVA: 0x00185B9C File Offset: 0x00183D9C
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.WarnData.WarnPlayerRequest != null)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.warnPlayer, "warnPlayer", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "Error", null);
	}

	// Token: 0x060017AA RID: 6058 RVA: 0x00185BD3 File Offset: 0x00183DD3
	public override AICoreActionEndStruct EndSuppressFire()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017AB RID: 6059 RVA: 0x00185BDB File Offset: 0x00183DDB
	public override AICoreActionEndStruct EndSuppressGrenade()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017AC RID: 6060 RVA: 0x00185BE3 File Offset: 0x00183DE3
	public override AICoreActionEndStruct EndRunAndThrowGrenadeFromPlace()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017AD RID: 6061 RVA: 0x00185BEB File Offset: 0x00183DEB
	public override AICoreActionEndStruct EndHoldPosition()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017AE RID: 6062 RVA: 0x00185BF3 File Offset: 0x00183DF3
	public override AICoreActionEndStruct EndGoToPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017AF RID: 6063 RVA: 0x00185BFB File Offset: 0x00183DFB
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017B0 RID: 6064 RVA: 0x00185C03 File Offset: 0x00183E03
	public override AICoreActionEndStruct EndDoorOpenRequest()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017B1 RID: 6065 RVA: 0x00185C0B File Offset: 0x00183E0B
	public override AICoreActionEndStruct EndWarnPlayer()
	{
		if (this.BotOwner_0.WarnData.WarnPlayerRequest != null)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017B2 RID: 6066 RVA: 0x00185C2C File Offset: 0x00183E2C
	public override AICoreActionEndStruct EndFollowMeRequest()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017B3 RID: 6067 RVA: 0x00185C34 File Offset: 0x00183E34
	public override string Name()
	{
		return "ExURequest";
	}

	// Token: 0x060017B4 RID: 6068 RVA: 0x002CBAF4 File Offset: 0x002C9CF4
	public bool method_13()
	{
		if (this.BotOwner_0.BotRequestController.CurRequest == null)
		{
			return false;
		}
		if (this.BotOwner_0.BotRequestController.CurRequest.CanProceed())
		{
			return true;
		}
		if (this.BotOwner_0.BotRequestController.CurRequest.EndIfCantExecute)
		{
			this.BotOwner_0.BotRequestController.CurRequest.Dispose();
		}
		return false;
	}

	// Token: 0x060017B5 RID: 6069 RVA: 0x00185C3B File Offset: 0x00183E3B
	public override bool ShallUseNow()
	{
		return this.method_13() && !this.BotOwner_0.Memory.HaveEnemy;
	}
}
