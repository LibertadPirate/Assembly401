using System;

// Token: 0x02000E6F RID: 3695
public abstract class GClass1515
{
	// Token: 0x06007251 RID: 29265 RVA: 0x001C4BBA File Offset: 0x001C2DBA
	public static int Write(this byte[] buffer, byte value, int offset = 0)
	{
		buffer[offset] = value;
		return 1;
	}

	// Token: 0x06007252 RID: 29266 RVA: 0x001C4BC1 File Offset: 0x001C2DC1
	public static int Write(this byte[] buffer, ushort value, int offset = 0)
	{
		buffer[offset++] = (byte)value;
		buffer[offset] = (byte)(value >> 8);
		return 2;
	}

	// Token: 0x06007253 RID: 29267 RVA: 0x001C4BD7 File Offset: 0x001C2DD7
	public static int Write(this byte[] buffer, uint value, int offset = 0)
	{
		buffer[offset++] = (byte)value;
		buffer[offset++] = (byte)(value >> 8);
		buffer[offset++] = (byte)(value >> 16);
		buffer[offset] = (byte)(value >> 24);
		return 4;
	}

	// Token: 0x06007254 RID: 29268 RVA: 0x0044F72C File Offset: 0x0044D92C
	public static int WriteUInt64(this byte[] buffer, ulong value, int offset = 0)
	{
		buffer[offset++] = (byte)value;
		buffer[offset++] = (byte)(value >> 8);
		buffer[offset++] = (byte)(value >> 16);
		buffer[offset++] = (byte)(value >> 24);
		buffer[offset++] = (byte)(value >> 32);
		buffer[offset++] = (byte)(value >> 40);
		buffer[offset++] = (byte)(value >> 48);
		buffer[offset] = (byte)(value >> 56);
		return 8;
	}

	// Token: 0x06007255 RID: 29269 RVA: 0x0044F7A8 File Offset: 0x0044D9A8
	public static int WritePackedUInt64(this byte[] buffer, ulong value, int offset = 0)
	{
		if (value <= 240UL)
		{
			buffer[offset++] = (byte)value;
		}
		else if (value <= 2287UL)
		{
			buffer[offset++] = (byte)((value - 240UL) / 256UL + 241UL);
			buffer[offset++] = (byte)((value - 240UL) % 256UL);
		}
		else if (value <= 67823UL)
		{
			buffer[offset++] = 249;
			buffer[offset++] = (byte)((value - 2288UL) / 256UL);
			buffer[offset++] = (byte)((value - 2288UL) % 256UL);
		}
		else if (value <= 16777215UL)
		{
			buffer[offset++] = 250;
			buffer[offset++] = (byte)(value & 255UL);
			buffer[offset++] = (byte)(value >> 8 & 255UL);
			buffer[offset++] = (byte)(value >> 16 & 255UL);
		}
		else if (value <= 4294967295UL)
		{
			buffer[offset++] = 251;
			buffer[offset++] = (byte)(value & 255UL);
			buffer[offset++] = (byte)(value >> 8 & 255UL);
			buffer[offset++] = (byte)(value >> 16 & 255UL);
			buffer[offset++] = (byte)(value >> 24 & 255UL);
		}
		else if (value <= 1099511627775UL)
		{
			buffer[offset++] = 252;
			buffer[offset++] = (byte)(value & 255UL);
			buffer[offset++] = (byte)(value >> 8 & 255UL);
			buffer[offset++] = (byte)(value >> 16 & 255UL);
			buffer[offset++] = (byte)(value >> 24 & 255UL);
			buffer[offset++] = (byte)(value >> 32 & 255UL);
		}
		else if (value <= 281474976710655UL)
		{
			buffer[offset++] = 253;
			buffer[offset++] = (byte)(value & 255UL);
			buffer[offset++] = (byte)(value >> 8 & 255UL);
			buffer[offset++] = (byte)(value >> 16 & 255UL);
			buffer[offset++] = (byte)(value >> 24 & 255UL);
			buffer[offset++] = (byte)(value >> 32 & 255UL);
			buffer[offset++] = (byte)(value >> 40 & 255UL);
		}
		else if (value <= 72057594037927935UL)
		{
			buffer[offset++] = 254;
			buffer[offset++] = (byte)(value & 255UL);
			buffer[offset++] = (byte)(value >> 8 & 255UL);
			buffer[offset++] = (byte)(value >> 16 & 255UL);
			buffer[offset++] = (byte)(value >> 24 & 255UL);
			buffer[offset++] = (byte)(value >> 32 & 255UL);
			buffer[offset++] = (byte)(value >> 40 & 255UL);
			buffer[offset++] = (byte)(value >> 48 & 255UL);
		}
		else
		{
			buffer[offset++] = byte.MaxValue;
			buffer[offset++] = (byte)(value & 255UL);
			buffer[offset++] = (byte)(value >> 8 & 255UL);
			buffer[offset++] = (byte)(value >> 16 & 255UL);
			buffer[offset++] = (byte)(value >> 24 & 255UL);
			buffer[offset++] = (byte)(value >> 32 & 255UL);
			buffer[offset++] = (byte)(value >> 40 & 255UL);
			buffer[offset++] = (byte)(value >> 48 & 255UL);
			buffer[offset++] = (byte)(value >> 56 & 255UL);
		}
		return offset;
	}

