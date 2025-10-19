using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x02001ABD RID: 6845
public class GClass3442 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x17002396 RID: 9110
	// (get) Token: 0x0600D0E5 RID: 53477 RVA: 0x00201997 File Offset: 0x001FFB97
	public IEnumerable<GClass3415> SortResults
	{
		get
		{
			return this.Ienumerable_1;
		}
	}

	// Token: 0x0600D0E6 RID: 53478 RVA: 0x0020199F File Offset: 0x001FFB9F
	public GClass3442(CompoundItem sortedItem, IEnumerable<GClass3413> removeResults, IEnumerable<GClass3415> addResults, InventoryController inventoryController)
	{
		this.CompoundItem_0 = sortedItem;
		this.Ienumerable_0 = removeResults;
		this.Ienumerable_1 = addResults;
		this.InventoryController_0 = inventoryController;
	}

	// Token: 0x0600D0E7 RID: 53479 RVA: 0x002019C4 File Offset: 0x001FFBC4
	public GStruct153 Execute()
	{
		return InteractionsHandlerClass.Sort(this.CompoundItem_0, this.InventoryController_0, false);
	}

	// Token: 0x0600D0E8 RID: 53480 RVA: 0x002019DD File Offset: 0x001FFBDD
	public void RollBack()
	{
		this.Ienumerable_1.RollBack<GClass3415>();
		this.Ienumerable_0.RollBack<GClass3413>();
	}

	// Token: 0x0600D0E9 RID: 53481 RVA: 0x0056A0DC File Offset: 0x005682DC
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		if (status != CommandStatus.Succeed)
		{
			return;
		}
		foreach (GClass3413 gclass in this.Ienumerable_0)
		{
			gclass.RaiseEvents(controller, CommandStatus.Begin);
			gclass.RaiseEvents(controller, CommandStatus.Succeed);
		}
		foreach (GClass3415 gclass2 in this.Ienumerable_1)
		{
			gclass2.RaiseEvents(controller, CommandStatus.Begin);
			gclass2.RaiseEvents(controller, CommandStatus.Succeed);
		}
	}

	// Token: 0x0600D0EA RID: 53482 RVA: 0x002019F5 File Offset: 0x001FFBF5
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.InventoryController_0.IsAllowedToSort(this.CompoundItem_0);
	}

	// Token: 0x0400A210 RID: 41488
	[NonSerialized]
	public CompoundItem CompoundItem_0;

	// Token: 0x0400A211 RID: 41489
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x0400A212 RID: 41490
	[NonSerialized]
	public IEnumerable<GClass3413> Ienumerable_0;

	// Token: 0x0400A213 RID: 41491
	[NonSerialized]
	public IEnumerable<GClass3415> Ienumerable_1;
}
