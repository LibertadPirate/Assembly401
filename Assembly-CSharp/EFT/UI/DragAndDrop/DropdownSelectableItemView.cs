using System;
using EFT.InventoryLogic;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002020 RID: 8224
	public class DropdownSelectableItemView : SelectableItemView
	{
		// Token: 0x0600FF35 RID: 65333 RVA: 0x0060A3E8 File Offset: 0x006085E8
		public new static DropdownSelectableItemView Create(Item item, GClass3455 sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
		{
			return ItemViewFactory.CreateFromPool<DropdownSelectableItemView>("dropdown_selectable_layout").method_38(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance);
		}

		// Token: 0x0600FF36 RID: 65334 RVA: 0x0060A414 File Offset: 0x00608614
		public DropdownSelectableItemView method_38(Item item, GClass3455 sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
		{
			base.NewSelectableItemView(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance);
			base.Init();
			return this;
		}
	}
}