	// Token: 0x06007256 RID: 29270 RVA: 0x001C4C0B File Offset: 0x001C2E0B
	public static int Write(this byte[] buffer, short value, int offset = 0)
	{
		return buffer.Write((ushort)value, offset);
	}

	// Token: 0x06007257 RID: 29271 RVA: 0x001C4C16 File Offset: 0x001C2E16
	public static int Write(this byte[] buffer, int value, int offset = 0)
	{
		return buffer.Write((uint)value, offset);
	}

	// Token: 0x06007258 RID: 29272 RVA: 0x001C4C20 File Offset: 0x001C2E20
	public static int Write(this byte[] buffer, long value, int offset = 0)
	{
		return buffer.Write(value, offset);
	}

	// Token: 0x06007259 RID: 29273 RVA: 0x0044FC68 File Offset: 0x0044DE68
	public unsafe static int Write(this byte[] buffer, float value, int offset = 0)
	{
		uint value2 = *(uint*)(&value);
		return buffer.Write(value2, offset);
	}

	// Token: 0x0600725A RID: 29274 RVA: 0x001C4C2C File Offset: 0x001C2E2C
	public static int Write(this byte[] buffer, DateTime value, int offset = 0)
	{
		return buffer.Write(value.ToBinary(), offset);
	}

	// Token: 0x0600725B RID: 29275 RVA: 0x0044FC84 File Offset: 0x0044DE84
	public static byte ReadByte(this byte[] buffer, ref int offset)
	{
		int num = offset;
		offset = num + 1;
		return buffer[num];
	}

	// Token: 0x0600725C RID: 29276 RVA: 0x0044FC9C File Offset: 0x0044DE9C
	public static ushort ReadUInt16(this byte[] buffer, ref int offset)
	{
		int num = offset;
		offset = num + 1;
		int num2 = (int)buffer[num];
		num = offset;
		offset = num + 1;
		return (ushort)(num2 | (int)buffer[num] << 8);
	}

	// Token: 0x0600725D RID: 29277 RVA: 0x0044FCC4 File Offset: 0x0044DEC4
	public static uint ReadUInt32(this byte[] buffer, ref int offset)
	{
		int num = offset;
		offset = num + 1;
		uint num2 = (uint)buffer[num];
		num = offset;
		offset = num + 1;
		uint num3 = num2 | (uint)((uint)buffer[num] << 8);
		num = offset;
		offset = num + 1;
		uint num4 = num3 | (uint)((uint)buffer[num] << 16);
		num = offset;
		offset = num + 1;
		return num4 | (uint)((uint)buffer[num] << 24);
	}

