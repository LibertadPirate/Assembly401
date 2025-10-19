using System;

namespace EFT.SynchronizableObjects
{
	// Token: 0x020015B8 RID: 5560
	public enum ETripwireState
	{
		// Token: 0x04008E48 RID: 36424
		None,
		// Token: 0x04008E49 RID: 36425
		Wait,
		// Token: 0x04008E4A RID: 36426
		Active,
		// Token: 0x04008E4B RID: 36427
		Exploding,
		// Token: 0x04008E4C RID: 36428
		Exploded,
		// Token: 0x04008E4D RID: 36429
		Inert
	}
}
