using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

// Token: 0x02000F9A RID: 3994
public abstract class GClass1809
{
	// Token: 0x06007CB3 RID: 31923 RVA: 0x001CB40A File Offset: 0x001C960A
	public static string GetHostIP()
	{
		IPAddress ipaddress = Dns.GetHostEntry(Dns.GetHostName()).AddressList.FirstOrDefault(new Func<IPAddress, bool>(GClass1809.Class1125.class1125_0.method_0));
		if (ipaddress == null)
		{
			return null;
		}
		return ipaddress.ToString();
	}

	// Token: 0x0200290F RID: 10511
	[CompilerGenerated]
	[Serializable]
	public class Class1125
	{
		// Token: 0x060121C2 RID: 74178 RVA: 0x0023CEEE File Offset: 0x0023B0EE
		public bool method_0(IPAddress ip)
		{
			return ip.AddressFamily == AddressFamily.InterNetwork;
		}

		// Token: 0x0400EBD7 RID: 60375
		public static readonly GClass1809.Class1125 class1125_0 = new GClass1809.Class1125();

		// Token: 0x0400EBD8 RID: 60376
		public static Func<IPAddress, bool> func_0;
	}
}