	// Token: 0x0600725E RID: 29278 RVA: 0x0044FD08 File Offset: 0x0044DF08
	public static ulong ReadUInt64(this byte[] buffer, ref int offset)
	{
		uint num = buffer.ReadUInt32(ref offset);
		return (ulong)buffer.ReadUInt32(ref offset) << 32 | (ulong)num;
	}

	// Token: 0x0600725F RID: 29279 RVA: 0x0044FD2C File Offset: 0x0044DF2C
	public static short ReadInt16(this byte[] buffer, ref int offset)
	{
		int num = offset;
		offset = num + 1;
		int num2 = (int)buffer[num];
		num = offset;
		offset = num + 1;
		return (short)(num2 | (int)buffer[num] << 8);
	}

	// Token: 0x06007260 RID: 29280 RVA: 0x001C4C3C File Offset: 0x001C2E3C
	public static int ReadInt32(this byte[] buffer, ref int offset)
	{
		return (int)buffer.ReadUInt32(ref offset);
	}

	// Token: 0x06007261 RID: 29281 RVA: 0x0044FD54 File Offset: 0x0044DF54
	public static long ReadInt64(this byte[] buffer, ref int offset)
	{
		uint num = buffer.ReadUInt32(ref offset);
		return (long)((ulong)buffer.ReadUInt32(ref offset) << 32 | (ulong)num);
	}

	// Token: 0x06007262 RID: 29282 RVA: 0x0044FD78 File Offset: 0x0044DF78
	public unsafe static float ReadSingle(this byte[] buffer, ref int offset)
	{
		uint num = buffer.ReadUInt32(ref offset);
		return *(float*)(&num);
	}

	// Token: 0x06007263 RID: 29283 RVA: 0x001C4C45 File Offset: 0x001C2E45
	public static DateTime ReadDateTime(this byte[] buffer, ref int offset)
	{
		return DateTime.FromBinary(buffer.ReadInt64(ref offset));
	}

	// Token: 0x06007264 RID: 29284 RVA: 0x0044FD94 File Offset: 0x0044DF94
	public static ulong ReadPackedUInt64(this byte[] buffer, ref int offset)
	{
		byte b = buffer.ReadByte(ref offset);
		if (b < 241)
		{
			return (ulong)b;
		}
		byte b2 = buffer.ReadByte(ref offset);
		if (b >= 241 && b <= 248)
		{
			return 240UL + 256UL * ((ulong)b - 241UL) + (ulong)b2;
		}
		byte b3 = buffer.ReadByte(ref offset);
		if (b == 249)
		{
			return 2288UL + 256UL * (ulong)b2 + (ulong)b3;
		}
		byte b4 = buffer.ReadByte(ref offset);
		if (b == 250)
		{
			return (ulong)b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16);
		}
		byte b5 = buffer.ReadByte(ref offset);
		if (b == 251)
		{
			return (ulong)b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16) + ((ulong)b5 << 24);
		}
		byte b6 = buffer.ReadByte(ref offset);
		if (b == 252)
		{
			return (ulong)b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16) + ((ulong)b5 << 24) + ((ulong)b6 << 32);
		}
		byte b7 = buffer.ReadByte(ref offset);
		if (b == 253)
		{
			return (ulong)b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16) + ((ulong)b5 << 24) + ((ulong)b6 << 32) + ((ulong)b7 << 40);
		}
		byte b8 = buffer.ReadByte(ref offset);
		if (b == 254)
		{
			return (ulong)b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16) + ((ulong)b5 << 24) + ((ulong)b6 << 32) + ((ulong)b7 << 40) + ((ulong)b8 << 48);
		}
		byte b9 = buffer.ReadByte(ref offset);
		if (b == 255)
		{
			return (ulong)b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16) + ((ulong)b5 << 24) + ((ulong)b6 << 32) + ((ulong)b7 << 40) + ((ulong)b8 << 48) + ((ulong)b9 << 56);
		}
		throw new IndexOutOfRangeException("ReadPackedUInt64() failure: " + b.ToString());
	}
}
