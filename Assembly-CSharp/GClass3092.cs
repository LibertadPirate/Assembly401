using System;
using System.Net;
using System.Net.Sockets;

// Token: 0x0200189C RID: 6300
public class GClass3092
{
	// Token: 0x0600C540 RID: 50496 RVA: 0x0054BE78 File Offset: 0x0054A078
	public GClass3092(int port)
	{
		this.Socket_0 = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
		this.Socket_0.IOControl(-1744830452, new byte[1], null);
		this.Socket_0.ReceiveBufferSize = 11468800;
		this.Socket_0.SendBufferSize = 11468800;
		this.Socket_0.Bind(new IPEndPoint(IPAddress.Any, port));
	}

	// Token: 0x0600C541 RID: 50497 RVA: 0x001FA37F File Offset: 0x001F857F
	public void Send(byte[] buffer, int offset, int size, GClass3083 address)
	{
		this.Socket_0.SendToNonAlloc(buffer, offset, size, SocketFlags.DontRoute, address);
	}

	// Token: 0x0600C542 RID: 50498 RVA: 0x0054BEF4 File Offset: 0x0054A0F4
	public bool Receive(byte[] buffer, out int size, GClass3083 address)
	{
		if (this.Socket_0.Poll(0, SelectMode.SelectRead))
		{
			bool result;
			try
			{
				size = this.Socket_0.ReceiveFromNonAlloc(buffer, 0, buffer.Length, SocketFlags.None, address);
				result = true;
			}
			catch (Exception)
			{
				goto IL_2D;
			}
			return result;
		}
		IL_2D:
		size = 0;
		return false;
	}

	// Token: 0x0600C543 RID: 50499 RVA: 0x001FA393 File Offset: 0x001F8593
	public void Shutdown()
	{
		this.Socket_0.Close();
	}

	// Token: 0x04009B77 RID: 39799
	[NonSerialized]
	public Socket Socket_0;

	// Token: 0x04009B78 RID: 39800
	public GClass727 Logger = new GClass727();
}
