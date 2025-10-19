using System;

namespace EFT.Interactive
{
	// Token: 0x02001D16 RID: 7446
	[Flags]
	public enum EVolumeRelationsMask
	{
		// Token: 0x0400AC37 RID: 44087
		Self = 1,
		// Token: 0x0400AC38 RID: 44088
		Connected = 2,
		// Token: 0x0400AC39 RID: 44089
		NotRelative = 4,
		// Token: 0x0400AC3A RID: 44090
		Vertical = 8,
		// Token: 0x0400AC3B RID: 44091
		Isolated = 16,
		// Token: 0x0400AC3C RID: 44092
		Stairs = 32
	}
}
