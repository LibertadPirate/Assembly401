using System;
using EFT.InventoryLogic;

// Token: 0x02001868 RID: 6248
public interface GInterface376 : IEffect, GInterface330, GInterface331, GInterface334
{
	// Token: 0x17001F29 RID: 7977
	// (get) Token: 0x0600C3A5 RID: 50085
	Item MedItem { get; }

	// Token: 0x17001F2A RID: 7978
	// (get) Token: 0x0600C3A6 RID: 50086
	float Amount { get; }

	// Token: 0x17001F2B RID: 7979
	// (get) Token: 0x0600C3A7 RID: 50087
	bool NoMove { get; }
}
