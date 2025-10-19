using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002003 RID: 8195
	public abstract class ContainedGridsView : UIElement
	{
		// Token: 0x17002A3F RID: 10815
		// (get) Token: 0x0600FDE3 RID: 64995 RVA: 0x00223CFA File Offset: 0x00221EFA
		// (set) Token: 0x0600FDE4 RID: 64996 RVA: 0x00223D02 File Offset: 0x00221F02
		public GridView[] GridViews { get; set; }

		// Token: 0x17002A40 RID: 10816
		// (get) Token: 0x0600FDE5 RID: 64997 RVA: 0x00223D0B File Offset: 0x00221F0B
		// (set) Token: 0x0600FDE6 RID: 64998 RVA: 0x00223D13 File Offset: 0x00221F13
		public SlotView[] SlotViews { get; set; }

		// Token: 0x0600FDE7 RID: 64999 RVA: 0x0060490C File Offset: 0x00602B0C
		[CanBeNull]
		public static ContainedGridsView CreateGrids(Item item, ContainedGridsView containedGridsTemplate)
		{
			GridLayoutComponent itemComponent = item.GetItemComponent<GridLayoutComponent>();
			return UnityEngine.Object.Instantiate<ContainedGridsView>((itemComponent != null) ? CacheResourcesPopAbstractClass.Pop<ContainedGridsView>("UI/Rig Layouts/" + itemComponent.Template.LayoutName) : containedGridsTemplate);
		}

		// Token: 0x0600FDE8 RID: 65000
		public abstract void Show(CompoundItem compoundItem, ItemContextAbstractClass itemContext, TraderControllerClass itemController, FilterPanel filterPanel, ItemUiContext itemUiContext, bool magnify = false);

		// Token: 0x0600FDE9 RID: 65001 RVA: 0x00604948 File Offset: 0x00602B48
		public void Show(CompoundItem compoundItem, ItemContextAbstractClass itemContext, GridView[] gridViews, SlotView[] slotViews, TraderControllerClass itemController, FilterPanel filterPanel, ItemUiContext itemUiContext, bool magnify = false)
		{
			this.UI.Dispose();
			this.GridViews = gridViews;
			this.SlotViews = slotViews;
			StashGridClass[] array = compoundItem.Containers.OfType<StashGridClass>().ToArray<StashGridClass>();
			Slot[] array2 = compoundItem.Containers.OfType<Slot>().ToArray<Slot>();
			int num = 0;
			while (num < gridViews.Length && num < array.Length)
			{
				gridViews[num].Show(array[num], itemContext, itemController, itemUiContext, filterPanel, magnify);
				this.UI.AddDisposable<GridView>(gridViews[num]);
				num++;
			}
			int num2 = 0;
			while (num2 < slotViews.Length && num2 < array2.Length)
			{
				slotViews[num2].Show(array2[num2], itemContext, itemController, itemUiContext, null, null, false);
				this.UI.AddDisposable<SlotView>(slotViews[num2]);
				num2++;
			}
			base.ShowGameObject();
		}

		// Token: 0x0600FDEA RID: 65002 RVA: 0x00223D1C File Offset: 0x00221F1C
		public ContainedGridsView()
		{
		}

		// Token: 0x0400C32E RID: 49966
		[CompilerGenerated]
		private GridView[] gridView_0;

		// Token: 0x0400C32F RID: 49967
		[CompilerGenerated]
		private SlotView[] slotView_0;
	}
}
