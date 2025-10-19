using System;

namespace EFT.Interactive
{
	// Token: 0x02001CA7 RID: 7335
	public enum EExfiltrationStatus : byte
	{
		// Token: 0x0400A981 RID: 43393
		NotPresent = 1,
		// Token: 0x0400A982 RID: 43394
		UncompleteRequirements,
		// Token: 0x0400A983 RID: 43395
		Countdown,
		// Token: 0x0400A984 RID: 43396
		RegularMode,
		// Token: 0x0400A985 RID: 43397
		Pending,
		// Token: 0x0400A986 RID: 43398
		AwaitsManualActivation,
		// Token: 0x0400A987 RID: 43399
		Hidden
	}
}
