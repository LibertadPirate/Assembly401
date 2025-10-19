using System;
using System.Runtime.InteropServices;

// Token: 0x02000E24 RID: 3620
public abstract class GClass1481
{
	// Token: 0x06007019 RID: 28697 RVA: 0x00449F50 File Offset: 0x00448150
	public static void smethod_0(byte[] buffer, int offset, ulong data)
	{
		buffer[offset] = (byte)data;
		buffer[offset + 1] = (byte)(data >> 8);
		buffer[offset + 2] = (byte)(data >> 16);
		buffer[offset + 3] = (byte)(data >> 24);
		buffer[offset + 4] = (byte)(data >> 32);
		buffer[offset + 5] = (byte)(data >> 40);
		buffer[offset + 6] = (byte)(data >> 48);
		buffer[offset + 7] = (byte)(data >> 56);
	}

	// Token: 0x0600701A RID: 28698 RVA: 0x001C2CF1 File Offset: 0x001C0EF1
	public static void smethod_1(byte[] buffer, int offset, int data)
	{
		buffer[offset] = (byte)data;
		buffer[offset + 1] = (byte)(data >> 8);
		buffer[offset + 2] = (byte)(data >> 16);
		buffer[offset + 3] = (byte)(data >> 24);
	}

	// Token: 0x0600701B RID: 28699 RVA: 0x001C2D15 File Offset: 0x001C0F15
	public static void WriteLittleEndian(byte[] buffer, int offset, short data)
	{
		buffer[offset] = (byte)data;
		buffer[offset + 1] = (byte)(data >> 8);
	}

	// Token: 0x0600701C RID: 28700 RVA: 0x00449FA8 File Offset: 0x004481A8
	public static void GetBytes(byte[] bytes, int startIndex, double value)
	{
		GClass1481.Struct258 @struct = new GClass1481.Struct258
		{
			Adouble = value
		};
		GClass1481.smethod_0(bytes, startIndex, @struct.Along);
	}

	// Token: 0x0600701D RID: 28701 RVA: 0x00449FD4 File Offset: 0x004481D4
	public static void GetBytes(byte[] bytes, int startIndex, float value)
	{
		GClass1481.Struct259 @struct = new GClass1481.Struct259
		{
			Afloat = value
		};
		GClass1481.smethod_1(bytes, startIndex, @struct.Aint);
	}

	// Token: 0x0600701E RID: 28702 RVA: 0x001C2D25 File Offset: 0x001C0F25
	public static void GetBytes(byte[] bytes, int startIndex, short value)
	{
		GClass1481.WriteLittleEndian(bytes, startIndex, value);
	}

	// Token: 0x0600701F RID: 28703 RVA: 0x001C2D2F File Offset: 0x001C0F2F
	public static void GetBytes(byte[] bytes, int startIndex, ushort value)
	{
		GClass1481.WriteLittleEndian(bytes, startIndex, (short)value);
	}

	// Token: 0x06007020 RID: 28704 RVA: 0x001C2D3A File Offset: 0x001C0F3A
	public static void GetBytes(byte[] bytes, int startIndex, int value)
	{
		GClass1481.smethod_1(bytes, startIndex, value);
	}

	// Token: 0x06007021 RID: 28705 RVA: 0x001C2D44 File Offset: 0x001C0F44
	public static void GetBytes(byte[] bytes, int startIndex, uint value)
	{
		GClass1481.smethod_1(bytes, startIndex, (int)value);
	}

	// Token: 0x06007022 RID: 28706 RVA: 0x001C2D4E File Offset: 0x001C0F4E
	public static void GetBytes(byte[] bytes, int startIndex, long value)
	{
		GClass1481.smethod_0(bytes, startIndex, (ulong)value);
	}

	// Token: 0x06007023 RID: 28707 RVA: 0x001C2D58 File Offset: 0x001C0F58
	public static void GetBytes(byte[] bytes, int startIndex, ulong value)
	{
		GClass1481.smethod_0(bytes, startIndex, value);
	}

	// Token: 0x020027E8 RID: 10216
	[StructLayout(LayoutKind.Explicit)]
	public struct Struct258
	{
		// Token: 0x0400E6F7 RID: 59127
		[FieldOffset(0)]
		public ulong Along;

		// Token: 0x0400E6F8 RID: 59128
		[FieldOffset(0)]
		public double Adouble;
	}

	// Token: 0x020027E9 RID: 10217
	[StructLayout(LayoutKind.Explicit)]
	public struct Struct259
	{
		// Token: 0x0400E6F9 RID: 59129
		[FieldOffset(0)]
		public int Aint;

		// Token: 0x0400E6FA RID: 59130
		[FieldOffset(0)]
		public float Afloat;
	}
}
