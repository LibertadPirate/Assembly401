using System;
using System.Net;

// Token: 0x02000E30 RID: 3632
public class GClass1489 : GClass1488
{
	// Token: 0x060070FA RID: 28922 RVA: 0x001C3C58 File Offset: 0x001C1E58
	public GClass1489() : base(4)
	{
	}

	// Token: 0x060070FB RID: 28923 RVA: 0x0044B440 File Offset: 0x00449640
	public override void ProcessInboundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length)
	{
		if (length < 5)
		{
			GClass1475.smethod_5("[NM] DataReceived size: bad!", Array.Empty<object>());
			length = 0;
			return;
		}
		int num = length - 4;
		if (GClass1480.Compute(data, offset, num) != BitConverter.ToUInt32(data, num))
		{
			length = 0;
			return;
		}
		length -= 4;
	}

	// Token: 0x060070FC RID: 28924 RVA: 0x001C3C61 File Offset: 0x001C1E61
	public override void ProcessOutBoundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length)
	{
		GClass1481.GetBytes(data, length, GClass1480.Compute(data, offset, length));
		length += 4;
	}
}
