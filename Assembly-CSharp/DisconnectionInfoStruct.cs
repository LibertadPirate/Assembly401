using System;
using System.Net.Sockets;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000DFF RID: 3583
public struct DisconnectionInfoStruct
{
	// Token: 0x040060F1 RID: 24817
	public DisconnectReason Reason;

	// Token: 0x040060F2 RID: 24818
	public SocketError SocketErrorCode;

	// Token: 0x040060F3 RID: 24819
	public GClass1483 AdditionalData;
}
