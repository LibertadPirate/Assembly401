using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001A96 RID: 6806
public class GClass3410 : GInterface425, GInterface424, IRaiseEvents, IRollback, IExecute
{
	// Token: 0x17002372 RID: 9074
	// (get) Token: 0x0600D025 RID: 53285 RVA: 0x00200C7C File Offset: 0x001FEE7C
	public ItemAddress From { get; }

	// Token: 0x17002373 RID: 9075
	// (get) Token: 0x0600D026 RID: 53286 RVA: 0x00200C84 File Offset: 0x001FEE84
	public DestroyedItemsStruct DestroyedItemsStruct
	{
		get
		{
			return this.DestroyedItemsStruct_1;
		}
	}

	// Token: 0x17002374 RID: 9076
	// (get) Token: 0x0600D027 RID: 53287 RVA: 0x00200C8C File Offset: 0x001FEE8C
	public Item Item
	{
		get
		{
			return this.Item;
		}
	}

	// Token: 0x17002375 RID: 9077
	// (get) Token: 0x0600D028 RID: 53288 RVA: 0x00200C94 File Offset: 0x001FEE94
	public Item ResultItem
	{
		get
		{
			return this.Item;
		}
	}

	// Token: 0x0600D029 RID: 53289 RVA: 0x005690BC File Offset: 0x005672BC
	public GClass3410(Item item, ItemAddress from, TraderControllerClass itemController, GClass3416 resizeResult, GClass3413 removeResult, [CanBeNull] GClass3409 changeVersionResult, bool executed)
	{
		this.Item = item;
		this.From = from;
		this.TraderControllerClass = itemController;
		this.Gclass3416_0 = resizeResult;
		this.Gclass3413_0 = removeResult;
		this.Gclass3409_0 = changeVersionResult;
		this.Bool_0 = executed;
		this.DestroyedItemsStruct_1 = new DestroyedItemsStruct(this.Item, this.Item.StackObjectsCount, 0);
	}

	// Token: 0x0600D02A RID: 53290 RVA: 0x00569124 File Offset: 0x00567324
	public GStruct153 Execute()
	{
		if (this.Bool_0)
		{
			this.TraderControllerClass.Logger.LogError("RemoveResult executed twice.", Array.Empty<object>());
		}
		if (this.Bool_1)
		{
			this.TraderControllerClass.Logger.LogError("Execution of finalized RemoveResult.", Array.Empty<object>());
		}
		this.Bool_0 = true;
		this.Bool_1 = true;
		return InteractionsHandlerClass.Remove(this.Item, this.TraderControllerClass, false);
	}

	// Token: 0x0600D02B RID: 53291 RVA: 0x0056919C File Offset: 0x0056739C
	public void RollBack()
	{
		if (!this.Bool_0)
		{
			this.TraderControllerClass.Logger.LogError("RollBack of not executed RemoveResult.", Array.Empty<object>());
		}
		this.Bool_0 = false;
		this.Gclass3413_0.RollBack();
		this.Gclass3416_0.RollBack();
		GClass3409 gclass3409_ = this.Gclass3409_0;
		if (gclass3409_ == null)
		{
			return;
		}
		gclass3409_.RollBack();
	}

	// Token: 0x0600D02C RID: 53292 RVA: 0x005691F8 File Offset: 0x005673F8
	public void RaiseEvents(IItemOwner itemController, CommandStatus status)
	{
		this.Gclass3413_0.RaiseEvents(itemController, status);
		this.Gclass3416_0.RaiseEvents(itemController, status);
		if (status == CommandStatus.Succeed)
		{
			PlayerSearchControllerClass playerSearchControllerClass = itemController.SearchController as PlayerSearchControllerClass;
			if (playerSearchControllerClass != null)
			{
				playerSearchControllerClass.ForgetItem(this.Item);
			}
		}
	}

	// Token: 0x0600D02D RID: 53293 RVA: 0x00569240 File Offset: 0x00567440
	public bool CanExecute(TraderControllerClass controller)
	{
		return controller.CanMoveDogtag(this.Item) && this.Item.CheckAction(null).Succeeded;
	}

	// Token: 0x0400A190 RID: 41360
	public readonly Item Item;

	// Token: 0x0400A191 RID: 41361
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A192 RID: 41362
	[NonSerialized]
	public DestroyedItemsStruct DestroyedItemsStruct_1;

	// Token: 0x0400A193 RID: 41363
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;

	// Token: 0x0400A194 RID: 41364
	[NonSerialized]
	public GClass3416 Gclass3416_0;

	// Token: 0x0400A195 RID: 41365
	[NonSerialized]
	public GClass3413 Gclass3413_0;

	// Token: 0x0400A196 RID: 41366
	[CanBeNull]
	[NonSerialized]
	public GClass3409 Gclass3409_0;

	// Token: 0x0400A197 RID: 41367
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A198 RID: 41368
	[NonSerialized]
	public bool Bool_1;
}
