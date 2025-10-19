using System;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000E13 RID: 3603
	public enum PacketProperty : byte
	{
		// Token: 0x04006169 RID: 24937
		Unreliable,
		// Token: 0x0400616A RID: 24938
		Channeled,
		// Token: 0x0400616B RID: 24939
		Ack,
		// Token: 0x0400616C RID: 24940
		Ping,
		// Token: 0x0400616D RID: 24941
		Pong,
		// Token: 0x0400616E RID: 24942
		ConnectRequest,
		// Token: 0x0400616F RID: 24943
		ConnectAccept,
		// Token: 0x04006170 RID: 24944
		Disconnect,
		// Token: 0x04006171 RID: 24945
		UnconnectedMessage,
		// Token: 0x04006172 RID: 24946
		MtuCheck,
		// Token: 0x04006173 RID: 24947
		MtuOk,
		// Token: 0x04006174 RID: 24948
		Broadcast,
		// Token: 0x04006175 RID: 24949
		Merged,
		// Token: 0x04006176 RID: 24950
		ShutdownOk,
		// Token: 0x04006177 RID: 24951
		PeerNotFound,
		// Token: 0x04006178 RID: 24952
		InvalidProtocol,
		// Token: 0x04006179 RID: 24953
		NatMessage,
		// Token: 0x0400617A RID: 24954
		Empty
	}
}
