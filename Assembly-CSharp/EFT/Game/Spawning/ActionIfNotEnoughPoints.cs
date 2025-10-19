using System;

namespace EFT.Game.Spawning
{
	// Token: 0x02001BD0 RID: 7120
	public enum ActionIfNotEnoughPoints
	{
		// Token: 0x0400A5B3 RID: 42419
		ReturnFoundPoints,
		// Token: 0x0400A5B4 RID: 42420
		ReturnNothing,
		// Token: 0x0400A5B5 RID: 42421
		DuplicateIfAtLeastOne,
		// Token: 0x0400A5B6 RID: 42422
		FillWithDiscardedPointsAndDuplicates
	}
}
