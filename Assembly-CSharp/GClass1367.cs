using System;

// Token: 0x02000D10 RID: 3344
public class GClass1367 : IMeasureStatistics
{
	// Token: 0x060067D9 RID: 26585 RVA: 0x0042803C File Offset: 0x0042623C
	public unsafe GClass1367(byte[] bufferBytes)
	{
		this.Byte_0 = bufferBytes;
		int num = this.Byte_0.Length;
		fixed (byte* ptr = &this.Byte_0[0])
		{
			byte* puint_ = ptr;
			this.PUint_0 = (uint*)puint_;
		}
		this.Int_0 = num / 4;
		this.Int_1 = this.Int_0 * 32;
		this.Int_4 = 0;
		this.Ulong_0 = 0UL;
		this.Int_2 = 0;
		this.Int_3 = 0;
		this.Bool_0 = false;
	}

	// Token: 0x17000E9D RID: 3741
	// (get) Token: 0x060067DA RID: 26586 RVA: 0x001BD5C3 File Offset: 0x001BB7C3
	public byte[] Buffer
	{
		get
		{
			return this.Byte_0;
		}
	}

	// Token: 0x17000E9E RID: 3742
	// (get) Token: 0x060067DB RID: 26587 RVA: 0x001BD5CB File Offset: 0x001BB7CB
	public bool IsOverflow
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x17000E9F RID: 3743
	// (get) Token: 0x060067DC RID: 26588 RVA: 0x001BD5D3 File Offset: 0x001BB7D3
	public int BitsWritten
	{
		get
		{
			return this.Int_4;
		}
	}

	// Token: 0x17000EA0 RID: 3744
	// (get) Token: 0x060067DD RID: 26589 RVA: 0x001BD5DB File Offset: 0x001BB7DB
	public int BitsCount
	{
		get
		{
			return this.Int_1;
		}
	}

	// Token: 0x17000EA1 RID: 3745
	// (get) Token: 0x060067DE RID: 26590 RVA: 0x001BD5E3 File Offset: 0x001BB7E3
	public int BytesWritten
	{
		get
		{
			return this.Int_3 * 4;
		}
	}

	// Token: 0x17000EA2 RID: 3746
	// (get) Token: 0x060067DF RID: 26591 RVA: 0x001BD5ED File Offset: 0x001BB7ED
	public int TotalBytes
	{
		get
		{
			return this.Int_0 * 4;
		}
	}

	// Token: 0x060067E0 RID: 26592 RVA: 0x004280BC File Offset: 0x004262BC
	public unsafe void WriteBits(uint value, int bits)
	{
		if (this.Int_4 + bits > this.Int_1)
		{
			this.Bool_0 = true;
			return;
		}
		value &= (uint)((1L << bits) - 1L);
		this.Ulong_0 |= (ulong)value << 64 - this.Int_2 - bits;
		this.Int_2 += bits;
		if (this.Int_2 >= 32)
		{
			this.PUint_0[this.Int_3] = (uint)(this.Ulong_0 >> 32);
			this.Ulong_0 <<= 32;
			this.Int_2 -= 32;
			this.Int_3++;
		}
		this.Int_4 += bits;
	}

	// Token: 0x060067E1 RID: 26593 RVA: 0x0042818C File Offset: 0x0042638C
	public void WriteBytes(byte[] bytes, int startIndex, int length)
	{
		if (this.Int_4 + length * 8 > this.Int_1)
		{
			this.Bool_0 = true;
			return;
		}
		int num = (4 - this.Int_2 / 8) % 4;
		if (num > length)
		{
			num = length;
		}
		for (int i = 0; i < num; i++)
		{
			this.WriteBits((uint)bytes[startIndex + i], 8);
		}
		if (num == length)
		{
			return;
		}
		int num2 = (length - num) / 4;
		if (num2 > 0)
		{
			Array.Copy(bytes, startIndex + num, this.Byte_0, this.Int_3 * 4, num2 * 4);
			this.Int_4 += num2 * 32;
			this.Int_3 += num2;
			this.Ulong_0 = 0UL;
		}
		int num3 = num + num2 * 4;
		int num4 = length - num3;
		for (int j = 0; j < num4; j++)
		{
			this.WriteBits((uint)bytes[startIndex + num3 + j], 8);
		}
	}

	// Token: 0x060067E2 RID: 26594 RVA: 0x001BD5F7 File Offset: 0x001BB7F7
	public void WriteBytes(byte[] bytes)
	{
		this.WriteBytes(bytes, 0, bytes.Length);
	}

	// Token: 0x060067E3 RID: 26595 RVA: 0x00428268 File Offset: 0x00426468
	public void WriteByteAlign()
	{
		int num = this.Int_4 % 8;
		if (num != 0)
		{
			this.WriteBits(0U, 8 - num);
		}
	}

	// Token: 0x060067E4 RID: 26596 RVA: 0x001BD604 File Offset: 0x001BB804
	public void Reset()
	{
		this.Int_4 = 0;
		this.Ulong_0 = 0UL;
		this.Int_2 = 0;
		this.Int_3 = 0;
		this.Bool_0 = false;
	}

	// Token: 0x060067E5 RID: 26597 RVA: 0x0042828C File Offset: 0x0042648C
	public unsafe void FlushBits()
	{
		if (this.Int_2 != 0)
		{
			if (this.Int_3 >= this.Int_0)
			{
				this.Bool_0 = true;
				return;
			}
			ref int puint_ = ref *(int*)this.PUint_0;
			int int_ = this.Int_3;
			this.Int_3 = int_ + 1;
			*(ref puint_ + (IntPtr)int_ * 4) = (int)((uint)(this.Ulong_0 >> 32));
		}
	}

	// Token: 0x060067E6 RID: 26598 RVA: 0x001BD631 File Offset: 0x001BB831
	public int method_0()
	{
		return (8 - this.Int_4 % 8) % 8;
	}

	// Token: 0x04005B86 RID: 23430
	[NonSerialized]
	public unsafe uint* PUint_0;

	// Token: 0x04005B87 RID: 23431
	[NonSerialized]
	public byte[] Byte_0;

	// Token: 0x04005B88 RID: 23432
	[NonSerialized]
	public int Int_0;

	// Token: 0x04005B89 RID: 23433
	[NonSerialized]
	public int Int_1;

	// Token: 0x04005B8A RID: 23434
	[NonSerialized]
	public ulong Ulong_0;

	// Token: 0x04005B8B RID: 23435
	[NonSerialized]
	public int Int_2;

	// Token: 0x04005B8C RID: 23436
	[NonSerialized]
	public int Int_3;

	// Token: 0x04005B8D RID: 23437
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04005B8E RID: 23438
	[NonSerialized]
	public int Int_4;
}
