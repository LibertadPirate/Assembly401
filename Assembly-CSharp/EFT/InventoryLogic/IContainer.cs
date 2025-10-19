using System;
using System.Collections.Generic;

namespace EFT.InventoryLogic
{
	// Token: 0x0200190F RID: 6415
	public interface IContainer : IItemContainer
	{
		// Token: 0x17002069 RID: 8297
		// (get) Token: 0x0600C79C RID: 51100
		string ID { get; }

		// Token: 0x1700206A RID: 8298
		// (get) Token: 0x0600C79D RID: 51101
		ItemFilter[] Filters { get; }

		// Token: 0x1700206B RID: 8299
		// (get) Token: 0x0600C79E RID: 51102
		Item ParentItem { get; }

		// Token: 0x1700206C RID: 8300
		// (get) Token: 0x0600C79F RID: 51103
		EParentMergeType MergeContainerWithChildren { get; }

		// Token: 0x1700206D RID: 8301
		// (get) Token: 0x0600C7A0 RID: 51104
		IEnumerable<Item> Items { get; }

		// Token: 0x0600C7A1 RID: 51105
		ItemAddress CreateItemAddress(GClass1950 descriptor);

		// Token: 0x0600C7A2 RID: 51106
		bool CheckCompatibility(Item item);

		// Token: 0x0600C7A3 RID: 51107
		int GetHashSum();

		// Token: 0x0600C7A4 RID: 51108
		bool TryFindLocationForItem(Item item, out ItemAddress location);
	}
}
