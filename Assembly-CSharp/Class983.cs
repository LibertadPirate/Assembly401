using System;
using System.Net;
using System.Net.Sockets;

// Token: 0x02000E2F RID: 3631
public class Class983
{
	// Token: 0x060070F7 RID: 28919 RVA: 0x001C3C2C File Offset: 0x001C1E2C
	public Class983(IPEndPoint endPoint)
	{
		this.IpendPoint_0 = endPoint;
	}

	// Token: 0x17000FC0 RID: 4032
	// (get) Token: 0x060070F8 RID: 28920 RVA: 0x001C3C46 File Offset: 0x001C1E46
	public bool NeedToKill
	{
		get
		{
			return this.Int_3 >= 10000;
		}
	}

	// Token: 0x060070F9 RID: 28921 RVA: 0x0044B3D0 File Offset: 0x004495D0
	public bool Send(Class946 socket, int time)
	{
		this.Int_2 += time;
		this.Int_3 += time;
		if (this.Int_2 < 1000)
		{
			return false;
		}
		SocketError socketError = SocketError.Success;
		GClass1487 gclass = new GClass1487();
		int num = socket.SendTo(gclass.Bytes, 0, gclass.Bytes.Length, this.IpendPoint_0, ref socketError);
		return socketError == SocketError.Success && num == gclass.Bytes.Length;
	}

	// Token: 0x04006218 RID: 25112
	[NonSerialized]
	public const int Int_0 = 1000;

	// Token: 0x04006219 RID: 25113
	[NonSerialized]
	public const int Int_1 = 10000;

	// Token: 0x0400621A RID: 25114
	public const int DefaultPort = 123;

	// Token: 0x0400621B RID: 25115
	[NonSerialized]
	public IPEndPoint IpendPoint_0;

	// Token: 0x0400621C RID: 25116
	[NonSerialized]
	public int Int_2 = 1000;

	// Token: 0x0400621D RID: 25117
	[NonSerialized]
	public int Int_3;
}
