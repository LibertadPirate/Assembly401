using System;
using System.Collections.Generic;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001A9E RID: 6814
public class GClass3416 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D055 RID: 53333 RVA: 0x00200E66 File Offset: 0x001FF066
	public GClass3416(Item item, ItemAddress to, InteractionsHandlerClass.EResizeAction resizeAction, [CanBeNull] List<Item> resizedItems, GInterface407 containerResizeResult)
	{
		this.Item_0 = item;
		this.ItemAddress_0 = to;
		this.EresizeAction_0 = resizeAction;
		this.List_0 = resizedItems;
		this.Ginterface407_0 = containerResizeResult;
	}

	// Token: 0x0600D056 RID: 53334 RVA: 0x00200E93 File Offset: 0x001FF093
	public GStruct153 Execute()
	{
		return InteractionsHandlerClass.Resize_Helper(this.Item_0, this.ItemAddress_0, this.EresizeAction_0, false, false);
	}

	// Token: 0x0600D057 RID: 53335 RVA: 0x00200EB3 File Offset: 0x001FF0B3
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0600D058 RID: 53336 RVA: 0x0056965C File Offset: 0x0056785C
	public void RollBack()
	{
		GStruct154<GClass3416> gstruct = InteractionsHandlerClass.Resize_Helper(this.Item_0, this.ItemAddress_0, this.EresizeAction_0, true, false);
		if (gstruct.Failed)
		{
			string str = "Critical error: could not roll back ResizeResult: ";
			Error error = gstruct.Error;
			Debug.LogError(str + ((error != null) ? error.ToString() : null));
			return;
		}
		this.Ginterface407_0.RollBack();
	}

	// Token: 0x0600D059 RID: 53337 RVA: 0x005696BC File Offset: 0x005678BC
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		this.Ginterface407_0.RaiseEvents(controller, status);
		if (status == CommandStatus.Succeed && this.List_0 != null)
		{
			foreach (Item item in this.List_0)
			{
				item.RaiseRefreshEvent(false, true);
			}
			return;
		}
	}

	// Token: 0x0400A1AE RID: 41390
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A1AF RID: 41391
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A1B0 RID: 41392
	[NonSerialized]
	public InteractionsHandlerClass.EResizeAction EresizeAction_0;

	// Token: 0x0400A1B1 RID: 41393
	[CanBeNull]
	[NonSerialized]
	public List<Item> List_0;

	// Token: 0x0400A1B2 RID: 41394
	[NonSerialized]
	public GInterface407 Ginterface407_0;
}
