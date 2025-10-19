using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E20 RID: 3616
public abstract class GClass1479
{
	// Token: 0x06007007 RID: 28679 RVA: 0x001C2C79 File Offset: 0x001C0E79
	public static IPEndPoint MakeEndPoint(string hostStr, int port)
	{
		return new IPEndPoint(GClass1479.ResolveAddress(hostStr), port);
	}

	// Token: 0x06007008 RID: 28680 RVA: 0x00449160 File Offset: 0x00447360
	public static IPAddress ResolveAddress(string hostStr)
	{
		if (hostStr == "localhost")
		{
			return IPAddress.Loopback;
		}
		IPAddress ipaddress;
		if (!IPAddress.TryParse(hostStr, out ipaddress))
		{
			if (Class946.Bool_0)
			{
				ipaddress = GClass1479.ResolveAddress(hostStr, AddressFamily.InterNetworkV6);
			}
			if (ipaddress == null)
			{
				ipaddress = GClass1479.ResolveAddress(hostStr, AddressFamily.InterNetwork);
			}
		}
		if (ipaddress == null)
		{
			throw new ArgumentException("Invalid address: " + hostStr);
		}
		return ipaddress;
	}

	// Token: 0x06007009 RID: 28681 RVA: 0x004491BC File Offset: 0x004473BC
	public static IPAddress ResolveAddress(string hostStr, AddressFamily addressFamily)
	{
		foreach (IPAddress ipaddress in Dns.GetHostEntry(hostStr).AddressList)
		{
			if (ipaddress.AddressFamily == addressFamily)
			{
				return ipaddress;
			}
		}
		return null;
	}

	// Token: 0x0600700A RID: 28682 RVA: 0x001C2C87 File Offset: 0x001C0E87
	public static List<string> GetLocalIpList(LocalAddrType addrType)
	{
		List<string> list = new List<string>();
		GClass1479.GetLocalIpList(list, addrType);
		return list;
	}

	// Token: 0x0600700B RID: 28683 RVA: 0x004491F8 File Offset: 0x004473F8
	public static void GetLocalIpList(IList<string> targetList, LocalAddrType addrType)
	{
		bool flag = (addrType & LocalAddrType.IPv4) == LocalAddrType.IPv4;
		bool flag2 = (addrType & LocalAddrType.IPv6) == LocalAddrType.IPv6;
		try
		{
			foreach (NetworkInterface networkInterface in NetworkInterface.GetAllNetworkInterfaces())
			{
				if (networkInterface.NetworkInterfaceType != NetworkInterfaceType.Loopback && networkInterface.OperationalStatus == OperationalStatus.Up)
				{
					IPInterfaceProperties ipproperties = networkInterface.GetIPProperties();
					if (ipproperties.GatewayAddresses.Count != 0)
					{
						foreach (UnicastIPAddressInformation unicastIPAddressInformation in ipproperties.UnicastAddresses)
						{
							IPAddress address = unicastIPAddressInformation.Address;
							if ((flag && address.AddressFamily == AddressFamily.InterNetwork) || (flag2 && address.AddressFamily == AddressFamily.InterNetworkV6))
							{
								targetList.Add(address.ToString());
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		if (targetList.Count == 0)
		{
			foreach (IPAddress ipaddress in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
			{
				if ((flag && ipaddress.AddressFamily == AddressFamily.InterNetwork) || (flag2 && ipaddress.AddressFamily == AddressFamily.InterNetworkV6))
				{
					targetList.Add(ipaddress.ToString());
				}
			}
		}
		if (targetList.Count == 0)
		{
			if (flag)
			{
				targetList.Add("127.0.0.1");
			}
			if (flag2)
			{
				targetList.Add("::1");
			}
		}
	}

	// Token: 0x0600700C RID: 28684 RVA: 0x00449358 File Offset: 0x00447558
	public static string GetLocalIp(LocalAddrType addrType)
	{
		List<string> list_ = GClass1479.List_0;
		string result;
		lock (list_)
		{
			GClass1479.List_0.Clear();
			GClass1479.GetLocalIpList(GClass1479.List_0, addrType);
			result = ((GClass1479.List_0.Count == 0) ? string.Empty : GClass1479.List_0[0]);
		}
		return result;
	}

	// Token: 0x0600700D RID: 28685 RVA: 0x004493C8 File Offset: 0x004475C8
	public static void smethod_0()
	{
		try
		{
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			for (int i = 0; i < allNetworkInterfaces.Length; i++)
			{
				foreach (UnicastIPAddressInformation unicastIPAddressInformation in allNetworkInterfaces[i].GetIPProperties().UnicastAddresses)
				{
					if (unicastIPAddressInformation.Address.AddressFamily != AddressFamily.InterNetwork)
					{
						AddressFamily addressFamily = unicastIPAddressInformation.Address.AddressFamily;
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x0600700E RID: 28686 RVA: 0x001C2C95 File Offset: 0x001C0E95
	public static int smethod_1(int number, int expected)
	{
		return (number - expected + 32768 + 16384) % 32768 - 16384;
	}

	// Token: 0x040061E5 RID: 25061
	[NonSerialized]
	public static List<string> List_0 = new List<string>();
}
