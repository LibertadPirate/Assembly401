using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001AAB RID: 6827
public class GClass3425 : GInterface429, GInterface424, IRaiseEvents, IRollback, GInterface433, IExecute
{
	// Token: 0x1700238D RID: 9101
	// (get) Token: 0x0600D082 RID: 53378 RVA: 0x0020117C File Offset: 0x001FF37C
	public ItemAddress From { get; }

	// Token: 0x1700238E RID: 9102
	// (get) Token: 0x0600D083 RID: 53379 RVA: 0x00201184 File Offset: 0x001FF384
	public Item Item
	{
		get
		{
			return this.Item;
		}
	}

	// Token: 0x1700238F RID: 9103
	// (get) Token: 0x0600D084 RID: 53380 RVA: 0x0020118C File Offset: 0x001FF38C
	public Item TargetItem
	{
		get
		{
			return this.TargetItem;
		}
	}

	// Token: 0x17002390 RID: 9104
	// (get) Token: 0x0600D085 RID: 53381 RVA: 0x00201194 File Offset: 0x001FF394
	public Item ResultItem
	{
		get
		{
			return this.TargetItem;
		}
	}

	// Token: 0x0600D086 RID: 53382 RVA: 0x0020119C File Offset: 0x001FF39C
	public GClass3425(Item item, int count, Item targetItem, IDestroyResult destroyResult, TraderControllerClass itemController)
	{
		this.Item = item;
		this.From = this.Item.CurrentAddress;
		this.Count = count;
		this.TargetItem = targetItem;
		this.IDestroyResult = destroyResult;
		this.TraderControllerClass = itemController;
	}

	// Token: 0x0600D087 RID: 53383 RVA: 0x002011DA File Offset: 0x001FF3DA
	public GStruct153 Execute()
	{
		return InteractionsHandlerClass.TransferExact(this.Item, this.Count, this.TargetItem, this.TraderControllerClass, false);
	}

	// Token: 0x0600D088 RID: 53384 RVA: 0x002011FF File Offset: 0x001FF3FF
	public GStruct154<GClass3425> ExecuteWithNewCount(int count, bool simulate)
	{
		return InteractionsHandlerClass.TransferExact(this.Item, count, this.TargetItem, this.TraderControllerClass, simulate);
	}

	// Token: 0x0600D089 RID: 53385 RVA: 0x0020121A File Offset: 0x001FF41A
	public void RollBack()
	{
		this.TargetItem.StackObjectsCount -= this.Count;
		this.Item.StackObjectsCount += this.Count;
		this.IDestroyResult.RollBack();
	}

	// Token: 0x0600D08A RID: 53386 RVA: 0x00201257 File Offset: 0x001FF457
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		if (status != CommandStatus.Succeed)
		{
			return;
		}
		this.Item.RaiseRefreshEvent(false, true);
		this.TargetItem.RaiseRefreshEvent(false, true);
	}

	// Token: 0x0600D08B RID: 53387 RVA: 0x00569950 File Offset: 0x00567B50
	public bool CanExecute(TraderControllerClass controller)
	{
		return this.Item.CheckAction(null).Succeeded && this.TargetItem.CheckAction(null).Succeeded;
	}

	// Token: 0x0400A1C4 RID: 41412
	public readonly Item Item;

	// Token: 0x0400A1C5 RID: 41413
	public readonly int Count;

	// Token: 0x0400A1C6 RID: 41414
	public readonly Item TargetItem;

	// Token: 0x0400A1C7 RID: 41415
	[NonSerialized]
	public IDestroyResult IDestroyResult;

	// Token: 0x0400A1C8 RID: 41416
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;

	// Token: 0x0400A1C9 RID: 41417
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_0;
}
