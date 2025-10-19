using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001A97 RID: 6807
public class GClass3411 : GInterface433, IExecute, IRollback, IRaiseEvents, GInterface428, GInterface424, GInterface427
{
	// Token: 0x17002376 RID: 9078
	// (get) Token: 0x0600D02E RID: 53294 RVA: 0x00200C9C File Offset: 0x001FEE9C
	public Item Item { get; }

	// Token: 0x17002377 RID: 9079
	// (get) Token: 0x0600D02F RID: 53295 RVA: 0x00200CA4 File Offset: 0x001FEEA4
	public ItemAddress From { get; }

	// Token: 0x17002378 RID: 9080
	// (get) Token: 0x0600D030 RID: 53296 RVA: 0x00200CAC File Offset: 0x001FEEAC
	public ItemAddress To { get; }

	// Token: 0x17002379 RID: 9081
	// (get) Token: 0x0600D031 RID: 53297 RVA: 0x00200CB4 File Offset: 0x001FEEB4
	public bool ItemsDestroyRequired
	{
		get
		{
			return this.IDestroyResult.ItemsDestroyRequired;
		}
	}

	// Token: 0x1700237A RID: 9082
	// (get) Token: 0x0600D032 RID: 53298 RVA: 0x00200CC1 File Offset: 0x001FEEC1
	public bool DestroysMainItem
	{
		get
		{
			return this.IDestroyResult.DestroysMainItem;
		}
	}

	// Token: 0x1700237B RID: 9083
	// (get) Token: 0x0600D033 RID: 53299 RVA: 0x00200CCE File Offset: 0x001FEECE
	public IEnumerable<DestroyedItemsStruct> ItemsToDestroy
	{
		get
		{
			return this.IDestroyResult.ItemsToDestroy;
		}
	}

	// Token: 0x1700237C RID: 9084
	// (get) Token: 0x0600D034 RID: 53300 RVA: 0x00200CDB File Offset: 0x001FEEDB
	public Item ResultItem
	{
		get
		{
			return this.Item;
		}
	}

	// Token: 0x1700237D RID: 9085
	// (get) Token: 0x0600D035 RID: 53301 RVA: 0x00200CE3 File Offset: 0x001FEEE3
	public ItemAddress From
	{
		get
		{
			return this.From;
		}
	}

	// Token: 0x1700237E RID: 9086
	// (get) Token: 0x0600D036 RID: 53302 RVA: 0x00200CEB File Offset: 0x001FEEEB
	public ItemAddress To
	{
		get
		{
			return this.To;
		}
	}

	// Token: 0x0600D037 RID: 53303 RVA: 0x00569274 File Offset: 0x00567474
	public GClass3411(Item item, ItemAddress from, ItemAddress to, TraderControllerClass itemController, IDestroyResult destroyResult, GClass3410 removeResult, GClass3405 addResult, [CanBeNull] List<GClass3534> setPinLockResults, [CanBeNull] List<GClass3432> unbindResults, [CanBeNull] List<GClass3441> setTagResults)
	{
		this.Item = item;
		this.From = from;
		this.To = to;
		this.IDestroyResult = destroyResult;
		this.Gclass3410_0 = removeResult;
		this.Gclass3405_0 = addResult;
		this.TraderControllerClass = itemController;
		this.List_0 = setPinLockResults;
		this.List_1 = unbindResults;
		this.List_2 = setTagResults;
	}

	// Token: 0x0600D038 RID: 53304 RVA: 0x00200CF3 File Offset: 0x001FEEF3
	public GStruct153 Execute()
	{
		return InteractionsHandlerClass.Move(this.Item, this.To, this.TraderControllerClass, false);
	}

	// Token: 0x0600D039 RID: 53305 RVA: 0x005692D4 File Offset: 0x005674D4
	public void RollBack()
	{
		this.Gclass3405_0.RollBack();
		this.Gclass3410_0.RollBack();
		this.IDestroyResult.RollBack();
		if (this.List_0 != null)
		{
			foreach (GClass3534 gclass in this.List_0)
			{
				gclass.RollBack();
			}
		}
		if (this.List_1 != null)
		{
			foreach (GClass3432 gclass2 in this.List_1)
			{
				gclass2.RollBack();
			}
		}
		if (this.List_2 != null)
		{
			foreach (GClass3441 gclass3 in this.List_2)
			{
				gclass3.RollBack();
			}
		}
	}

	// Token: 0x0600D03A RID: 53306 RVA: 0x005693E0 File Offset: 0x005675E0
	public void RaiseEvents(IItemOwner itemController, CommandStatus status)
	{
		if (this.List_0 != null)
		{
			foreach (GClass3534 gclass in this.List_0)
			{
				gclass.RaiseEvents(itemController, status);
			}
		}
		if (this.List_2 != null)
		{
			foreach (GClass3441 gclass2 in this.List_2)
			{
				gclass2.RaiseEvents(itemController, status);
			}
		}
		if (this.List_1 != null)
		{
			foreach (GClass3432 gclass3 in this.List_1)
			{
				gclass3.RaiseEvents(itemController, status);
			}
		}
		this.IDestroyResult.RaiseEvents(itemController, status);
		this.Gclass3410_0.RaiseEvents(itemController, status);
		this.Gclass3405_0.RaiseEvents(itemController, status);
	}

	// Token: 0x0600D03B RID: 53307 RVA: 0x005694F8 File Offset: 0x005676F8
	public bool CanExecute(TraderControllerClass itemController)
	{
		if (!itemController.CanMoveDogtag(this.Item))
		{
			return false;
		}
		if (this.Item.CheckAction(this.To).Failed)
		{
			return false;
		}
		if (this.To.Container.ID == "Dogtag")
		{
			return false;
		}
		GInterface409 ginterface = this.Item as GInterface409;
		return ginterface == null || ginterface.CanBeMoved(this.To.Container).Succeeded;
	}

	// Token: 0x0400A199 RID: 41369
	[CompilerGenerated]
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A19A RID: 41370
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A19B RID: 41371
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_1;

	// Token: 0x0400A19C RID: 41372
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;

	// Token: 0x0400A19D RID: 41373
	[NonSerialized]
	public IDestroyResult IDestroyResult;

	// Token: 0x0400A19E RID: 41374
	[NonSerialized]
	public GClass3410 Gclass3410_0;

	// Token: 0x0400A19F RID: 41375
	[NonSerialized]
	public GClass3405 Gclass3405_0;

	// Token: 0x0400A1A0 RID: 41376
	[CanBeNull]
	[NonSerialized]
	public List<GClass3534> List_0;

	// Token: 0x0400A1A1 RID: 41377
	[CanBeNull]
	[NonSerialized]
	public List<GClass3432> List_1;

	// Token: 0x0400A1A2 RID: 41378
	[CanBeNull]
	[NonSerialized]
	public List<GClass3441> List_2;
}
