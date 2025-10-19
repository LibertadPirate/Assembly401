using System;
using Dissonance.Networking;

// Token: 0x02001010 RID: 4112
public struct GStruct177
{
	// Token: 0x06007F5A RID: 32602 RVA: 0x001CCDBA File Offset: 0x001CAFBA
	public override string ToString()
	{
		return TrafficCounter.Format((ulong)this.Packets, (ulong)this.Bytes, (ulong)this.BytesPerSecond);
	}

	// Token: 0x04006BC5 RID: 27589
	public uint Packets;

	// Token: 0x04006BC6 RID: 27590
	public uint Bytes;

	// Token: 0x04006BC7 RID: 27591
	public uint BytesPerSecond;
}
