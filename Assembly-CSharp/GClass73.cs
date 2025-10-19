using System;
using EFT;

// Token: 0x020002FA RID: 762
public class GClass73 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060016EB RID: 5867 RVA: 0x001853C1 File Offset: 0x001835C1
	public GClass73(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060016EC RID: 5868 RVA: 0x001853CB File Offset: 0x001835CB
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.khorovodChristmasEvent, "because", null);
	}

	// Token: 0x060016ED RID: 5869 RVA: 0x001853DA File Offset: 0x001835DA
	public override void OnActivate()
	{
		base.OnActivate();
	}

	// Token: 0x060016EE RID: 5870 RVA: 0x001853E2 File Offset: 0x001835E2
	public override AICoreActionEndStruct EndKhorovodChristmasEvent()
	{
		if (this.BotOwner_0.BotsController.EventsController.KhorovodEvent.IsActive && !this.BotOwner_0.Memory.HaveEnemy)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016EF RID: 5871 RVA: 0x002C6010 File Offset: 0x002C4210
	public override bool ShallUseNow()
	{
		if (!this.BotOwner_0.BotsController.EventsController.KhorovodEvent.IsActive)
		{
			return false;
		}
		if (this.BotOwner_0.Memory.HaveEnemy)
		{
			return false;
		}
		if (this.BotOwner_0.GameEventsData.KhorovodGameEvent.ChristmasTree == null)
		{
			return false;
		}
		int connectionGroupId = this.BotOwner_0.GameEventsData.KhorovodGameEvent.ChristmasTree.ConnectionGroupId;
		return (connectionGroupId <= 0 || this.BotOwner_0.StartCorePoint.ConnectionGroupId == connectionGroupId) && this.BotOwner_0.GameEventsData.KhorovodGameEvent.ChristmasTree.gameObject.activeInHierarchy && this.BotOwner_0.GameEventsData.KhorovodGameEvent.ChristmasTree.ProcessKhorovodPlace(this.BotOwner_0);
	}

	// Token: 0x060016F0 RID: 5872 RVA: 0x0018541F File Offset: 0x0018361F
	public override string Name()
	{
		return "Khorovod";
	}
}
