using System;
using System.Net;
using System.Net.Sockets;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E11 RID: 3601
public class Class939
{
	// Token: 0x06006F42 RID: 28482 RVA: 0x001C2341 File Offset: 0x001C0541
	public Class939(GClass1476 manager)
	{
		this.DataReader = new GClass1483(manager, this);
	}

	// Token: 0x0400612D RID: 24877
	public Class939 Next;

	// Token: 0x0400612E RID: 24878
	public Class939.EType Type;

	// Token: 0x0400612F RID: 24879
	public GClass1477 Peer;

	// Token: 0x04006130 RID: 24880
	public IPEndPoint RemoteEndPoint;

	// Token: 0x04006131 RID: 24881
	public object UserData;

	// Token: 0x04006132 RID: 24882
	public int Latency;

	// Token: 0x04006133 RID: 24883
	public SocketError ErrorCode;

	// Token: 0x04006134 RID: 24884
	public DisconnectReason DisconnectReason;

	// Token: 0x04006135 RID: 24885
	public GClass1470 ConnectionRequest;

	// Token: 0x04006136 RID: 24886
	public DeliveryMethod DeliveryMethod;

	// Token: 0x04006137 RID: 24887
	public readonly GClass1483 DataReader;

	// Token: 0x020027E3 RID: 10211
	public enum EType
	{
		// Token: 0x0400E6E5 RID: 59109
		Connect,
		// Token: 0x0400E6E6 RID: 59110
		Disconnect,
		// Token: 0x0400E6E7 RID: 59111
		Receive,
		// Token: 0x0400E6E8 RID: 59112
		ReceiveUnconnected,
		// Token: 0x0400E6E9 RID: 59113
		Error,
		// Token: 0x0400E6EA RID: 59114
		ConnectionLatencyUpdated,
		// Token: 0x0400E6EB RID: 59115
		Broadcast,
		// Token: 0x0400E6EC RID: 59116
		ConnectionRequest,
		// Token: 0x0400E6ED RID: 59117
		MessageDelivered
	}
}
