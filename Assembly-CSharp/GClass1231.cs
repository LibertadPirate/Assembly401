using System;
using System.Runtime.CompilerServices;

// Token: 0x02000BD5 RID: 3029
public class GClass1231
{
	// Token: 0x17000D88 RID: 3464
	// (get) Token: 0x06005E6B RID: 24171 RVA: 0x001B719F File Offset: 0x001B539F
	public int Position
	{
		get
		{
			return this.Int_2;
		}
	}

	// Token: 0x06005E6C RID: 24172 RVA: 0x003F951C File Offset: 0x003F771C
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint Read(int bits)
	{
		uint num = 0U;
		switch (bits)
		{
		case 1:
			num |= this.method_0();
			break;
		case 2:
			num |= (this.method_0() | this.method_0() << 1);
			break;
		case 3:
			num |= (this.method_0() | this.method_0() << 1 | this.method_0() << 2);
			break;
		case 4:
			num |= (this.method_0() | this.method_0() << 1 | this.method_0() << 2 | this.method_0() << 3);
			break;
		case 5:
			num |= (this.method_0() | this.method_0() << 1 | this.method_0() << 2 | this.method_0() << 3 | this.method_0() << 4);
			break;
		case 6:
			num |= (this.method_0() | this.method_0() << 1 | this.method_0() << 2 | this.method_0() << 3 | this.method_0() << 4 | this.method_0() << 5);
			break;
		case 7:
			num |= (this.method_0() | this.method_0() << 1 | this.method_0() << 2 | this.method_0() << 3 | this.method_0() << 4 | this.method_0() << 5 | this.method_0() << 6);
			break;
		case 8:
			num |= (this.method_0() | this.method_0() << 1 | this.method_0() << 2 | this.method_0() << 3 | this.method_0() << 4 | this.method_0() << 5 | this.method_0() << 6 | this.method_0() << 7);
			break;
		}
		return num;
	}

	// Token: 0x06005E6D RID: 24173 RVA: 0x001B71A7 File Offset: 0x001B53A7
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetOffset(int offset)
	{
		this.Int_2 = offset;
		this.Int_1 = 8;
	}

	// Token: 0x06005E6E RID: 24174 RVA: 0x001B71B7 File Offset: 0x001B53B7
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Reset(byte[] buffer)
	{
		this.Byte_0 = buffer;
		this.Int_2 = 0;
		this.Int_1 = 8;
	}

	// Token: 0x06005E6F RID: 24175 RVA: 0x003F96C0 File Offset: 0x003F78C0
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint method_0()
	{
		if (this.Int_1 == 0)
		{
			this.Int_2++;
			this.Int_1 = 7;
			return (uint)(this.Byte_0[this.Int_2] & 1);
		}
		uint result = (uint)(this.Byte_0[this.Int_2] >> 8 - this.Int_1 & 1);
		this.Int_1--;
		return result;
	}

	// Token: 0x0400537B RID: 21371
	[NonSerialized]
	public const int Int_0 = 8;

	// Token: 0x0400537C RID: 21372
	[NonSerialized]
	public byte[] Byte_0;

	// Token: 0x0400537D RID: 21373
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400537E RID: 21374
	[NonSerialized]
	public int Int_2;
}
