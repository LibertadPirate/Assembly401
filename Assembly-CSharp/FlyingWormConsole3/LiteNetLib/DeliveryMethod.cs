using System;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000E08 RID: 3592
	public enum DeliveryMethod : byte
	{
		// Token: 0x0400610B RID: 24843
		Unreliable = 4,
		// Token: 0x0400610C RID: 24844
		ReliableUnordered = 0,
		// Token: 0x0400610D RID: 24845
		Sequenced,
		// Token: 0x0400610E RID: 24846
		ReliableOrdered,
		// Token: 0x0400610F RID: 24847
		ReliableSequenced
	}
}
