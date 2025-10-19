using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x02001A41 RID: 6721
public interface GInterface416
{
	// Token: 0x0600CD52 RID: 52562
	IEnumerable<DestroyedItemsStruct> GetItemsOverDiscardLimit(Item item);

	// Token: 0x0600CD53 RID: 52563
	bool HasDiscardLimit(Item item, out int limit);

	// Token: 0x0600CD54 RID: 52564
	void SubtractFromDiscardLimits(Item rootItem, IEnumerable<DestroyedItemsStruct> destroyedItems);

	// Token: 0x0600CD55 RID: 52565
	void AddDiscardLimits(Item item, IEnumerable<DestroyedItemsStruct> destroyedItems);

	// Token: 0x0600CD56 RID: 52566
	void ResetDiscardLimits();
}
