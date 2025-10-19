using System;
using System.Net;
using System.Text;

// Token: 0x02000E32 RID: 3634
public class GClass1490 : GClass1488
{
	// Token: 0x06007100 RID: 28928 RVA: 0x001C3C90 File Offset: 0x001C1E90
	public GClass1490() : base(0)
	{
	}

	// Token: 0x06007101 RID: 28929 RVA: 0x001C3C99 File Offset: 0x001C1E99
	public GClass1490(byte[] key) : this()
	{
		this.SetKey(key);
	}

	// Token: 0x06007102 RID: 28930 RVA: 0x001C3CA8 File Offset: 0x001C1EA8
	public GClass1490(string key) : this()
	{
		this.SetKey(key);
	}

	// Token: 0x06007103 RID: 28931 RVA: 0x001C3CB7 File Offset: 0x001C1EB7
	public void SetKey(string key)
	{
		this.Byte_0 = Encoding.UTF8.GetBytes(key);
	}

	// Token: 0x06007104 RID: 28932 RVA: 0x001C3CCA File Offset: 0x001C1ECA
	public void SetKey(byte[] key)
	{
		if (this.Byte_0 == null || this.Byte_0.Length != key.Length)
		{
			this.Byte_0 = new byte[key.Length];
		}
		Buffer.BlockCopy(key, 0, this.Byte_0, 0, key.Length);
	}

	// Token: 0x06007105 RID: 28933 RVA: 0x0044B490 File Offset: 0x00449690
	public override void ProcessInboundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length)
	{
		if (this.Byte_0 == null)
		{
			return;
		}
		int num = offset;
		int i = 0;
		while (i < length)
		{
			data[num] ^= this.Byte_0[i % this.Byte_0.Length];
			i++;
			num++;
		}
	}

	// Token: 0x06007106 RID: 28934 RVA: 0x0044B4D8 File Offset: 0x004496D8
	public override void ProcessOutBoundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length)
	{
		if (this.Byte_0 == null)
		{
			return;
		}
		int num = offset;
		int i = 0;
		while (i < length)
		{
			data[num] ^= this.Byte_0[i % this.Byte_0.Length];
			i++;
			num++;
		}
	}

	// Token: 0x0400621F RID: 25119
	[NonSerialized]
	public byte[] Byte_0;
}
