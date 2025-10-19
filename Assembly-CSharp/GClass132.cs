using System;
using EFT;

// Token: 0x02000345 RID: 837
public class GClass132 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001A4D RID: 6733 RVA: 0x00187EBA File Offset: 0x001860BA
	public GClass132(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001A4E RID: 6734 RVA: 0x002D7FB4 File Offset: 0x002D61B4
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.DeadBodyWork.ShallUse)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.deadBody, "Dead Body", null);
		}
		if (this.BotOwner_0.PlanDropItem.WantDropItem())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.botDropItem, "Drop Item", null);
		}
		if (this.BotOwner_0.ItemTaker.HaveItemToTake())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.botTakeItem, "Take Item", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "Stub logic", null);
	}

	// Token: 0x06001A4F RID: 6735 RVA: 0x002D8030 File Offset: 0x002D6230
	public override bool ShallUseNow()
	{
		this.BotOwner_0.DeadBodyWork.UpdateCheck();
		this.BotOwner_0.ItemTaker.RefreshClosestItems();
		return this.BotOwner_0.DeadBodyWork.ShallUse || this.BotOwner_0.ItemTaker.HaveItemToTake() || this.BotOwner_0.PlanDropItem.WantDropItem();
	}

	// Token: 0x06001A50 RID: 6736 RVA: 0x00187EC4 File Offset: 0x001860C4
	public override string Name()
	{
		return "Utility peace";
	}

	// Token: 0x06001A51 RID: 6737 RVA: 0x00187ECB File Offset: 0x001860CB
	public override AICoreActionEndStruct EndSearch()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A52 RID: 6738 RVA: 0x00187ED3 File Offset: 0x001860D3
	public override AICoreActionEndStruct EndDeadBody()
	{
		if (this.BotOwner_0.DeadBodyWork.ShallUse)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A53 RID: 6739 RVA: 0x00187EF4 File Offset: 0x001860F4
	public override AICoreActionEndStruct EndTakeItem()
	{
		if (this.BotOwner_0.ItemTaker.HaveItemToTake())
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A54 RID: 6740 RVA: 0x00187F15 File Offset: 0x00186115
	public override AICoreActionEndStruct EndDropItem()
	{
		if (this.BotOwner_0.PlanDropItem.WantDropItem())
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}
}
