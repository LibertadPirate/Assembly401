using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x02001A87 RID: 6791
public interface IDestroyResult : IRaiseEvents, IRollback
{
	// Token: 0x17002346 RID: 9030
	// (get) Token: 0x0600CFC0 RID: 53184
	bool ItemsDestroyRequired { get; }

	// Token: 0x17002347 RID: 9031
	// (get) Token: 0x0600CFC1 RID: 53185
	bool DestroysMainItem { get; }

	// Token: 0x17002348 RID: 9032
	// (get) Token: 0x0600CFC2 RID: 53186
	IEnumerable<DestroyedItemsStruct> ItemsToDestroy { get; }

	// Token: 0x0600CFC3 RID: 53187
	bool Contains(Item item, out DestroyedItemsStruct numberToDestroy);
}
