using System;

// Token: 0x02000D0D RID: 3341
public class GClass1363 : GInterface127
{
	// Token: 0x0600678C RID: 26508 RVA: 0x00427914 File Offset: 0x00425B14
	public unsafe GClass1363(byte[] bufferBytes)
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
		this.Int_2 = 0;
		this.Int_3 = 0;
		this.Int_4 = 0;
		this.Bool_1 = true;
		this.Bool_0 = false;
	}

	// Token: 0x17000E90 RID: 3728
	// (get) Token: 0x0600678D RID: 26509 RVA: 0x001BD2C6 File Offset: 0x001BB4C6
	public byte[] Buffer
	{
		get
		{
			return this.Byte_0;
		}
	}

	// Token: 0x17000E91 RID: 3729
	// (get) Token: 0x0600678E RID: 26510 RVA: 0x001BD2CE File Offset: 0x001BB4CE
	public bool IsOverflow
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x17000E92 RID: 3730
	// (get) Token: 0x0600678F RID: 26511 RVA: 0x001BD2D6 File Offset: 0x001BB4D6
	public int BitsRead
	{
		get
		{
			return this.Int_2;
		}
	}

	// Token: 0x17000E93 RID: 3731
	// (get) Token: 0x06006790 RID: 26512 RVA: 0x001BD2DE File Offset: 0x001BB4DE
	public int BitsCount
	{
		get
		{
			return this.Int_1;
		}
	}

	// Token: 0x17000E94 RID: 3732
	// (get) Token: 0x06006791 RID: 26513 RVA: 0x001BD2E6 File Offset: 0x001BB4E6
	public int BytesRead
	{
		get
		{
			return (this.Int_4 + ((this.Int_3 > 0) ? 1 : 0)) * 4;
		}
	}

	// Token: 0x17000E95 RID: 3733
	// (get) Token: 0x06006792 RID: 26514 RVA: 0x001BD2FE File Offset: 0x001BB4FE
	public int TotalBytes
	{
		get
		{
			return this.Int_1 * 8;
		}
	}

	// Token: 0x06006793 RID: 26515 RVA: 0x0042798C File Offset: 0x00425B8C
	public unsafe uint ReadBits(int bits)
	{
		if (this.Bool_1)
		{
			this.Ulong_0 = (ulong)(*this.PUint_0);
			this.Bool_1 = false;
		}
		if (this.Int_2 + bits > this.Int_1)
		{
			this.Bool_0 = true;
			return 0U;
		}
		this.Int_2 += bits;
		if (this.Int_3 + bits < 32)
		{
			this.Ulong_0 <<= bits;
			this.Int_3 += bits;
		}
		else
		{
			this.Int_4++;
			int num = 32 - this.Int_3;
			int num2 = bits - num;
			this.Ulong_0 <<= num;
			this.Ulong_0 |= (ulong)this.PUint_0[this.Int_4];
			this.Ulong_0 <<= num2;
			this.Int_3 = num2;
		}
		uint result = (uint)(this.Ulong_0 >> 32);
		this.Ulong_0 &= 4294967295UL;
		return result;
	}

	// Token: 0x06006794 RID: 26516 RVA: 0x00427A90 File Offset: 0x00425C90
	public unsafe void ReadBytes(byte[] destination, int destinationStartIndex, int bytesCount)
	{
		if (this.Bool_1)
		{
			this.Ulong_0 = (ulong)(*this.PUint_0);
			this.Bool_1 = false;
		}
		if (this.Int_2 + bytesCount * 8 > this.Int_1)
		{
			Array.Clear(destination, destinationStartIndex, bytesCount);
			this.Bool_0 = true;
			return;
		}
		int num = (4 - this.Int_3 / 8) % 4;
		if (num > bytesCount)
		{
			num = bytesCount;
		}
		for (int i = 0; i < num; i++)
		{
			destination[destinationStartIndex + i] = (byte)this.ReadBits(8);
		}
		if (num == bytesCount)
		{
			return;
		}
		int num2 = (bytesCount - num) / 4;
		if (num2 > 0)
		{
			int length = num2 * 4;
			int sourceIndex = this.Int_4 * 4;
			Array.Copy(this.Byte_0, sourceIndex, destination, destinationStartIndex + num, length);
			this.Int_2 += num2 * 32;
			this.Int_4 += num2;
			this.Ulong_0 = (ulong)this.PUint_0[this.Int_4];
		}
		int num3 = num + num2 * 4;
		int num4 = bytesCount - num3;
		for (int j = 0; j < num4; j++)
		{
			destination[destinationStartIndex + num3 + j] = (byte)this.ReadBits(8);
		}
	}

	// Token: 0x06006795 RID: 26517 RVA: 0x001BD308 File Offset: 0x001BB508
	public int GetAlignBits()
	{
		return (8 - this.Int_2 % 8) % 8;
	}

	// Token: 0x06006796 RID: 26518 RVA: 0x00427BA0 File Offset: 0x00425DA0
	public void ReadAlign()
	{
		int num = this.Int_2 % 8;
		if (num != 0)
		{
			this.ReadBits(8 - num);
		}
	}

	// Token: 0x06006797 RID: 26519 RVA: 0x001BD316 File Offset: 0x001BB516
	public void Reset()
	{
		this.Int_2 = 0;
		this.Int_3 = 0;
		this.Int_4 = 0;
		this.Bool_1 = true;
		this.Bool_0 = false;
	}

	// Token: 0x04005B7B RID: 23419
	[NonSerialized]
	public unsafe uint* PUint_0;

	// Token: 0x04005B7C RID: 23420
	[NonSerialized]
	public byte[] Byte_0;

	// Token: 0x04005B7D RID: 23421
	[NonSerialized]
	public int Int_0;

	// Token: 0x04005B7E RID: 23422
	[NonSerialized]
	public int Int_1;

	// Token: 0x04005B7F RID: 23423
	[NonSerialized]
	public int Int_2;

	// Token: 0x04005B80 RID: 23424
	[NonSerialized]
	public ulong Ulong_0;

	// Token: 0x04005B81 RID: 23425
	[NonSerialized]
	public int Int_3;

	// Token: 0x04005B82 RID: 23426
	[NonSerialized]
	public int Int_4;

	// Token: 0x04005B83 RID: 23427
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04005B84 RID: 23428
	[NonSerialized]
	public bool Bool_1;
}
