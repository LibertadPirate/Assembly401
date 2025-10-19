using System;

// Token: 0x02000C9D RID: 3229
public class GClass1283 : EFTReaderClass, IDisposable
{
	// Token: 0x0600641E RID: 25630 RVA: 0x001BA9A1 File Offset: 0x001B8BA1
	public GClass1283(byte[] bytes) : base(bytes)
	{
	}

	// Token: 0x0600641F RID: 25631 RVA: 0x001BA9AF File Offset: 0x001B8BAF
	public GClass1283(ArraySegment<byte> segment) : base(segment)
	{
	}

	// Token: 0x06006420 RID: 25632 RVA: 0x001BA9B8 File Offset: 0x001B8BB8
	public void Dispose()
	{
		PacketToEFTReaderAbstractClass.Return(this);
	}
}
