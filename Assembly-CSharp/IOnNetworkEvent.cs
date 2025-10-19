using System;
using System.Net;
using System.Net.Sockets;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E00 RID: 3584
public interface IOnNetworkEvent
{
	// Token: 0x06006EF1 RID: 28401
	void OnPeerConnected(GClass1477 peer);

	// Token: 0x06006EF2 RID: 28402
	void OnPeerDisconnected(GClass1477 peer, DisconnectionInfoStruct disconnectInfo);

	// Token: 0x06006EF3 RID: 28403
	void OnNetworkError(IPEndPoint endPoint, SocketError socketError);

	// Token: 0x06006EF4 RID: 28404
	void OnNetworkReceive(GClass1477 peer, GClass1483 reader, DeliveryMethod deliveryMethod);

	// Token: 0x06006EF5 RID: 28405
	void OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, GClass1483 reader, UnconnectedMessageType messageType);

	// Token: 0x06006EF6 RID: 28406
	void OnNetworkLatencyUpdate(GClass1477 peer, int latency);

	// Token: 0x06006EF7 RID: 28407
	void OnConnectionRequest(GClass1470 request);
}
