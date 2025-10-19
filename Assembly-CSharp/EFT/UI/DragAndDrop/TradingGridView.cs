using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;
using EFT.Trading;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002012 RID: 8210
	[UsedImplicitly]
	public class TradingGridView : GridView
	{
		// Token: 0x1400043F RID: 1087
		// (add) Token: 0x0600FEBC RID: 65212 RVA: 0x00608898 File Offset: 0x00606A98
		// (remove) Token: 0x0600FEBD RID: 65213 RVA: 0x006088D0 File Offset: 0x00606AD0
		public event Action OnFilterChanged
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600FEBE RID: 65214 RVA: 0x00608908 File Offset: 0x00606B08
		public void Show(StashGridClass grid, ItemContextAbstractClass sourceContext, TraderAssortmentControllerClass assortment, InventoryController inventoryController, ItemUiContext itemUiContext)
		{
			this.Grid = grid;
			this.method_14(grid.Items, assortment);
			base.FilterPanel.PreInit(this.traderAssortmentControllerClass, null);
			base.Show(this.Grid, sourceContext, inventoryController, itemUiContext, null, false);
			this.method_15();
		}

		// Token: 0x0600FEBF RID: 65215 RVA: 0x00608954 File Offset: 0x00606B54
		public void Show(IEnumerable<Item> items, ItemContextAbstractClass sourceContext, TraderAssortmentControllerClass assortment, InventoryController inventoryController, ItemUiContext itemUiContext, bool raiseEvents)
		{
			this.method_14(items, assortment);
			this.stashItemClass = (StashItemClass)assortment.TraderController.RootItem;
			base.FilterPanel.PreInit(this.traderAssortmentControllerClass, this.ienumerable_0);
			base.FilterPanel.Show();
			this.method_17();
			if (raiseEvents && base.FilterPanel.RememberChoice)
			{
				this.method_18();
			}
			base.Show(this.Grid, sourceContext, inventoryController, itemUiContext, null, false);
			this.method_15();
		}

		// Token: 0x0600FEC0 RID: 65216 RVA: 0x002246C3 File Offset: 0x002228C3
		public void method_14(IEnumerable<Item> items, TraderAssortmentControllerClass assortment)
		{
			this.ienumerable_0 = items;
			this.traderAssortmentControllerClass = assortment;
			base.FilterPanel.CurrentFilterChanged += this.method_16;
			base.FilterPanel.CurrentFilterChanged += this.method_18;
		}

		// Token: 0x0600FEC1 RID: 65217 RVA: 0x00224701 File Offset: 0x00222901
		public void method_15()
		{
			if (!base.FilterPanel.RememberChoice)
			{
				base.FilterPanel.RememberChoice = true;
			}
			this.method_19();
		}

		// Token: 0x0600FEC2 RID: 65218 RVA: 0x00224722 File Offset: 0x00222922
		public void method_16()
		{
			this.method_17();
			base.MagnifyIfPossible();
		}

		// Token: 0x0600FEC3 RID: 65219 RVA: 0x006089D8 File Offset: 0x00606BD8
		public void method_17()
		{
			if (this.stashItemClass == null)
			{
				return;
			}
			this.Grid = new GClass3116("hideout", 10, 25, true, false, Array.Empty<ItemFilter>(), this.stashItemClass, false);
			List<Item> list = GClass3381.Sort((base.FilterPanel != null) ? base.FilterPanel.GetFilteredItems(this.ienumerable_0) : this.ienumerable_0);
			foreach (Item item in list)
			{
				this.Grid.AddAnywhere(item, EErrorHandlingType.Log);
			}
			foreach (ItemView itemView in this.ItemViews.Values)
			{
				if (list.Contains(itemView.Item))
				{
					itemView.gameObject.SetActive(true);
					LocationInGrid locationInGrid = this.Grid.ItemCollection[itemView.Item];
					if (itemView.ItemRotation != locationInGrid.r)
					{
						itemView.Rotate();
					}
					base.SetItemViewPosition(itemView, this.Grid.ItemCollection[itemView.Item]);
				}
				else
				{
					itemView.gameObject.SetActive(false);
				}
			}
		}

		// Token: 0x0600FEC4 RID: 65220 RVA: 0x00608B48 File Offset: 0x00606D48
		public override void PrepareItems()
		{
			if (base.FilterPanel == null)
			{
				return;
			}
			foreach (Item item in this.ienumerable_0)
			{
				base.FilterPanel.RegisterItem(item);
			}
		}

		// Token: 0x0600FEC5 RID: 65221 RVA: 0x00224730 File Offset: 0x00222930
		public void method_18()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600FEC6 RID: 65222 RVA: 0x00608BAC File Offset: 0x00606DAC
		public void method_19()
		{
			TraderAssortmentControllerClass traderAssortmentControllerClass = this.traderAssortmentControllerClass;
			HashSet<Item> hashSet;
			if (((traderAssortmentControllerClass != null) ? traderAssortmentControllerClass.CurrentRequisites : null) == null)
			{
				hashSet = null;
			}
			else
			{
				TraderAssortmentControllerClass traderAssortmentControllerClass2 = this.traderAssortmentControllerClass;
				IEnumerable<Item> collection;
				if (traderAssortmentControllerClass2 != null)
				{
					if ((collection = traderAssortmentControllerClass2.CurrentRequisites.SelectMany(new Func<GClass2571, IEnumerable<TradingItemReference>>(TradingGridView.Class3346.class3346_0.method_0)).Select(new Func<TradingItemReference, Item>(TradingGridView.Class3346.class3346_0.method_1))) != null)
					{
						goto IL_7A;
					}
				}
				collection = Array.Empty<Item>();
				IL_7A:
				hashSet = new HashSet<Item>(collection);
			}
			HashSet<Item> hashSet2 = hashSet;
			foreach (ItemView itemView in this.ItemViews.Values)
			{
				((TradingItemView)itemView).SetPrepareBorder(hashSet2 != null && hashSet2.Contains(itemView.Item));
			}
		}

		// Token: 0x0600FEC7 RID: 65223 RVA: 0x00224742 File Offset: 0x00222942
		public override bool CanAccept(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, out GStruct153 operation)
		{
			if (base.SourceContext.ViewType == EItemViewType.TradingTrader)
			{
				operation = default(GStruct153);
				return false;
			}
			return base.CanAccept(itemContext, targetItemContext, out operation);
		}

		// Token: 0x0600FEC8 RID: 65224 RVA: 0x00224764 File Offset: 0x00222964
		public override Color GetHighlightColor(ItemContextClass itemContext, GStruct153 possibleOperation, ItemContextAbstractClass targetItemContext)
		{
			if (base.SourceContext.ViewType == EItemViewType.TradingTrader)
			{
				return GridView.InvalidOperationColor;
			}
			return base.GetHighlightColor(itemContext, possibleOperation, targetItemContext);
		}

		// Token: 0x0600FEC9 RID: 65225 RVA: 0x00224783 File Offset: 0x00222983
		public void ClearFilterChoice()
		{
			if (base.FilterPanel != null)
			{
				base.FilterPanel.ClearChoice();
			}
		}

		// Token: 0x0600FECA RID: 65226 RVA: 0x00608C9C File Offset: 0x00606E9C
		public override void Close()
		{
			if (base.FilterPanel != null)
			{
				base.FilterPanel.CurrentFilterChanged -= this.method_16;
				base.FilterPanel.CurrentFilterChanged -= this.method_18;
				base.FilterPanel.Close();
			}
			base.Close();
		}

		// Token: 0x0400C3A3 RID: 50083
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400C3A4 RID: 50084
		private TraderAssortmentControllerClass traderAssortmentControllerClass;

		// Token: 0x0400C3A5 RID: 50085
		private StashItemClass stashItemClass;

		// Token: 0x0400C3A6 RID: 50086
		private IEnumerable<Item> ienumerable_0;

		// Token: 0x02003770 RID: 14192
		[CompilerGenerated]
		[Serializable]
		public class Class3346
		{
			// Token: 0x060154DC RID: 87260 RVA: 0x0025FAB1 File Offset: 0x0025DCB1
			public IEnumerable<TradingItemReference> method_0(GClass2571 x)
			{
				return x.PreparedItems;
			}

			// Token: 0x060154DD RID: 87261 RVA: 0x0025FAB9 File Offset: 0x0025DCB9
			public Item method_1(TradingItemReference x)
			{
				return x.Item;
			}

			// Token: 0x040120A0 RID: 73888
			public static readonly TradingGridView.Class3346 class3346_0 = new TradingGridView.Class3346();

			// Token: 0x040120A1 RID: 73889
			public static Func<GClass2571, IEnumerable<TradingItemReference>> func_0;

			// Token: 0x040120A2 RID: 73890
			public static Func<TradingItemReference, Item> func_1;
		}
	}
}
