using System;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000DFE RID: 3582
	public enum DisconnectReason
	{
		// Token: 0x040060E6 RID: 24806
		ConnectionFailed,
		// Token: 0x040060E7 RID: 24807
		Timeout,
		// Token: 0x040060E8 RID: 24808
		HostUnreachable,
		// Token: 0x040060E9 RID: 24809
		NetworkUnreachable,
		// Token: 0x040060EA RID: 24810
		RemoteConnectionClose,
		// Token: 0x040060EB RID: 24811
		DisconnectPeerCalled,
		// Token: 0x040060EC RID: 24812
		ConnectionRejected,
		// Token: 0x040060ED RID: 24813
		InvalidProtocol,
		// Token: 0x040060EE RID: 24814
		UnknownHost,
		// Token: 0x040060EF RID: 24815
		Reconnect,
		// Token: 0x040060F0 RID: 24816
		PeerToPeerConnection
	}
}
