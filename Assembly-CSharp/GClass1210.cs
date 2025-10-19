using System;

// Token: 0x02000BB1 RID: 2993
public class GClass1210 : GClass1209<ushort>
{
	// Token: 0x06005D66 RID: 23910 RVA: 0x001B679F File Offset: 0x001B499F
	public GClass1210(int cap) : base(cap)
	{
	}

	// Token: 0x06005D67 RID: 23911 RVA: 0x001B67A8 File Offset: 0x001B49A8
	public GClass1210(ushort[] nonReusableBuffer) : base(0)
	{
		this.buffer = nonReusableBuffer;
		this.numIndices = nonReusableBuffer.Length;
	}
}
