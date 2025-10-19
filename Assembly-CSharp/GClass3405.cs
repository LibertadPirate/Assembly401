using System;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001A91 RID: 6801
public class GClass3405 : IExecute, IRollback, GInterface428, GInterface424, IRaiseEvents
{
	// Token: 0x17002364 RID: 9060
	// (get) Token: 0x0600CFFE RID: 53246 RVA: 0x00200AA8 File Offset: 0x001FECA8
	public Item Item
	{
		get
		{
			return this.Item_0;
		}
	}

	// Token: 0x17002365 RID: 9061
	// (get) Token: 0x0600CFFF RID: 53247 RVA: 0x00200AB0 File Offset: 0x001FECB0
	public ItemAddress To
	{
		get
		{
			return this.ItemAddress_1;
		}
	}

	// Token: 0x17002366 RID: 9062
	// (get) Token: 0x0600D000 RID: 53248 RVA: 0x00200AB8 File Offset: 0x001FECB8
	public Item ResultItem
	{
		get
		{
			return this.Item_0;
		}
	}

	// Token: 0x17002367 RID: 9063
	// (get) Token: 0x0600D001 RID: 53249 RVA: 0x00200AC0 File Offset: 0x001FECC0
	public ItemAddress From
	{
		get
		{
			return this.ItemAddress_0;
		}
	}

	// Token: 0x0600D002 RID: 53250 RVA: 0x00568CE8 File Offset: 0x00566EE8
	public GClass3405(Item item, ItemAddress to, TraderControllerClass itemController, GClass3416 resizeResult, GClass3414 containerAddResult, [CanBeNull] GClass3409 changeVersionResult, bool executed)
	{
		this.Item_0 = item;
		this.ItemAddress_0 = item.CurrentAddress;
		this.ItemAddress_1 = to;
		this.TraderControllerClass = itemController;
		this.Gclass3416_0 = resizeResult;
		this.Gclass3414_0 = containerAddResult;
		this.Gclass3409_0 = changeVersionResult;
		this.Bool_0 = executed;
	}

	// Token: 0x0600D003 RID: 53251 RVA: 0x00568D3C File Offset: 0x00566F3C
	public GStruct153 Execute()
	{
		if (this.Bool_0)
		{
			this.TraderControllerClass.Logger.LogError("AddResult executed twice.", Array.Empty<object>());
		}
		if (this.Bool_1)
		{
			this.TraderControllerClass.Logger.LogError("Execution of finalized AddResult.", Array.Empty<object>());
		}
		this.Bool_0 = true;
		this.Bool_1 = true;
		return InteractionsHandlerClass.Add(this.Item_0, this.ItemAddress_1, this.TraderControllerClass, false);
	}

	// Token: 0x0600D004 RID: 53252 RVA: 0x00568DB8 File Offset: 0x00566FB8
	public void RollBack()
	{
		if (!this.Bool_0)
		{
			this.TraderControllerClass.Logger.LogError("RollBack of not executed AddResult.", Array.Empty<object>());
			return;
		}
		this.Bool_0 = false;
		this.Gclass3414_0.RollBack();
		this.Gclass3416_0.RollBack();
		GClass3409 gclass3409_ = this.Gclass3409_0;
		if (gclass3409_ == null)
		{
			return;
		}
		gclass3409_.RollBack();
	}

	// Token: 0x0600D005 RID: 53253 RVA: 0x00568E18 File Offset: 0x00567018
	public void RaiseEvents(IItemOwner itemController, CommandStatus status)
	{
		PlayerSearchControllerClass playerSearchControllerClass = itemController.SearchController as PlayerSearchControllerClass;
		if (playerSearchControllerClass != null)
		{
			switch (status)
			{
			case CommandStatus.Begin:
				if (!playerSearchControllerClass.IsItemKnown(this.Item_0, this.ItemAddress_1))
				{
					playerSearchControllerClass.SetItemAsTemporaryKnown(this.Item_0);
				}
				break;
			case CommandStatus.Succeed:
				playerSearchControllerClass.RemoveItemFromTemporaryKnown(this.Item_0);
				if (!playerSearchControllerClass.IsItemKnown(this.Item_0, this.ItemAddress_1))
				{
					playerSearchControllerClass.SetItemAsKnown(this.Item_0, true);
				}
				break;
			case CommandStatus.Failed:
				playerSearchControllerClass.RemoveItemFromTemporaryKnown(this.Item_0);
				break;
			}
		}
		this.Gclass3416_0.RaiseEvents(itemController, status);
		this.Gclass3414_0.RaiseEvents(itemController, status);
	}

	// Token: 0x0600D006 RID: 53254 RVA: 0x00568EC0 File Offset: 0x005670C0
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.Item_0.CheckAction(this.ItemAddress_1).Succeeded;
	}

	// Token: 0x0400A17B RID: 41339
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A17C RID: 41340
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A17D RID: 41341
	[NonSerialized]
	public ItemAddress ItemAddress_1;

	// Token: 0x0400A17E RID: 41342
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;

	// Token: 0x0400A17F RID: 41343
	[CanBeNull]
	[NonSerialized]
	public GClass3409 Gclass3409_0;

	// Token: 0x0400A180 RID: 41344
	[NonSerialized]
	public GClass3416 Gclass3416_0;

	// Token: 0x0400A181 RID: 41345
	[NonSerialized]
	public GClass3414 Gclass3414_0;

	// Token: 0x0400A182 RID: 41346
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A183 RID: 41347
	[NonSerialized]
	public bool Bool_1;
}
