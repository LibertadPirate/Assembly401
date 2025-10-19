using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E1D RID: 3613
public class Class946
{
	// Token: 0x17000F9C RID: 3996
	// (get) Token: 0x06006FE8 RID: 28648 RVA: 0x001C2AF7 File Offset: 0x001C0CF7
	// (set) Token: 0x06006FE9 RID: 28649 RVA: 0x001C2AFF File Offset: 0x001C0CFF
	public int LocalPort { get; set; }

	// Token: 0x17000F9D RID: 3997
	// (get) Token: 0x06006FEA RID: 28650 RVA: 0x001C2B08 File Offset: 0x001C0D08
	// (set) Token: 0x06006FEB RID: 28651 RVA: 0x001C2B39 File Offset: 0x001C0D39
	public short Ttl
	{
		get
		{
			if (this.Socket_0.AddressFamily == AddressFamily.InterNetworkV6)
			{
				return (short)this.Socket_0.GetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.HopLimit);
			}
			return this.Socket_0.Ttl;
		}
		set
		{
			if (this.Socket_0.AddressFamily == AddressFamily.InterNetworkV6)
			{
				this.Socket_0.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.HopLimit, (int)value);
				return;
			}
			this.Socket_0.Ttl = value;
		}
	}

	// Token: 0x06006FED RID: 28653 RVA: 0x001C2B82 File Offset: 0x001C0D82
	public Class946(GClass1476 listener)
	{
		this.Gclass1476_0 = listener;
	}

	// Token: 0x06006FEE RID: 28654 RVA: 0x001C2B91 File Offset: 0x001C0D91
	public bool method_0()
	{
		return this.IsRunning;
	}

	// Token: 0x06006FEF RID: 28655 RVA: 0x00448854 File Offset: 0x00446A54
	public bool method_1(SocketException ex, EndPoint bufferEndPoint)
	{
		SocketError socketErrorCode = ex.SocketErrorCode;
		if (socketErrorCode <= SocketError.NotSocket)
		{
			if (socketErrorCode == SocketError.Interrupted || socketErrorCode == SocketError.NotSocket)
			{
				return true;
			}
		}
		else if (socketErrorCode == SocketError.MessageSize || socketErrorCode == SocketError.ConnectionReset || socketErrorCode == SocketError.TimedOut)
		{
			return false;
		}
		GClass1475.smethod_5("[R]Error code: {0} - {1}", new object[]
		{
			(int)ex.SocketErrorCode,
			ex.ToString()
		});
		this.Gclass1476_0.method_17(null, ex.SocketErrorCode, (IPEndPoint)bufferEndPoint);
		return false;
	}

	// Token: 0x06006FF0 RID: 28656 RVA: 0x001C2B9B File Offset: 0x001C0D9B
	public void ManualReceive()
	{
		this.method_2(this.Socket_0, this.IpendPoint_0);
		if (this.Socket_1 != null && this.Socket_1 != this.Socket_0)
		{
			this.method_2(this.Socket_1, this.IpendPoint_1);
		}
	}

	// Token: 0x06006FF1 RID: 28657 RVA: 0x004488DC File Offset: 0x00446ADC
	public bool method_2(Socket socket, EndPoint bufferEndPoint)
	{
		try
		{
			int i = socket.Available;
			if (i == 0)
			{
				return false;
			}
			while (i > 0)
			{
				Class941 packet = this.Gclass1476_0.Class944_0.GetPacket(GClass1474.Int_3);
				packet.Size = socket.ReceiveFrom(packet.RawData, 0, GClass1474.Int_3, SocketFlags.None, ref bufferEndPoint);
				this.Gclass1476_0.method_17(packet, SocketError.Success, (IPEndPoint)bufferEndPoint);
				i -= packet.Size;
			}
		}
		catch (SocketException ex)
		{
			return this.method_1(ex, bufferEndPoint);
		}
		catch (ObjectDisposedException)
		{
			return true;
		}
		return false;
	}

	// Token: 0x06006FF2 RID: 28658 RVA: 0x0044897C File Offset: 0x00446B7C
	public void method_3(object state)
	{
		Socket socket = (Socket)state;
		EndPoint endPoint = new IPEndPoint((socket.AddressFamily == AddressFamily.InterNetwork) ? IPAddress.Any : IPAddress.IPv6Any, 0);
		while (this.method_0())
		{
			Class941 packet;
			try
			{
				if (socket.Available == 0 && !socket.Poll(500000, SelectMode.SelectRead))
				{
					continue;
				}
				packet = this.Gclass1476_0.Class944_0.GetPacket(GClass1474.Int_3);
				packet.Size = socket.ReceiveFrom(packet.RawData, 0, GClass1474.Int_3, SocketFlags.None, ref endPoint);
			}
			catch (SocketException ex)
			{
				if (this.method_1(ex, endPoint))
				{
					break;
				}
				continue;
			}
			catch (ObjectDisposedException)
			{
				break;
			}
			this.Gclass1476_0.method_17(packet, SocketError.Success, (IPEndPoint)endPoint);
		}
	}

	// Token: 0x06006FF3 RID: 28659 RVA: 0x00448A44 File Offset: 0x00446C44
	public bool Bind(IPAddress addressIPv4, IPAddress addressIPv6, int port, bool reuseAddress, IPv6Mode ipv6Mode, bool manualMode)
	{
		if (this.method_0())
		{
			return false;
		}
		bool flag = ipv6Mode == IPv6Mode.DualMode && Class946.Bool_0;
		this.Socket_0 = new Socket(flag ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
		if (!this.method_4(this.Socket_0, new IPEndPoint(flag ? addressIPv6 : addressIPv4, port), reuseAddress, ipv6Mode))
		{
			return false;
		}
		this.LocalPort = ((IPEndPoint)this.Socket_0.LocalEndPoint).Port;
		if (flag)
		{
			this.Socket_1 = this.Socket_0;
		}
		this.IsRunning = true;
		if (!manualMode)
		{
			this.Thread_0 = new Thread(new ParameterizedThreadStart(this.method_3))
			{
				Name = "SocketThreadv4(" + this.LocalPort.ToString() + ")",
				IsBackground = true
			};
			this.Thread_0.Start(this.Socket_0);
		}
		else
		{
			this.IpendPoint_0 = new IPEndPoint(IPAddress.Any, 0);
		}
		if (Class946.Bool_0)
		{
			if (ipv6Mode == IPv6Mode.SeparateSocket)
			{
				this.Socket_1 = new Socket(AddressFamily.InterNetworkV6, SocketType.Dgram, ProtocolType.Udp);
				if (this.method_4(this.Socket_1, new IPEndPoint(addressIPv6, this.LocalPort), reuseAddress, ipv6Mode))
				{
					if (manualMode)
					{
						this.IpendPoint_1 = new IPEndPoint(IPAddress.IPv6Any, 0);
					}
					else
					{
						this.Thread_1 = new Thread(new ParameterizedThreadStart(this.method_3))
						{
							Name = "SocketThreadv6(" + this.LocalPort.ToString() + ")",
							IsBackground = true
						};
						this.Thread_1.Start(this.Socket_1);
					}
				}
				return true;
			}
		}
		return true;
	}

	// Token: 0x06006FF4 RID: 28660 RVA: 0x00448BEC File Offset: 0x00446DEC
	public bool method_4(Socket socket, IPEndPoint ep, bool reuseAddress, IPv6Mode ipv6Mode)
	{
		socket.ReceiveTimeout = 500;
		socket.SendTimeout = 500;
		socket.ReceiveBufferSize = 1048576;
		socket.SendBufferSize = 1048576;
		try
		{
			socket.IOControl(-1744830452, new byte[1], null);
		}
		catch
		{
		}
		try
		{
			socket.ExclusiveAddressUse = !reuseAddress;
			socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, reuseAddress);
		}
		catch
		{
		}
		if (socket.AddressFamily == AddressFamily.InterNetwork)
		{
			this.Ttl = 255;
			try
			{
				socket.DontFragment = true;
			}
			catch (SocketException ex)
			{
				GClass1475.smethod_5("[B]DontFragment error: {0}", new object[]
				{
					ex.SocketErrorCode
				});
			}
			try
			{
				socket.EnableBroadcast = true;
				goto IL_F9;
			}
			catch (SocketException ex2)
			{
				GClass1475.smethod_5("[B]Broadcast error: {0}", new object[]
				{
					ex2.SocketErrorCode
				});
				goto IL_F9;
			}
		}
		if (ipv6Mode == IPv6Mode.DualMode)
		{
			try
			{
				socket.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.IPv6Only, false);
			}
			catch (Exception ex3)
			{
				GClass1475.smethod_5("[B]Bind exception (dualmode setting): {0}", new object[]
				{
					ex3.ToString()
				});
			}
		}
		IL_F9:
		bool result;
		try
		{
			socket.Bind(ep);
			AddressFamily addressFamily = socket.AddressFamily;
			return true;
		}
		catch (SocketException ex4)
		{
			SocketError socketErrorCode = ex4.SocketErrorCode;
			if (socketErrorCode != SocketError.AddressFamilyNotSupported)
			{
				if (socketErrorCode == SocketError.AddressAlreadyInUse && socket.AddressFamily == AddressFamily.InterNetworkV6 && ipv6Mode != IPv6Mode.DualMode)
				{
					try
					{
						socket.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.IPv6Only, true);
						socket.Bind(ep);
					}
					catch (SocketException ex5)
					{
						GClass1475.smethod_5("[B]Bind exception: {0}, errorCode: {1}", new object[]
						{
							ex5.ToString(),
							ex5.SocketErrorCode
						});
						return false;
					}
					result = true;
				}
				else
				{
					GClass1475.smethod_5("[B]Bind exception: {0}, errorCode: {1}", new object[]
					{
						ex4.ToString(),
						ex4.SocketErrorCode
					});
					result = false;
				}
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06006FF5 RID: 28661 RVA: 0x00448E0C File Offset: 0x0044700C
	public bool SendBroadcast(byte[] data, int offset, int size, int port)
	{
		if (!this.method_0())
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		bool result;
		try
		{
			flag = (this.Socket_0.SendTo(data, offset, size, SocketFlags.None, new IPEndPoint(IPAddress.Broadcast, port)) > 0);
			if (this.Socket_1 != null)
			{
				flag2 = (this.Socket_1.SendTo(data, offset, size, SocketFlags.None, new IPEndPoint(Class946.Ipaddress_0, port)) > 0);
			}
			goto IL_7E;
		}
		catch (Exception ex)
		{
			string str = "[S][MCAST]";
			Exception ex2 = ex;
			GClass1475.smethod_5(str + ((ex2 != null) ? ex2.ToString() : null), Array.Empty<object>());
			result = flag;
		}
		return result;
		IL_7E:
		return flag || flag2;
	}

	// Token: 0x06006FF6 RID: 28662 RVA: 0x00448EAC File Offset: 0x004470AC
	public int SendTo(byte[] data, int offset, int size, IPEndPoint remoteEndPoint, ref SocketError errorCode)
	{
		if (!this.method_0())
		{
			return 0;
		}
		int result;
		try
		{
			Socket socket = this.Socket_0;
			if (remoteEndPoint.AddressFamily == AddressFamily.InterNetworkV6 && Class946.Bool_0)
			{
				socket = this.Socket_1;
			}
			result = socket.SendTo(data, offset, size, SocketFlags.None, remoteEndPoint);
		}
		catch (SocketException ex)
		{
			SocketError socketErrorCode = ex.SocketErrorCode;
			if (socketErrorCode != SocketError.Interrupted)
			{
				if (socketErrorCode != SocketError.MessageSize)
				{
					if (socketErrorCode == SocketError.NoBufferSpaceAvailable)
					{
						goto IL_8A;
					}
					string str = "[S]";
					SocketException ex2 = ex;
					GClass1475.smethod_5(str + ((ex2 != null) ? ex2.ToString() : null), Array.Empty<object>());
				}
				errorCode = ex.SocketErrorCode;
				return -1;
			}
			IL_8A:
			result = 0;
		}
		catch (Exception ex3)
		{
			string str2 = "[S]";
			Exception ex4 = ex3;
			GClass1475.smethod_5(str2 + ((ex4 != null) ? ex4.ToString() : null), Array.Empty<object>());
			result = -1;
		}
		return result;
	}

	// Token: 0x06006FF7 RID: 28663 RVA: 0x00448F8C File Offset: 0x0044718C
	public void Close(bool suspend)
	{
		if (!suspend)
		{
			this.IsRunning = false;
		}
		if (this.Socket_0 == this.Socket_1)
		{
			this.Socket_1 = null;
		}
		if (this.Socket_0 != null)
		{
			this.Socket_0.Close();
		}
		if (this.Socket_1 != null)
		{
			this.Socket_1.Close();
		}
		this.Socket_0 = null;
		this.Socket_1 = null;
		if (this.Thread_0 != null && this.Thread_0 != Thread.CurrentThread)
		{
			this.Thread_0.Join();
		}
		if (this.Thread_1 != null && this.Thread_1 != Thread.CurrentThread)
		{
			this.Thread_1.Join();
		}
		this.Thread_0 = null;
		this.Thread_1 = null;
	}

	// Token: 0x040061CF RID: 25039
	public const int ReceivePollingTime = 500000;

	// Token: 0x040061D0 RID: 25040
	[NonSerialized]
	public Socket Socket_0;

	// Token: 0x040061D1 RID: 25041
	[NonSerialized]
	public Socket Socket_1;

	// Token: 0x040061D2 RID: 25042
	[NonSerialized]
	public Thread Thread_0;

	// Token: 0x040061D3 RID: 25043
	[NonSerialized]
	public Thread Thread_1;

	// Token: 0x040061D4 RID: 25044
	[NonSerialized]
	public IPEndPoint IpendPoint_0;

	// Token: 0x040061D5 RID: 25045
	[NonSerialized]
	public IPEndPoint IpendPoint_1;

	// Token: 0x040061D6 RID: 25046
	[NonSerialized]
	public GClass1476 Gclass1476_0;

	// Token: 0x040061D7 RID: 25047
	[NonSerialized]
	public const int Int_0 = -1744830452;

	// Token: 0x040061D8 RID: 25048
	[NonSerialized]
	public static IPAddress Ipaddress_0 = IPAddress.Parse("ff02::1");

	// Token: 0x040061D9 RID: 25049
	[NonSerialized]
	public static bool Bool_0 = Socket.OSSupportsIPv6;

	// Token: 0x040061DA RID: 25050
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x040061DB RID: 25051
	public volatile bool IsRunning;
}
