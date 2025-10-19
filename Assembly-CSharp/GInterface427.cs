using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001A88 RID: 6792
public interface GInterface427 : IRaiseEvents, IRollback
{
	// Token: 0x17002349 RID: 9033
	// (get) Token: 0x0600CFC4 RID: 53188
	[CanBeNull]
	ItemAddress From { get; }

	// Token: 0x1700234A RID: 9034
	// (get) Token: 0x0600CFC5 RID: 53189
	[CanBeNull]
	ItemAddress To { get; }

	// Token: 0x1700234B RID: 9035
	// (get) Token: 0x0600CFC6 RID: 53190
	bool ItemsDestroyRequired { get; }

	// Token: 0x1700234C RID: 9036
	// (get) Token: 0x0600CFC7 RID: 53191
	bool DestroysMainItem { get; }

	// Token: 0x1700234D RID: 9037
	// (get) Token: 0x0600CFC8 RID: 53192
	IEnumerable<DestroyedItemsStruct> ItemsToDestroy { get; }
}
