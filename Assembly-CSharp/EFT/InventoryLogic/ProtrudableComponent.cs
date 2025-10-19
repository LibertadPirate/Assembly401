using System;

namespace EFT.InventoryLogic
{
	// Token: 0x020018EB RID: 6379
	public class ProtrudableComponent : GClass3379
	{
		// Token: 0x0600C6BB RID: 50875 RVA: 0x001FB265 File Offset: 0x001F9465
		public ProtrudableComponent(Item item) : base(item)
		{
		}

		// Token: 0x0600C6BC RID: 50876 RVA: 0x0054F4E8 File Offset: 0x0054D6E8
		public bool IsProtruding()
		{
			FoldableComponent itemComponent = this.Item.GetItemComponent<FoldableComponent>();
			return itemComponent == null || !itemComponent.Folded;
		}
	}
}
