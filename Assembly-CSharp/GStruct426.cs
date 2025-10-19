using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.Quests;

// Token: 0x02001AB4 RID: 6836
public readonly struct GStruct426<T> : IRaiseEvents, IRollback where T : AbstractQuestClass<T>
{
	// Token: 0x0600D0BA RID: 53434 RVA: 0x002015ED File Offset: 0x001FF7ED
	public GStruct426(T conditional, GClass3999<T> conditionalController, TraderControllerClass itemController, IReadOnlyList<GClass3411> rewards, int totalCloneCount)
	{
		this.Conditional = conditional;
		this.ConditionalController = conditionalController;
		this.TraderControllerClass = itemController;
		this.Rewards = rewards;
		this.Int_0 = totalCloneCount;
	}

	// Token: 0x0600D0BB RID: 53435 RVA: 0x0056A018 File Offset: 0x00568218
	public void RollBack()
	{
		this.Rewards.RollBack<GClass3411>();
		this.Conditional.SetStatus(EQuestStatus.AvailableForFinish, false, false);
		IIdGenerator traderControllerClass = this.TraderControllerClass;
		for (int i = 0; i < this.Int_0; i++)
		{
			traderControllerClass.RollBack();
		}
	}

	// Token: 0x0600D0BC RID: 53436 RVA: 0x00201614 File Offset: 0x001FF814
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600D0BD RID: 53437 RVA: 0x00201616 File Offset: 0x001FF816
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A1EC RID: 41452
	public readonly T Conditional;

	// Token: 0x0400A1ED RID: 41453
	public readonly GClass3999<T> ConditionalController;

	// Token: 0x0400A1EE RID: 41454
	public readonly IReadOnlyList<GClass3411> Rewards;

	// Token: 0x0400A1EF RID: 41455
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;

	// Token: 0x0400A1F0 RID: 41456
	[NonSerialized]
	public int Int_0;
}
