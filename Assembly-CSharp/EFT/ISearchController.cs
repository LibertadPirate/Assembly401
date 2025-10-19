using System;
using EFT.InventoryLogic;

namespace EFT
{
	// Token: 0x020011B4 RID: 4532
	public interface ISearchController
	{
		// Token: 0x06008E80 RID: 36480
		bool IsSearched(SearchableItemItemClass item);

		// Token: 0x06008E81 RID: 36481
		bool ContainsUnknownItems(SearchableItemItemClass item);

		// Token: 0x06008E82 RID: 36482
		bool IsItemKnown(Item item, ItemAddress itemAddress = null);

		// Token: 0x06008E83 RID: 36483
		bool TryFindChangedContainer(ItemAddress address, out GClass1802 changedContainer);

		// Token: 0x06008E84 RID: 36484
		EObserverItemState GetObserverItemState(Item item, ItemAddress address);
	}
}
