using System;
using System.Net;
using System.Net.Sockets;

// Token: 0x02001891 RID: 6289
public abstract class GClass3084
{
	// Token: 0x0600C4D0 RID: 50384 RVA: 0x0054A2F4 File Offset: 0x005484F4
	public static int ReceiveFromNonAlloc(this Socket socket, byte[] buffer, int offset, int size, SocketFlags socketFlags, GClass3083 remoteEndPoint)
	{
		EndPoint endPoint = remoteEndPoint;
		return socket.ReceiveFrom(buffer, offset, size, socketFlags, ref endPoint);
	}

	// Token: 0x0600C4D1 RID: 50385 RVA: 0x0054A314 File Offset: 0x00548514
	public static int ReceiveFromNonAlloc(this Socket socket, byte[] buffer, GClass3083 remoteEndPoint)
	{
		EndPoint endPoint = remoteEndPoint;
		return socket.ReceiveFrom(buffer, ref endPoint);
	}

	// Token: 0x0600C4D2 RID: 50386 RVA: 0x0054A32C File Offset: 0x0054852C
	public static int SendToNonAlloc(this Socket socket, byte[] buffer, int offset, int size, SocketFlags socketFlags, GClass3083 remoteEndPoint)
	{
		return socket.SendTo(buffer, offset, size, socketFlags, remoteEndPoint);
	}
}
