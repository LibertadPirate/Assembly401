using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DFF RID: 7679
	public class HandoverHideoutAreaStashItemsWindow : PaginationWindow
	{
		// Token: 0x17002835 RID: 10293
		// (get) Token: 0x0600EB65 RID: 60261 RVA: 0x002154CB File Offset: 0x002136CB
		public EFT.InventoryLogic.IContainer Container
		{
			get
			{
				return this.icontainer_0;
			}
		}

		// Token: 0x17002836 RID: 10294
		// (get) Token: 0x0600EB66 RID: 60262 RVA: 0x002154D3 File Offset: 0x002136D3
		public override int GridWidth
		{
			get
			{
				return 11;
			}
		}

		// Token: 0x17002837 RID: 10295
		// (get) Token: 0x0600EB67 RID: 60263 RVA: 0x002154D7 File Offset: 0x002136D7
		public override int GridHeight
		{
			get
			{
				return 13;
			}
		}

		// Token: 0x0600EB68 RID: 60264 RVA: 0x005BE630 File Offset: 0x005BC830
		public GClass3829 Show(EFT.InventoryLogic.IContainer container, InventoryController controller, string localizationKey)
		{
			this.icontainer_0 = container;
			this.inventoryController_0 = controller;
			this.itemContextAbstractClass = new GClass3459(this._stashUpdate, GClass3459.EItemType.HandoverWindow, this.inventoryController_0.Inventory.FavoriteItemsStorage, false);
			Item[] items = this.GetItemsToHandover().ToArray<Item>();
			GClass3829 result = base.Show(localizationKey.Localized(null), "Hideout/Handover window/Message/Items in stash selected:".Localized(null), this.inventoryController_0.Profile, this.inventoryController_0, this.itemContextAbstractClass, true);
			this.UpdateItems(items);
			base.WindowTransform.gameObject.SetActive(false);
			this.WaitOneFrame(new Action(this.method_17));
			return result;
		}

		// Token: 0x0600EB69 RID: 60265 RVA: 0x002154DB File Offset: 0x002136DB
		public override bool CheckForUpdateItemsRequirement(Item item, ItemAddress itemAddress)
		{
			return itemAddress.GetAllParentLocations(false).All(new Func<ItemAddress, bool>(this.method_18)) && this.icontainer_0.CheckCompatibility(item);
		}

		// Token: 0x0600EB6A RID: 60266 RVA: 0x00215505 File Offset: 0x00213705
		public override IEnumerable<Item> GetItemsToHandover()
		{
			HandoverHideoutAreaStashItemsWindow.Class2858 @class = new HandoverHideoutAreaStashItemsWindow.Class2858(-2);
			@class.handoverHideoutAreaStashItemsWindow_0 = this;
			return @class;
		}

		// Token: 0x0600EB6B RID: 60267 RVA: 0x00215515 File Offset: 0x00213715
		public override void Close()
		{
			this.icontainer_0 = null;
			base.Close();
		}

		// Token: 0x0600EB6D RID: 60269 RVA: 0x0021552C File Offset: 0x0021372C
		[CompilerGenerated]
		public void method_17()
		{
			base.WindowTransform.localPosition = this._showPosition;
			base.WindowTransform.gameObject.SetActive(true);
		}

		// Token: 0x0600EB6E RID: 60270 RVA: 0x00215550 File Offset: 0x00213750
		[CompilerGenerated]
		public bool method_18(ItemAddress location)
		{
			return !object.Equals(location.Container, this.icontainer_0);
		}

		// Token: 0x0400B336 RID: 45878
		[SerializeField]
		private Vector3 _showPosition;

		// Token: 0x0400B337 RID: 45879
		private InventoryController inventoryController_0;

		// Token: 0x0400B338 RID: 45880
		private EFT.InventoryLogic.IContainer icontainer_0;

		// Token: 0x0400B339 RID: 45881
		private ItemContextAbstractClass itemContextAbstractClass;
	}
}
