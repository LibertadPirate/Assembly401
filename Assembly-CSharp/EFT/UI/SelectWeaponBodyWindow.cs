using System;
using EFT.InventoryLogic;

namespace EFT.UI
{
	// Token: 0x02001E82 RID: 7810
	public class SelectWeaponBodyWindow : HandoverSelectItemsWindow
	{
		// Token: 0x0600F0F8 RID: 61688 RVA: 0x005D4E84 File Offset: 0x005D3084
		public GClass3834 Show(Item[] items, Item selectedItem, Profile profile, InventoryController inventoryController, Action<Weapon> acceptAction, bool canShowCloseButton)
		{
			base.Show("SELECT WEAPON BODY FOR THE BUILD".Localized(null), string.Empty, profile, inventoryController, new GClass3455(EItemViewType.WeaponModdingSimple, this), canShowCloseButton);
			this.action_1 = acceptAction;
			this.UpdateItems(items);
			if (selectedItem != null)
			{
				this.TrySelectItemToHandover(selectedItem);
			}
			return base.WindowContext;
		}

		// Token: 0x0600F0F9 RID: 61689 RVA: 0x00219BBD File Offset: 0x00217DBD
		public override bool IsSelected(Item item)
		{
			return item == this.item_0;
		}

		// Token: 0x0600F0FA RID: 61690 RVA: 0x00219BC8 File Offset: 0x00217DC8
		public override bool IsActive(Item item, out string tooltip)
		{
			tooltip = string.Empty;
			return true;
		}

		// Token: 0x0600F0FB RID: 61691 RVA: 0x00219BD2 File Offset: 0x00217DD2
		public override void Accept()
		{
			Action<Weapon> action = this.action_1;
			if (action != null)
			{
				action(this.item_0 as Weapon);
			}
			base.Accept();
		}

		// Token: 0x0600F0FC RID: 61692 RVA: 0x005D4ED4 File Offset: 0x005D30D4
		public override void TrySelectItemToHandover(Item item)
		{
			if (!this.ItemsList.Contains(item))
			{
				this.method_3();
				this.item_0 = item;
				base.SelectView(item);
				this.ItemsList.Add(item);
			}
			this.SetAcceptActive(this.ItemsList.Count >= 0);
		}

		// Token: 0x0600F0FD RID: 61693 RVA: 0x00219BF6 File Offset: 0x00217DF6
		public void method_3()
		{
			if (this.item_0 == null)
			{
				return;
			}
			base.DeselectView(this.item_0);
			this.ItemsList.Remove(this.item_0);
			this.item_0 = null;
		}

		// Token: 0x0600F0FE RID: 61694 RVA: 0x00219C26 File Offset: 0x00217E26
		public override void Close()
		{
			this.method_3();
			base.Close();
		}

		// Token: 0x0400B7C3 RID: 47043
		private Item item_0;

		// Token: 0x0400B7C4 RID: 47044
		private Action<Weapon> action_1;
	}
}
