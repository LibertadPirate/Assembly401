using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x020012E0 RID: 4832
public class GClass2364
{
	// Token: 0x06009C1D RID: 39965 RVA: 0x001DF87F File Offset: 0x001DDA7F
	public GClass2364(Dictionary<Item, int> itemsToHandover, List<GClass2358> itemReferences)
	{
		this.ItemsToHandover = itemsToHandover;
		this.ItemReferences = itemReferences;
	}

	// Token: 0x04007E87 RID: 32391
	public readonly Dictionary<Item, int> ItemsToHandover;

	// Token: 0x04007E88 RID: 32392
	public readonly List<GClass2358> ItemReferences;
}
