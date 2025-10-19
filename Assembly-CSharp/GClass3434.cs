using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.Quests;

// Token: 0x02001AB5 RID: 6837
public class GClass3434 : IRaiseEvents, IRollback
{
	// Token: 0x0600D0BE RID: 53438 RVA: 0x00201619 File Offset: 0x001FF819
	public GClass3434(QuestClass quest, AbstractQuestControllerClass questController, Item[] items, ConditionItem condition, IReadOnlyList<GStruct153> removeResults)
	{
		this.Quest = quest;
		this.QuestController = questController;
		this.IreadOnlyList_0 = removeResults;
		this.Items = items;
		this.Condition = condition;
	}

	// Token: 0x0600D0BF RID: 53439 RVA: 0x00201646 File Offset: 0x001FF846
	public void RollBack()
	{
		this.IreadOnlyList_0.RollBack();
	}

	// Token: 0x0600D0C0 RID: 53440 RVA: 0x00201653 File Offset: 0x001FF853
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600D0C1 RID: 53441 RVA: 0x00201655 File Offset: 0x001FF855
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A1F1 RID: 41457
	public readonly QuestClass Quest;

	// Token: 0x0400A1F2 RID: 41458
	public readonly AbstractQuestControllerClass QuestController;

	// Token: 0x0400A1F3 RID: 41459
	public readonly Item[] Items;

	// Token: 0x0400A1F4 RID: 41460
	public readonly ConditionItem Condition;

	// Token: 0x0400A1F5 RID: 41461
	[NonSerialized]
	public IReadOnlyList<GStruct153> IreadOnlyList_0;
}
