using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x02001A92 RID: 6802
public class GClass3406 : IExecute, IRollback, GInterface424, IRaiseEvents, GInterface427
{
	// Token: 0x17002368 RID: 9064
	// (get) Token: 0x0600D007 RID: 53255 RVA: 0x00200AC8 File Offset: 0x001FECC8
	public Item Item
	{
		get
		{
			return this.Gclass3408_0.Item;
		}
	}

	// Token: 0x17002369 RID: 9065
	// (get) Token: 0x0600D008 RID: 53256 RVA: 0x00200AD5 File Offset: 0x001FECD5
	public ItemAddress From
	{
		get
		{
			return this.Gclass3408_0.From;
		}
	}

	// Token: 0x1700236A RID: 9066
	// (get) Token: 0x0600D009 RID: 53257 RVA: 0x00200AE2 File Offset: 0x001FECE2
	public bool DestroysMainItem
	{
		get
		{
			return this.IDestroyResult.DestroysMainItem;
		}
	}

	// Token: 0x1700236B RID: 9067
	// (get) Token: 0x0600D00A RID: 53258 RVA: 0x00200AEF File Offset: 0x001FECEF
	public Item ResultItem
	{
		get
		{
			return this.Item;
		}
	}

	// Token: 0x1700236C RID: 9068
	// (get) Token: 0x0600D00B RID: 53259 RVA: 0x00200AF7 File Offset: 0x001FECF7
	public ItemAddress To
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700236D RID: 9069
	// (get) Token: 0x0600D00C RID: 53260 RVA: 0x00200AFA File Offset: 0x001FECFA
	public bool ItemsDestroyRequired
	{
		get
		{
			return this.IDestroyResult.ItemsDestroyRequired;
		}
	}

	// Token: 0x1700236E RID: 9070
	// (get) Token: 0x0600D00D RID: 53261 RVA: 0x00200B07 File Offset: 0x001FED07
	public IEnumerable<DestroyedItemsStruct> ItemsToDestroy
	{
		get
		{
			return this.IDestroyResult.ItemsToDestroy;
		}
	}

	// Token: 0x0600D00E RID: 53262 RVA: 0x00200B14 File Offset: 0x001FED14
	public GClass3406(GClass3408 discardResult, IDestroyResult destroyResult, TraderControllerClass itemController)
	{
		this.Gclass3408_0 = discardResult;
		this.IDestroyResult = destroyResult;
		this.TraderControllerClass = itemController;
	}

	// Token: 0x0600D00F RID: 53263 RVA: 0x00200B31 File Offset: 0x001FED31
	public GStruct153 Execute()
	{
		return InteractionsHandlerClass.Throw(this.Item, this.TraderControllerClass, false);
	}

	// Token: 0x0600D010 RID: 53264 RVA: 0x00200B4A File Offset: 0x001FED4A
	public void RollBack()
	{
		this.Gclass3408_0.RollBack();
		if (!this.DestroysMainItem)
		{
			this.IDestroyResult.RollBack();
		}
	}

	// Token: 0x0600D011 RID: 53265 RVA: 0x00200B6A File Offset: 0x001FED6A
	public void RaiseEvents(IItemOwner itemController, CommandStatus status)
	{
		this.IDestroyResult.RaiseEvents(itemController, status);
		this.Gclass3408_0.RaiseEvents(itemController, status);
	}

	// Token: 0x0600D012 RID: 53266 RVA: 0x00200B86 File Offset: 0x001FED86
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.Gclass3408_0.CanExecute(itemController);
	}

	// Token: 0x0400A184 RID: 41348
	[NonSerialized]
	public GClass3408 Gclass3408_0;

	// Token: 0x0400A185 RID: 41349
	[NonSerialized]
	public IDestroyResult IDestroyResult;

	// Token: 0x0400A186 RID: 41350
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;
}
