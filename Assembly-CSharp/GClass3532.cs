using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x02001B1D RID: 6941
public class GClass3532 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D2D5 RID: 53973 RVA: 0x002034D1 File Offset: 0x002016D1
	public GClass3532(BackendConfigSettingsClass.ServiceData serviceData, string subServiceId, AbstractQuestControllerClass questController, InventoryController inventoryController, IReadOnlyList<IRaiseEvents> operationResults)
	{
		this.ServiceData = serviceData;
		this.SubServiceId = subServiceId;
		this.QuestController = questController;
		this.InventoryController = inventoryController;
		this.IreadOnlyList_0 = operationResults;
	}

	// Token: 0x0600D2D6 RID: 53974 RVA: 0x002034FE File Offset: 0x002016FE
	public void RollBack()
	{
		this.IreadOnlyList_0.RollBack<IRaiseEvents>();
	}

	// Token: 0x0600D2D7 RID: 53975 RVA: 0x0020350B File Offset: 0x0020170B
	public GStruct153 Execute()
	{
		return InteractionsHandlerClass.PurchaseTraderService(this.ServiceData, this.SubServiceId, this.QuestController, this.InventoryController, false);
	}

	// Token: 0x0600D2D8 RID: 53976 RVA: 0x00203530 File Offset: 0x00201730
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600D2D9 RID: 53977 RVA: 0x00203532 File Offset: 0x00201732
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A307 RID: 41735
	public readonly BackendConfigSettingsClass.ServiceData ServiceData;

	// Token: 0x0400A308 RID: 41736
	public readonly string SubServiceId;

	// Token: 0x0400A309 RID: 41737
	public readonly AbstractQuestControllerClass QuestController;

	// Token: 0x0400A30A RID: 41738
	public readonly InventoryController InventoryController;

	// Token: 0x0400A30B RID: 41739
	[NonSerialized]
	public IReadOnlyList<IRaiseEvents> IreadOnlyList_0;
}
