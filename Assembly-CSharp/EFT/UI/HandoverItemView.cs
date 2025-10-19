using System;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;

namespace EFT.UI
{
	// Token: 0x02001DDE RID: 7646
	public class HandoverItemView : BaseSelectableItemView
	{
		// Token: 0x0600EA4C RID: 59980 RVA: 0x005B9364 File Offset: 0x005B7564
		public static HandoverItemView Create(Item item, GClass3455 sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
		{
			HandoverItemView handoverItemView = ItemViewFactory.CreateFromPool<HandoverItemView>("handover_layout").method_38(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance);
			handoverItemView.Init();
			return handoverItemView;
		}

		// Token: 0x0600EA4D RID: 59981 RVA: 0x005B9394 File Offset: 0x005B7594
		public HandoverItemView method_38(Item item, GClass3455 sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
		{
			base.NewBaseSelectableItemView(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance);
			return this;
		}

		// Token: 0x0600EA4E RID: 59982 RVA: 0x0021486F File Offset: 0x00212A6F
		public override void SetAvailability(bool available, string tooltip)
		{
		}
	}
}
