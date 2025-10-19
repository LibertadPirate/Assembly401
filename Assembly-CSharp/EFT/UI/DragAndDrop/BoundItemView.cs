using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002005 RID: 8197
	public class BoundItemView : QuickSlotView, GInterface188, GInterface179, GInterface189, IOnSetInHands, GInterface191
	{
		// Token: 0x0600FDED RID: 65005 RVA: 0x00604B30 File Offset: 0x00602D30
		public void Show(InventoryController inventoryController, ItemUiContext itemUiContext)
		{
			InventoryController inventoryController2 = this.InventoryController;
			if (inventoryController2 != null)
			{
				inventoryController2.UnregisterView(this);
			}
			this.InventoryController = inventoryController;
			this.ItemUiContext = itemUiContext;
			this.InventoryController.RegisterView(this);
			Item item;
			if (inventoryController.Inventory.FastAccess.BoundItems.TryGetValue(base.BoundIndex, out item))
			{
				base.ShowInfoPanel(item);
				if (item != null && this.ItemView == null)
				{
					this.SetItem(item, inventoryController, itemUiContext);
				}
			}
			this.HotKey.text = Singleton<SharedGameSettingsClass>.Instance.Control.Settings.GetBoundItemNames(base.BoundIndex);
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600FDEE RID: 65006 RVA: 0x00223D2C File Offset: 0x00221F2C
		public override void Hide()
		{
			InventoryController inventoryController = this.InventoryController;
			if (inventoryController != null)
			{
				inventoryController.UnregisterView(this);
			}
			base.Hide();
		}

		// Token: 0x0600FDEF RID: 65007 RVA: 0x00223D46 File Offset: 0x00221F46
		public override void OnDestroy()
		{
			this.Hide();
			base.OnDestroy();
		}

		// Token: 0x0600FDF0 RID: 65008 RVA: 0x00223D54 File Offset: 0x00221F54
		public void OnSetInHands(GEventArgs9 args)
		{
			if (this.ItemView != null && this.ItemView.Item == args.Item)
			{
				base.SwitchVisualSelection(true);
			}
		}

		// Token: 0x0600FDF1 RID: 65009 RVA: 0x00223D7E File Offset: 0x00221F7E
		public void OnRemoveFromHands(GEventArgs10 args)
		{
			if (this.ItemView != null && this.ItemView.Item == args.Item)
			{
				base.SwitchVisualSelection(false);
				return;
			}
			if (args.Item == null)
			{
				base.SwitchVisualSelection(true);
			}
		}

		// Token: 0x0600FDF2 RID: 65010 RVA: 0x00604BDC File Offset: 0x00602DDC
		public void OnBindItem(GEventArgs11 eventArgs)
		{
			if (eventArgs.Index != base.BoundIndex)
			{
				return;
			}
			if (eventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			base.RemoveItemView();
			this.SetItem(eventArgs.Item, this.InventoryController, this.ItemUiContext);
			base.ShowInfoPanel(eventArgs.Item);
		}

		// Token: 0x0600FDF3 RID: 65011 RVA: 0x00604C2C File Offset: 0x00602E2C
		public void OnUnbindItem(GEventArgs12 eventArgs)
		{
			if (eventArgs.Index != base.BoundIndex)
			{
				return;
			}
			if (eventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			if (this.ItemView != null)
			{
				if (this.ItemView.Item == eventArgs.Item)
				{
					base.SwitchVisualSelection(false);
				}
				base.RemoveItemView();
			}
			else
			{
				Debug.LogError("This shouldn't happen: bind first");
			}
			base.ShowInfoPanel(null);
		}

		// Token: 0x0600FDF4 RID: 65012 RVA: 0x00223DB8 File Offset: 0x00221FB8
		public override Task AcceptItem(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext)
		{
			this.InventoryController.TryRunNetworkTransaction(GClass3431.Run(this.InventoryController, itemContext.Item, base.BoundIndex, true), null);
			return Task.CompletedTask;
		}

		// Token: 0x0600FDF5 RID: 65013 RVA: 0x00223DE9 File Offset: 0x00221FE9
		public override bool CanDrag(ItemContextAbstractClass itemContext)
		{
			return true;
		}

		// Token: 0x0600FDF6 RID: 65014 RVA: 0x00604C94 File Offset: 0x00602E94
		public override bool CanAccept(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, out GStruct153 operation)
		{
			operation = (this.InventoryController.IsAtBindablePlace(itemContext.Item) ? GClass3431.Run(this.InventoryController, itemContext.Item, base.BoundIndex, true) : new GClass1522("Binding slot is occupied"));
			return operation.Succeeded;
		}
	}
}
