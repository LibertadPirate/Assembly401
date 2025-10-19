using System;

namespace EFT.InventoryLogic
{
	// Token: 0x02001AD2 RID: 6866
	[Flags]
	public enum ETargetContainer
	{
		// Token: 0x0400A26D RID: 41581
		None = 1,
		// Token: 0x0400A26E RID: 41582
		Stash = 2,
		// Token: 0x0400A26F RID: 41583
		Equipment = 4,
		// Token: 0x0400A270 RID: 41584
		SortingTable = 8,
		// Token: 0x0400A271 RID: 41585
		All = 14
	}
}
