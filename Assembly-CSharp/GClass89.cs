using System;
using EFT;

// Token: 0x0200030D RID: 781
public class GClass89 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001801 RID: 6145 RVA: 0x00186030 File Offset: 0x00184230
	public GClass89(BotOwner bot, int priority) : base(bot, priority)
	{
		this.BotOwner_0.GiftData.CalcGiftsOnStart();
	}

	// Token: 0x06001802 RID: 6146 RVA: 0x002CD6A8 File Offset: 0x002CB8A8
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.ItemTaker.HaveItemToTake())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.botTakeItem, "Take Item", null);
		}
		this.BotOwner_0.Gesture.TryGestus(EInteraction.ComeWithMeGesture, false);
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.doGiftChristmasEvent, "DoGift", null);
	}

	// Token: 0x06001803 RID: 6147 RVA: 0x002CD6F4 File Offset: 0x002CB8F4
	public override bool ShallUseNow()
	{
		this.BotOwner_0.GiftData.UpdateGiftTarget();
		return !this.BotOwner_0.Memory.HaveEnemy && (this.BotOwner_0.GiftData.HaveUngiftedPlayerNear() || this.BotOwner_0.ItemTaker.HaveItemToTake());
	}

	// Token: 0x06001804 RID: 6148 RVA: 0x0018604A File Offset: 0x0018424A
	public override AICoreActionEndStruct EndDoGiftChristmasEvent()
	{
		if (this.BotOwner_0.GiftData.HaveUngiftedPlayerNear() && !this.BotOwner_0.ItemTaker.HaveItemToTake())
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001805 RID: 6149 RVA: 0x0018607D File Offset: 0x0018427D
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001806 RID: 6150 RVA: 0x00186085 File Offset: 0x00184285
	public override AICoreActionEndStruct EndSimplePatrol()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001807 RID: 6151 RVA: 0x0018608D File Offset: 0x0018428D
	public override AICoreActionEndStruct EndHoldPosition()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001808 RID: 6152 RVA: 0x00186095 File Offset: 0x00184295
	public override string Name()
	{
		return "Gifter";
	}
}
