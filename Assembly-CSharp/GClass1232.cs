using System;
using System.Runtime.CompilerServices;

// Token: 0x02000BD6 RID: 3030
public class GClass1232
{
	// Token: 0x17000D89 RID: 3465
	// (get) Token: 0x06005E71 RID: 24177 RVA: 0x001B71D6 File Offset: 0x001B53D6
	public byte[] Buffer
	{
		get
		{
			return this.Byte_0;
		}
	}

	// Token: 0x17000D8A RID: 3466
	// (get) Token: 0x06005E72 RID: 24178 RVA: 0x001B71DE File Offset: 0x001B53DE
	public int Length
	{
		get
		{
			return this.Int_1;
		}
	}

	// Token: 0x06005E73 RID: 24179 RVA: 0x001B71E6 File Offset: 0x001B53E6
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Reset()
	{
		this.Byte_1 = 0;
		this.Int_0 = 0;
		this.Int_1 = 0;
	}

	// Token: 0x06005E74 RID: 24180 RVA: 0x003F9724 File Offset: 0x003F7924
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int Write(uint value, int bits)
	{
		int num = 0;
		for (int i = 0; i < bits; i++)
		{
			uint singleBit = value >> i & 1U;
			this.method_0(singleBit);
			num++;
		}
		return num;
	}

	// Token: 0x06005E75 RID: 24181 RVA: 0x001B71FD File Offset: 0x001B53FD
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Flush()
	{
		if (this.Int_0 != 0)
		{
			this.method_1();
		}
		this.Byte_1 = 0;
		this.Int_0 = 0;
	}

	// Token: 0x06005E76 RID: 24182 RVA: 0x003F9754 File Offset: 0x003F7954
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void method_0(uint singleBit)
	{
		if (this.Int_0 == 8)
		{
			this.method_1();
			this.Byte_1 = 0;
			this.Int_0 = 0;
		}
		if (singleBit != 0U)
		{
			this.Byte_1 |= (byte)(singleBit << this.Int_0);
		}
		this.Int_0++;
	}

	// Token: 0x06005E77 RID: 24183 RVA: 0x001B721B File Offset: 0x001B541B
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void method_1()
	{
		this.Byte_0[this.Int_1] = this.Byte_1;
		this.Int_1++;
	}

	// Token: 0x0400537F RID: 21375
	[NonSerialized]
	public const uint Uint_0 = 1U;

	// Token: 0x04005380 RID: 21376
	[NonSerialized]
	public byte[] Byte_0 = new byte[65536];

	// Token: 0x04005381 RID: 21377
	[NonSerialized]
	public byte Byte_1;

	// Token: 0x04005382 RID: 21378
	[NonSerialized]
	public int Int_0;

	// Token: 0x04005383 RID: 21379
	[NonSerialized]
	public int Int_1;
}
