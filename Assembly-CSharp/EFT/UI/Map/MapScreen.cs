using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.Map
{
	// Token: 0x020020CD RID: 8397
	[UsedImplicitly]
	public class MapScreen : UIElement, GClass3455.ISelectionContext
	{
		// Token: 0x14000457 RID: 1111
		// (add) Token: 0x060106A7 RID: 67239 RVA: 0x0062B118 File Offset: 0x00629318
		// (remove) Token: 0x060106A8 RID: 67240 RVA: 0x0062B150 File Offset: 0x00629350
		public event Action<Item, bool> OnItemSelected
		{
			[CompilerGenerated]
			add
			{
				Action<Item, bool> action = this.action_0;
				Action<Item, bool> action2;
				do
				{
					action2 = action;
					Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Item, bool> action = this.action_0;
				Action<Item, bool> action2;
				do
				{
					action2 = action;
					Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x060106A9 RID: 67241 RVA: 0x0022AB76 File Offset: 0x00228D76
		public void Init(MapComponent map)
		{
			this.mapComponent_0 = map;
		}

		// Token: 0x060106AA RID: 67242 RVA: 0x0062B188 File Offset: 0x00629388
		public void Show(InventoryController inventoryController, CompoundItem container)
		{
			ItemUiContext instance = ItemUiContext.Instance;
			inventoryController.StopProcesses();
			instance.CloseAllWindows();
			base.ShowGameObject();
			this.inventoryController_0 = inventoryController;
			IEnumerable<Item> enumerable = inventoryController.Inventory.AllRealPlayerItems;
			if (container != null)
			{
				enumerable = enumerable.Concat(container.GetAllItemsFromCollection());
			}
			List<MapComponent> list = enumerable.GetComponents<MapComponent>().ToList<MapComponent>();
			bool flag = list.Count > 0;
			this._mapBlock.SetActive(flag);
			this._emptyBlock.SetActive(!flag);
			this.gclass3455_0 = new GClass3455(EItemViewType.Dropdown, this).CreateSelectableChild(inventoryController.Inventory.Stash);
			this.UI.AddDisposable<GClass3455>(this.gclass3455_0);
			if (!flag)
			{
				return;
			}
			if (this.mapComponent_0 == null)
			{
				this.mapComponent_0 = list[0];
			}
			this._mapSelector.Init(list.Select(new Func<MapComponent, Item>(MapScreen.Class3504.class3504_0.method_0)), inventoryController, this.gclass3455_0);
			this.method_0(this.mapComponent_0);
		}

		// Token: 0x060106AB RID: 67243 RVA: 0x0022AB7F File Offset: 0x00228D7F
		public bool IsActive(ItemContextAbstractClass context, out string tooltip)
		{
			tooltip = string.Empty;
			return true;
		}

		// Token: 0x060106AC RID: 67244 RVA: 0x0022AB89 File Offset: 0x00228D89
		public bool IsSelected(Item item)
		{
			return false;
		}

		// Token: 0x060106AD RID: 67245 RVA: 0x0022AB8C File Offset: 0x00228D8C
		public void ToggleSelection(GClass3455 context)
		{
			if (this.mapComponent_0.Item == context.Item)
			{
				return;
			}
			this._mapSelector.SelectItem(context.Item);
			this.method_2(context.Item);
		}

		// Token: 0x060106AE RID: 67246 RVA: 0x0022ABBF File Offset: 0x00228DBF
		public void method_0(MapComponent map)
		{
			this._mapSelector.SelectItem(map.Item);
			this.mapComponent_0 = map;
			this.method_1();
		}

		// Token: 0x060106AF RID: 67247 RVA: 0x0062B28C File Offset: 0x0062948C
		public void method_1()
		{
			if (this._pocketMap.Shown)
			{
				this._pocketMap.Close();
			}
			this._pocketMap.Show(this.mapComponent_0);
			if (this._mapMarkerManager.Shown)
			{
				this._mapMarkerManager.Hide();
			}
			this._mapMarkerManager.Show(this.mapComponent_0, this.inventoryController_0, this._markerWindow);
		}

		// Token: 0x060106B0 RID: 67248 RVA: 0x0022ABDF File Offset: 0x00228DDF
		public void method_2(Item item)
		{
			this.mapComponent_0 = item.GetItemComponent<MapComponent>();
			this.method_1();
		}

		// Token: 0x060106B1 RID: 67249 RVA: 0x0022ABF3 File Offset: 0x00228DF3
		public override void Close()
		{
			base.Close();
			this.mapComponent_0 = null;
			if (this._pocketMap.Shown)
			{
				this._pocketMap.Close();
			}
			if (this._mapMarkerManager.Shown)
			{
				this._mapMarkerManager.Hide();
			}
		}

		// Token: 0x0400CA57 RID: 51799
		[CompilerGenerated]
		private Action<Item, bool> action_0;

		// Token: 0x0400CA58 RID: 51800
		[SerializeField]
		private PocketMap _pocketMap;

		// Token: 0x0400CA59 RID: 51801
		[SerializeField]
		private PocketMapMarkerManager _mapMarkerManager;

		// Token: 0x0400CA5A RID: 51802
		[SerializeField]
		private MapMarkerWindow _markerWindow;

		// Token: 0x0400CA5B RID: 51803
		[SerializeField]
		private GameObject _mapBlock;

		// Token: 0x0400CA5C RID: 51804
		[SerializeField]
		private GameObject _emptyBlock;

		// Token: 0x0400CA5D RID: 51805
		[SerializeField]
		private DropdownItemSelector _mapSelector;

		// Token: 0x0400CA5E RID: 51806
		private InventoryController inventoryController_0;

		// Token: 0x0400CA5F RID: 51807
		private MapComponent mapComponent_0;

		// Token: 0x0400CA60 RID: 51808
		private GClass3455 gclass3455_0;

		// Token: 0x02003844 RID: 14404
		public class GClass3805 : GClass3800<MapScreen>
		{
			// Token: 0x0601575E RID: 87902 RVA: 0x002618EA File Offset: 0x0025FAEA
			public GClass3805(MapScreen mapTab, InventoryController inventoryController, CompoundItem container) : base(mapTab)
			{
				this.InventoryController_0 = inventoryController;
				this.CompoundItem_0 = container;
			}

			// Token: 0x0601575F RID: 87903 RVA: 0x00261901 File Offset: 0x0025FB01
			public override void Show()
			{
				this.Gparam_0.Show(this.InventoryController_0, this.CompoundItem_0);
			}

			// Token: 0x04012360 RID: 74592
			[NonSerialized]
			public Profile Profile_0;

			// Token: 0x04012361 RID: 74593
			[NonSerialized]
			public InventoryController InventoryController_0;

			// Token: 0x04012362 RID: 74594
			[NonSerialized]
			public CompoundItem CompoundItem_0;
		}

		// Token: 0x02003845 RID: 14405
		[CompilerGenerated]
		[Serializable]
		public class Class3504
		{
			// Token: 0x06015762 RID: 87906 RVA: 0x0026192E File Offset: 0x0025FB2E
			public Item method_0(MapComponent x)
			{
				return x.Item;
			}

			// Token: 0x04012363 RID: 74595
			public static readonly MapScreen.Class3504 class3504_0 = new MapScreen.Class3504();

			// Token: 0x04012364 RID: 74596
			public static Func<MapComponent, Item> func_0;
		}
	}
}
