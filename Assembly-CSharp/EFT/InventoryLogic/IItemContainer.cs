using System;

namespace EFT.InventoryLogic
{
	// Token: 0x0200190E RID: 6414
	public interface IItemContainer
	{
		// Token: 0x0600C79B RID: 51099
		bool TryFindItem(string itemId, out Item item);
	}
}
