using System;

namespace EFT.Interactive
{
	// Token: 0x02001CFC RID: 7420
	[Flags]
	public enum EDoorState : byte
	{
		// Token: 0x0400AB8B RID: 43915
		None = 0,
		// Token: 0x0400AB8C RID: 43916
		Locked = 1,
		// Token: 0x0400AB8D RID: 43917
		Shut = 2,
		// Token: 0x0400AB8E RID: 43918
		Open = 4,
		// Token: 0x0400AB8F RID: 43919
		Interacting = 8,
		// Token: 0x0400AB90 RID: 43920
		Breaching = 16
	}
}
