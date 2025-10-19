using System;
using EFT.InventoryLogic;

// Token: 0x02001A85 RID: 6789
public interface GInterface424 : IRaiseEvents, IRollback
{
	// Token: 0x17002342 RID: 9026
	// (get) Token: 0x0600CFBC RID: 53180
	Item Item { get; }

	// Token: 0x17002343 RID: 9027
	// (get) Token: 0x0600CFBD RID: 53181
	Item ResultItem { get; }

	// Token: 0x17002344 RID: 9028
	// (get) Token: 0x0600CFBE RID: 53182
	ItemAddress From { get; }
}
