using System;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000E18 RID: 3608
	[Flags]
	public enum ConnectionState : byte
	{
		// Token: 0x0400618E RID: 24974
		Outgoing = 2,
		// Token: 0x0400618F RID: 24975
		Connected = 4,
		// Token: 0x04006190 RID: 24976
		ShutdownRequested = 8,
		// Token: 0x04006191 RID: 24977
		Disconnected = 16,
		// Token: 0x04006192 RID: 24978
		Any = 14
	}
}
