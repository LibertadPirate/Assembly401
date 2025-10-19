using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x020013CB RID: 5067
public interface ICompleteItemsStorage
{
	// Token: 0x14000264 RID: 612
	// (add) Token: 0x0600A255 RID: 41557
	// (remove) Token: 0x0600A256 RID: 41558
	event Action<ICompleteItemsStorage> OnCompleteItemsCountChanged;

	// Token: 0x170017F9 RID: 6137
	// (get) Token: 0x0600A257 RID: 41559
	bool AnyItemsReady { get; }

	// Token: 0x170017FA RID: 6138
	// (get) Token: 0x0600A258 RID: 41560
	bool Fulfilled { get; }

	// Token: 0x170017FB RID: 6139
	// (get) Token: 0x0600A259 RID: 41561
	int CompleteItemsCount { get; }

	// Token: 0x170017FC RID: 6140
	// (get) Token: 0x0600A25A RID: 41562
	int EarliestCompleteTime { get; }

	// Token: 0x0600A25B RID: 41563
	void AddItem(string scheme, Item item);

	// Token: 0x0600A25C RID: 41564
	void SetItems(string scheme, IEnumerable<Item> items, int completeTime);

	// Token: 0x0600A25D RID: 41565
	int GetItemsCount(string scheme);

	// Token: 0x0600A25E RID: 41566
	int GetItemsLimit(string scheme);

	// Token: 0x0600A25F RID: 41567
	List<Item> GetItems(string scheme);

	// Token: 0x0600A260 RID: 41568
	ValueTuple<string, List<Item>> FindCompleteItems();

	// Token: 0x0600A261 RID: 41569
	void Clear(string scheme);

	// Token: 0x0600A262 RID: 41570
	void InitStorage(IEnumerable<ProductionBuildAbstractClass> schemes);

	// Token: 0x0600A263 RID: 41571
	void SetAdditionalProductionLimit(int additionalLimit);
}
