using System;
using System.Net;
using System.Net.Sockets;

// Token: 0x02001890 RID: 6288
public class GClass3083 : IPEndPoint
{
	// Token: 0x0600C4CA RID: 50378 RVA: 0x001F9F2C File Offset: 0x001F812C
	public GClass3083(long address, int port) : base(address, port)
	{
		this.temp = base.Serialize();
	}

	// Token: 0x0600C4CB RID: 50379 RVA: 0x001F9F42 File Offset: 0x001F8142
	public GClass3083(IPAddress address, int port) : base(address, port)
	{
		this.temp = base.Serialize();
	}

	// Token: 0x0600C4CC RID: 50380 RVA: 0x001F9F58 File Offset: 0x001F8158
	public override SocketAddress Serialize()
	{
		return this.temp;
	}

	// Token: 0x0600C4CD RID: 50381 RVA: 0x0054A1C0 File Offset: 0x005483C0
	public override EndPoint Create(SocketAddress socketAddress)
	{
		if (socketAddress.Family != this.AddressFamily)
		{
			throw new ArgumentException(string.Format("Unsupported socketAddress.AddressFamily: {0}. Expected: {1}", socketAddress.Family, this.AddressFamily));
		}
		if (socketAddress.Size < 8)
		{
			throw new ArgumentException(string.Format("Unsupported socketAddress.Size: {0}. Expected: <8", socketAddress.Size));
		}
		if (socketAddress != this.temp)
		{
			this.temp = socketAddress;
			SocketAddress socketAddress2 = this.temp;
			socketAddress2[0] = socketAddress2[0] + 1;
			socketAddress2 = this.temp;
			socketAddress2[0] = socketAddress2[0] - 1;
			if (this.temp.GetHashCode() == 0)
			{
				throw new Exception("SocketAddress GetHashCode() is 0 after ReceiveFrom. Does the m_changed trick not work anymore?");
			}
		}
		return this;
	}

	// Token: 0x0600C4CE RID: 50382 RVA: 0x001F9F60 File Offset: 0x001F8160
	public override int GetHashCode()
	{
		return this.temp.GetHashCode();
	}

	// Token: 0x0600C4CF RID: 50383 RVA: 0x0054A280 File Offset: 0x00548480
	public IPEndPoint DeepCopyIPEndPoint()
	{
		IPAddress address;
		if (this.temp.Family == AddressFamily.InterNetworkV6)
		{
			address = IPAddress.IPv6Any;
		}
		else
		{
			if (this.temp.Family != AddressFamily.InterNetwork)
			{
				throw new Exception(string.Format("Unexpected SocketAddress family: {0}", this.temp.Family));
			}
			address = IPAddress.Any;
		}
		return (IPEndPoint)new IPEndPoint(address, 0).Create(this.temp);
	}

	// Token: 0x04009B34 RID: 39732
	public SocketAddress temp;
}
