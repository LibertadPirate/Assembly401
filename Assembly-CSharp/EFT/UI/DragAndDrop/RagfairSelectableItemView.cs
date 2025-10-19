using System;
using EFT.InventoryLogic;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200202F RID: 8239
	public class RagfairSelectableItemView : SelectableItemView
	{
		// Token: 0x0601004B RID: 65611 RVA: 0x0060E640 File Offset: 0x0060C840
		public new static RagfairSelectableItemView Create(Item item, GClass3455 sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
		{
			RagfairSelectableItemView ragfairSelectableItemView = (RagfairSelectableItemView)ItemViewFactory.CreateFromPool<RagfairSelectableItemView>("ragfair_selectable_layout").NewSelectableItemView(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance);
			ragfairSelectableItemView.Init();
			return ragfairSelectableItemView;
		}

		// Token: 0x0601004C RID: 65612 RVA: 0x00225BF7 File Offset: 0x00223DF7
		public override void SetAvailability(bool available, string tooltip)
		{
			base.SelectedMarkBack.gameObject.SetActive(available);
			base.SetAvailability(available, tooltip);
		}
	}
}
