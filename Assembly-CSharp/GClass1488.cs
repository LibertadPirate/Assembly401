using System;
using System.Net;

// Token: 0x02000E31 RID: 3633
public abstract class GClass1488
{
	// Token: 0x060070FD RID: 28925 RVA: 0x001C3C81 File Offset: 0x001C1E81
	public GClass1488(int extraPacketSizeForLayer)
	{
		this.ExtraPacketSizeForLayer = extraPacketSizeForLayer;
	}

	// Token: 0x060070FE RID: 28926
	public abstract void ProcessInboundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length);

	// Token: 0x060070FF RID: 28927
	public abstract void ProcessOutBoundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length);

	// Token: 0x0400621E RID: 25118
	public readonly int ExtraPacketSizeForLayer;
}
