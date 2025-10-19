using System;
using EFT.InventoryLogic;
using JetBrains.Annotations;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002022 RID: 8226
	[UsedImplicitly]
	public class FastAccessGrenadeGridItemView : GridItemView
	{
		// Token: 0x0600FF40 RID: 65344 RVA: 0x0060A440 File Offset: 0x00608640
		public static FastAccessGrenadeGridItemView Create(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, [CanBeNull] FilterPanel filterPanel, [CanBeNull] global::IContainer container, [CanBeNull] ItemUiContext itemUiContext, InsuranceCompanyClass insurance, int grenadeCount)
		{
			return ItemViewFactory.CreateFromPool<FastAccessGrenadeGridItemView>("fast_access_grenade_view_layout").method_37(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance, grenadeCount);
		}

		// Token: 0x0600FF41 RID: 65345 RVA: 0x0060A46C File Offset: 0x0060866C
		public FastAccessGrenadeGridItemView method_37(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, [CanBeNull] FilterPanel filterPanel, [CanBeNull] global::IContainer container, [CanBeNull] ItemUiContext itemUiContext, InsuranceCompanyClass insurance, int grenadeCount)
		{
			base.NewGridItemView(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance, null);
			this.int_0 = grenadeCount;
			base.Init();
			return this;
		}

		// Token: 0x0600FF42 RID: 65346 RVA: 0x00224D81 File Offset: 0x00222F81
		public override void SetItemValue(GridItemView.EItemValueFormat format, bool display, string color, object arg1, object arg2 = null, string color2 = null)
		{
			base.UpdateItemValue(this.int_0.ToString());
		}

		// Token: 0x0600FF43 RID: 65347 RVA: 0x00224D94 File Offset: 0x00222F94
		public override void SetItemBinding(EBoundItem? slotName)
		{
		}

		// Token: 0x0400C3DD RID: 50141
		private int int_0;
	}
}
