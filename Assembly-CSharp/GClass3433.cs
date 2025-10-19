using System;
using EFT.InventoryLogic;
using EFT.Quests;

// Token: 0x02001AB3 RID: 6835
public class GClass3433 : IRaiseEvents, IRollback
{
	// Token: 0x0600D0B6 RID: 53430 RVA: 0x002015C2 File Offset: 0x001FF7C2
	public GClass3433(QuestClass quest, AbstractQuestControllerClass questController)
	{
		this.Quest = quest;
		this.QuestController = questController;
	}

	// Token: 0x0600D0B7 RID: 53431 RVA: 0x002015D8 File Offset: 0x001FF7D8
	public void RollBack()
	{
		this.Quest.SetStatus(EQuestStatus.AvailableForStart, false, false);
	}

	// Token: 0x0600D0B8 RID: 53432 RVA: 0x002015E8 File Offset: 0x001FF7E8
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600D0B9 RID: 53433 RVA: 0x002015EA File Offset: 0x001FF7EA
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A1EA RID: 41450
	public readonly QuestClass Quest;

	// Token: 0x0400A1EB RID: 41451
	public readonly AbstractQuestControllerClass QuestController;
}
