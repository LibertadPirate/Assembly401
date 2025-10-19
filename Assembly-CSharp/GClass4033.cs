using System;
using System.Linq;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;

// Token: 0x02002199 RID: 8601
public class GClass4033 : GClass4030<QuestClass>
{
	// Token: 0x06010B42 RID: 68418 RVA: 0x0022DAF7 File Offset: 0x0022BCF7
	public GClass4033(Profile profile, InventoryController inventoryController, QuestBookClass questBook, IBackEndSession session) : base(profile, inventoryController, questBook, session)
	{
	}

	// Token: 0x06010B43 RID: 68419 RVA: 0x006391EC File Offset: 0x006373EC
	public override void InvokeConditionsConnector(QuestClass conditional, EQuestStatus status, Condition condition)
	{
		ConditionQuestTime conditionQuestTime = condition as ConditionQuestTime;
		if (conditionQuestTime != null)
		{
			base.method_22(conditional, status, conditionQuestTime);
			return;
		}
		base.InvokeConditionsConnector(conditional, status, condition);
	}

	// Token: 0x06010B44 RID: 68420 RVA: 0x0022DB04 File Offset: 0x0022BD04
	public override int GetItemsForConditionCount(Inventory inventory, ConditionFindItem condition)
	{
		if (!GClass3130.IsCurrencyId(condition.target.First<string>()))
		{
			return base.GetItemsForConditionCount(inventory, condition);
		}
		return GClass3373.GetMoneySums(inventory.GetPlayerItems(EPlayerItems.NonQuestItems))[ECurrencyType.RUB];
	}

	// Token: 0x06010B45 RID: 68421 RVA: 0x0022DB39 File Offset: 0x0022BD39
	public override int GetFindItemConditionCount(QuestClass quest, ConditionFindItem condition)
	{
		if (quest.PlayerSide.CheckSide(this.Profile_0.Side))
		{
			return base.GetFindItemConditionCount(quest, condition);
		}
		return 0;
	}
}
