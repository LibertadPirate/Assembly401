using System;
using EFT.InventoryLogic;

// Token: 0x02001A9F RID: 6815
public class GClass3417 : GInterface433, IExecute, IRollback, IRaiseEvents, GInterface429, GInterface424
{
	// Token: 0x17002381 RID: 9089
	// (get) Token: 0x0600D05A RID: 53338 RVA: 0x00200EB6 File Offset: 0x001FF0B6
	public ItemAddress From
	{
		get
		{
			return this.Gclass3410_0.From;
		}
	}

	// Token: 0x17002382 RID: 9090
	// (get) Token: 0x0600D05B RID: 53339 RVA: 0x00200EC3 File Offset: 0x001FF0C3
	public Item Item
	{
		get
		{
			return this.Item;
		}
	}

	// Token: 0x17002383 RID: 9091
	// (get) Token: 0x0600D05C RID: 53340 RVA: 0x00200ECB File Offset: 0x001FF0CB
	public Item TargetItem
	{
		get
		{
			return this.TargetItem;
		}
	}

	// Token: 0x17002384 RID: 9092
	// (get) Token: 0x0600D05D RID: 53341 RVA: 0x00200ED3 File Offset: 0x001FF0D3
	public Item ResultItem
	{
		get
		{
			return this.TargetItem;
		}
	}

	// Token: 0x0600D05E RID: 53342 RVA: 0x00200EDB File Offset: 0x001FF0DB
	public GClass3417(Item item, Item targetItem, TraderControllerClass itemController, GClass3425 transferResult, GClass3410 removeResult)
	{
		this.Item = item;
		this.TargetItem = targetItem;
		this.Gclass3425_0 = transferResult;
		this.Gclass3410_0 = removeResult;
		this.TraderControllerClass = itemController;
	}

	// Token: 0x0600D05F RID: 53343 RVA: 0x00200F08 File Offset: 0x001FF108
	public GStruct153 Execute()
	{
		return InteractionsHandlerClass.Merge(this.Item, this.TargetItem, this.TraderControllerClass, false);
	}

	// Token: 0x0600D060 RID: 53344 RVA: 0x00200F27 File Offset: 0x001FF127
	public void RollBack()
	{
		this.Gclass3425_0.RollBack();
		this.Gclass3410_0.RollBack();
	}

	// Token: 0x0600D061 RID: 53345 RVA: 0x00200F3F File Offset: 0x001FF13F
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		this.Gclass3410_0.RaiseEvents(controller, status);
		this.TargetItem.Parent.RaiseRemoveEvent(this.TargetItem, (status == CommandStatus.Begin) ? CommandStatus.Begin : CommandStatus.Failed, controller);
		if (status == CommandStatus.Succeed)
		{
			this.TargetItem.RaiseRefreshEvent(false, true);
		}
	}

	// Token: 0x0600D062 RID: 53346 RVA: 0x0056972C File Offset: 0x0056792C
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.Item.CheckAction(null).Succeeded && this.TargetItem.CheckAction(null).Succeeded;
	}

	// Token: 0x0400A1B3 RID: 41395
	public readonly Item Item;

	// Token: 0x0400A1B4 RID: 41396
	public readonly Item TargetItem;

	// Token: 0x0400A1B5 RID: 41397
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;

	// Token: 0x0400A1B6 RID: 41398
	[NonSerialized]
	public GClass3410 Gclass3410_0;

	// Token: 0x0400A1B7 RID: 41399
	[NonSerialized]
	public GClass3425 Gclass3425_0;
}
