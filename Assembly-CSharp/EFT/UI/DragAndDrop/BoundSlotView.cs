using System;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002006 RID: 8198
	public class BoundSlotView : QuickSlotView, IOnItemAdded, GInterface179, IOnItemRemoved, IOnSetInHands, GInterface191
	{
		// Token: 0x0600FDF8 RID: 65016 RVA: 0x00223DF4 File Offset: 0x00221FF4
		public Slot GetSlot()
		{
			return this.slot_0;
		}

		// Token: 0x0600FDF9 RID: 65017 RVA: 0x00223DFC File Offset: 0x00221FFC
		public override void SetBoundIndex(EBoundItem boundIndex)
		{
			base.SetBoundIndex(boundIndex);
			if (this._subWeaponView != null)
			{
				this._subWeaponView.SetBoundIndex(boundIndex);
			}
		}

		// Token: 0x0600FDFA RID: 65018 RVA: 0x00223E1F File Offset: 0x0022201F
		public void Show(Slot slot, InventoryController inventoryController, ItemUiContext itemUiContext)
		{
			this.method_2(slot, inventoryController, itemUiContext);
			this.method_3(slot, inventoryController, itemUiContext);
		}

		// Token: 0x0600FDFB RID: 65019 RVA: 0x00604CF0 File Offset: 0x00602EF0
		public void method_2(Slot slot, InventoryController inventoryController, ItemUiContext itemUiContext)
		{
			InventoryController inventoryController2 = this.InventoryController;
			if (inventoryController2 != null)
			{
				inventoryController2.UnregisterView(this);
			}
			this.slot_0 = slot;
			this.InventoryController = inventoryController;
			this.ItemUiContext = itemUiContext;
			this.InventoryController.RegisterView(this);
			Item containedItem = this.slot_0.ContainedItem;
			if (containedItem == null)
			{
				base.SwitchVisualSelection(false);
			}
			else if (this.ItemView == null)
			{
				this.SetItem(containedItem, inventoryController, itemUiContext);
			}
			base.ShowInfoPanel(containedItem);
			this.HotKey.text = Singleton<SharedGameSettingsClass>.Instance.Control.Settings.GetBoundItemNames(base.BoundIndex);
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600FDFC RID: 65020 RVA: 0x00223E33 File Offset: 0x00222033
		public override void SetIconScale()
		{
			this.ItemView.IconScale = new Vector2?(((RectTransform)this.InstallPlace.transform).sizeDelta);
		}

		// Token: 0x0600FDFD RID: 65021 RVA: 0x00604D98 File Offset: 0x00602F98
		public void method_3(Slot slot, InventoryController inventoryController, ItemUiContext itemUiContext)
		{
			if (this._subWeaponView == null)
			{
				return;
			}
			Weapon weapon = slot.ContainedItem as Weapon;
			if (weapon != null && weapon.GetUnderbarrelWeapon() != null)
			{
				this._subWeaponView.Show(weapon.GetLauncherSlot(), inventoryController, itemUiContext);
				return;
			}
			this._subWeaponView.gameObject.SetActive(false);
		}

		// Token: 0x0600FDFE RID: 65022 RVA: 0x00604DF0 File Offset: 0x00602FF0
		public void RefreshSelectView(Item itemInHands)
		{
			if (this._subWeaponView == null)
			{
				return;
			}
			bool flag;
			if (!(flag = (itemInHands == this.slot_0.ContainedItem)))
			{
				base.SwitchVisualSelection(false);
				this._subWeaponView.SwitchVisualSelection(false);
				return;
			}
			Weapon weapon = this.slot_0.ContainedItem as Weapon;
			if (weapon != null && weapon.GetUnderbarrelWeapon() != null)
			{
				bool flag2 = weapon.IsUnderBarrelDeviceActive && flag;
				base.SwitchVisualSelection(!flag2);
				this._subWeaponView.SwitchVisualSelection(flag2);
			}
		}

		// Token: 0x0600FDFF RID: 65023 RVA: 0x00223E5A File Offset: 0x0022205A
		public override void Hide()
		{
			InventoryController inventoryController = this.InventoryController;
			if (inventoryController != null)
			{
				inventoryController.UnregisterView(this);
			}
			base.Hide();
		}

		// Token: 0x0600FE00 RID: 65024 RVA: 0x00223E74 File Offset: 0x00222074
		public void OnSetInHands(GEventArgs9 args)
		{
			if (this.slot_0.ContainedItem == args.Item)
			{
				base.SwitchVisualSelection(true);
			}
		}

		// Token: 0x0600FE01 RID: 65025 RVA: 0x00223E90 File Offset: 0x00222090
		public void OnRemoveFromHands(GEventArgs10 args)
		{
			if (this.slot_0.ContainedItem == args.Item)
			{
				base.SwitchVisualSelection(false);
			}
		}

		// Token: 0x0600FE02 RID: 65026 RVA: 0x00604E70 File Offset: 0x00603070
		public void OnItemRemoved(GEventArgs3 eventArgs)
		{
			if (eventArgs.Status == CommandStatus.Succeed)
			{
				if (eventArgs.From.Container == this.slot_0)
				{
					if (this.ItemView != null)
					{
						if (this.ItemView.Item == eventArgs.Item)
						{
							base.SwitchVisualSelection(false);
						}
						base.RemoveItemView();
						this.method_3(this.slot_0, this.InventoryController, this.ItemUiContext);
					}
					base.ShowInfoPanel(null);
					return;
				}
			}
		}

		// Token: 0x0600FE03 RID: 65027 RVA: 0x00604EEC File Offset: 0x006030EC
		public void OnItemAdded(GEventArgs2 eventArgs)
		{
			if (eventArgs.Status == CommandStatus.Succeed)
			{
				if (eventArgs.To.Container == this.slot_0)
				{
					base.RemoveItemView();
					this.SetItem(eventArgs.Item, this.InventoryController, this.ItemUiContext);
					this.method_3(this.slot_0, this.InventoryController, this.ItemUiContext);
					base.ShowInfoPanel(eventArgs.Item);
					return;
				}
			}
		}

		// Token: 0x0600FE04 RID: 65028 RVA: 0x00223EAC File Offset: 0x002220AC
		public override void OnDestroy()
		{
			InventoryController inventoryController = this.InventoryController;
			if (inventoryController != null)
			{
				inventoryController.UnregisterView(this);
			}
			this.slot_0 = null;
			base.OnDestroy();
		}

		// Token: 0x0600FE05 RID: 65029 RVA: 0x00223ECD File Offset: 0x002220CD
		public override bool CanAccept(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, out GStruct153 operation)
		{
			operation = default(GStruct153);
			return false;
		}

		// Token: 0x0600FE06 RID: 65030 RVA: 0x00223ED7 File Offset: 0x002220D7
		public override bool CanDrag(ItemContextAbstractClass itemContext)
		{
			return false;
		}

		// Token: 0x0400C330 RID: 49968
		[SerializeField]
		private BoundSlotView _subWeaponView;

		// Token: 0x0400C331 RID: 49969
		private Slot slot_0;
	}
}
