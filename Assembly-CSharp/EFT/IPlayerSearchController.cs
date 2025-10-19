using System;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;

namespace EFT
{
	// Token: 0x020011B3 RID: 4531
	public interface IPlayerSearchController : ISearchController
	{
		// Token: 0x14000214 RID: 532
		// (add) Token: 0x06008E71 RID: 36465
		// (remove) Token: 0x06008E72 RID: 36466
		event Action<Item> OnItemFound;

		// Token: 0x14000215 RID: 533
		// (add) Token: 0x06008E73 RID: 36467
		// (remove) Token: 0x06008E74 RID: 36468
		event Action<SearchableItemItemClass> OnItemSearched;

		// Token: 0x14000216 RID: 534
		// (add) Token: 0x06008E75 RID: 36469
		// (remove) Token: 0x06008E76 RID: 36470
		event Action OnItemFullySearchedEvent;

		// Token: 0x170015A7 RID: 5543
		// (get) Token: 0x06008E77 RID: 36471
		MongoID ProfileId { get; }

		// Token: 0x170015A8 RID: 5544
		// (get) Token: 0x06008E78 RID: 36472
		bool CanSearch { get; }

		// Token: 0x170015A9 RID: 5545
		// (get) Token: 0x06008E79 RID: 36473
		GInterface155<SearchContentOperation> SearchOperations { get; }

		// Token: 0x06008E7A RID: 36474
		void SetItemAsSearched<TItem>(TItem item) where TItem : SearchableItemItemClass, GInterface171;

		// Token: 0x06008E7B RID: 36475
		void SetItemAsKnown(Item item, bool raiseEvents);

		// Token: 0x06008E7C RID: 36476
		bool CanStartNewSearchOperation();

		// Token: 0x06008E7D RID: 36477
		void StopSearching(MongoID itemId);

		// Token: 0x06008E7E RID: 36478
		void SearchContents(SearchableItemItemClass searchableItem);

		// Token: 0x06008E7F RID: 36479
		void OnItemFullySearched();
	}
}
