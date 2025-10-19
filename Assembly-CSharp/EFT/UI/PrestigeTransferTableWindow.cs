using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E76 RID: 7798
	public class PrestigeTransferTableWindow : Window<GClass3829>, GClass3455.ISelectionContext
	{
		// Token: 0x140003E9 RID: 1001
		// (add) Token: 0x0600F0AE RID: 61614 RVA: 0x005D42D0 File Offset: 0x005D24D0
		// (remove) Token: 0x0600F0AF RID: 61615 RVA: 0x005D4308 File Offset: 0x005D2508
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

		// Token: 0x170028ED RID: 10477
		// (get) Token: 0x0600F0B0 RID: 61616 RVA: 0x00219765 File Offset: 0x00217965
		public bool IsVisible
		{
			get
			{
				return this.Open;
			}
		}

		// Token: 0x0600F0B1 RID: 61617 RVA: 0x005D4340 File Offset: 0x005D2540
		public void Show(GClass3461 itemContext, InventoryController inventoryController, ItemUiContext uiContext, Action closeAction, GClass3455.ISelectionContext source, GClass2661.GClass2662.GClass2663 stashConfig)
		{
			base.Show();
			this.action_1 = closeAction;
			this.iselectionContext_0 = source;
			this.gclass2663_0 = stashConfig;
			StashItemClass stashItemClass = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(null);
			new TraderControllerClass(stashItemClass, "fakeProfileId", "fakeItemControllerTransferFitItems", true, EOwnerType.Profile);
			this.method_2(stashItemClass, inventoryController.Inventory.Stash.Grid.ItemCollection);
			StashItemClass stash = inventoryController.Inventory.Stash;
			GClass3461 parentContext = itemContext.CreatePlayerSideChild(stash, true);
			this._grid.Show(this.stashGridClass, parentContext, inventoryController, uiContext, null, true);
		}

		// Token: 0x0600F0B2 RID: 61618 RVA: 0x005D43DC File Offset: 0x005D25DC
		public void method_2(StashItemClass fakeStash, GClass3120 items)
		{
			this.int_0 += this._gridSize.y;
			this.stashGridClass = new GClass3116("transferGrid", this._gridSize.x, this.int_0, true, false, Array.Empty<ItemFilter>(), fakeStash, false);
			bool flag = false;
			foreach (KeyValuePair<Item, LocationInGrid> keyValuePair in items)
			{
				Item item;
				LocationInGrid locationInGrid;
				keyValuePair.Deconstruct(out item, out locationInGrid);
				Item item2 = item;
				if (this.gclass2663_0.Filters.Contains(item2.Template) && this.stashGridClass.AddAnywhere(item2, EErrorHandlingType.Ignore).Error is StashGridClass.GClass1544)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				this.method_2(fakeStash, items);
			}
		}

		// Token: 0x0600F0B3 RID: 61619 RVA: 0x0021976D File Offset: 0x0021796D
		public bool IsActive(ItemContextAbstractClass context, out string tooltip)
		{
			return this.iselectionContext_0.IsActive(context, out tooltip);
		}

		// Token: 0x0600F0B4 RID: 61620 RVA: 0x0021977C File Offset: 0x0021797C
		public bool IsSelected(Item item)
		{
			return this.iselectionContext_0.IsSelected(item);
		}

		// Token: 0x0600F0B5 RID: 61621 RVA: 0x0021978A File Offset: 0x0021798A
		public void ToggleSelection(GClass3455 context)
		{
			this.iselectionContext_0.ToggleSelection(context);
		}

		// Token: 0x0600F0B6 RID: 61622 RVA: 0x00219798 File Offset: 0x00217998
		public override void Close()
		{
			base.Close();
			Action action = this.action_1;
			if (action != null)
			{
				action();
			}
			this._grid.Close();
		}

		// Token: 0x0400B77B RID: 46971
		[CompilerGenerated]
		private Action<Item, bool> action_0;

		// Token: 0x0400B77C RID: 46972
		[SerializeField]
		private GridView _grid;

		// Token: 0x0400B77D RID: 46973
		[SerializeField]
		private Vector2Int _gridSize = new Vector2Int(14, 14);

		// Token: 0x0400B77E RID: 46974
		private StashGridClass stashGridClass;

		// Token: 0x0400B77F RID: 46975
		private GClass3455.ISelectionContext iselectionContext_0;

		// Token: 0x0400B780 RID: 46976
		private GClass2661.GClass2662.GClass2663 gclass2663_0;

		// Token: 0x0400B781 RID: 46977
		private Action action_1;

		// Token: 0x0400B782 RID: 46978
		private int int_0;
	}
}
