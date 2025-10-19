using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002014 RID: 8212
	[UsedImplicitly]
	public class GeneratedGridsView : ContainedGridsView
	{
		// Token: 0x0600FED1 RID: 65233 RVA: 0x00608D98 File Offset: 0x00606F98
		public override void Show(CompoundItem compoundItem, ItemContextAbstractClass itemContext, TraderControllerClass itemController, FilterPanel filterPanel, ItemUiContext itemUiContext, bool magnify = false)
		{
			GridView[] gridViews = Array.ConvertAll<StashGridClass, GridView>(compoundItem.Grids, new Converter<StashGridClass, GridView>(this.method_0));
			base.Show(compoundItem, itemContext, gridViews, Array.Empty<SlotView>(), itemController, filterPanel, itemUiContext, magnify);
		}

		// Token: 0x0600FED3 RID: 65235 RVA: 0x002247FA File Offset: 0x002229FA
		[CompilerGenerated]
		public GridView method_0(StashGridClass grid)
		{
			return UnityEngine.Object.Instantiate<GridView>(this._gridViewTemplate, base.transform, false);
		}

		// Token: 0x0400C3A8 RID: 50088
		[SerializeField]
		private GridView _gridViewTemplate;
	}
}
