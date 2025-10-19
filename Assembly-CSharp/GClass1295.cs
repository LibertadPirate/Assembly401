using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000CA8 RID: 3240
public abstract class GClass1295
{
	// Token: 0x06006481 RID: 25729 RVA: 0x0041F22C File Offset: 0x0041D42C
	public static bool ScaleToLong(float value, float precision, out long result)
	{
		if (precision == 0f)
		{
			throw new DivideByZeroException("ScaleToLong: precision=0 would cause null division. If rounding isn't wanted, don't call this function.");
		}
		bool result2;
		try
		{
			result = Convert.ToInt64(value / precision);
			result2 = true;
		}
		catch (OverflowException)
		{
			result = ((value > 0f) ? long.MaxValue : long.MinValue);
			result2 = false;
		}
		return result2;
	}

	// Token: 0x06006482 RID: 25730 RVA: 0x001BAE0B File Offset: 0x001B900B
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool ScaleToLong(Vector3 value, float precision, out long x, out long y, out long z)
	{
		return true & GClass1295.ScaleToLong(value.x, precision, out x) & GClass1295.ScaleToLong(value.y, precision, out y) & GClass1295.ScaleToLong(value.z, precision, out z);
	}

	// Token: 0x06006483 RID: 25731 RVA: 0x001BAE39 File Offset: 0x001B9039
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool ScaleToLong(Vector3 value, float precision, out GStruct126 quantized)
	{
		quantized = GStruct126.zero;
		return GClass1295.ScaleToLong(value, precision, out quantized.x, out quantized.y, out quantized.z);
	}

	// Token: 0x06006484 RID: 25732 RVA: 0x001BAE5F File Offset: 0x001B905F
	public static float ScaleToFloat(long value, float precision)
	{
		if (precision == 0f)
		{
			throw new DivideByZeroException("ScaleToLong: precision=0 would cause null division. If rounding isn't wanted, don't call this function.");
		}
		return (float)value * precision;
	}

	// Token: 0x06006485 RID: 25733 RVA: 0x0041F290 File Offset: 0x0041D490
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 ScaleToFloat(long x, long y, long z, float precision)
	{
		Vector3 result;
		result.x = GClass1295.ScaleToFloat(x, precision);
		result.y = GClass1295.ScaleToFloat(y, precision);
		result.z = GClass1295.ScaleToFloat(z, precision);
		return result;
	}

	// Token: 0x06006486 RID: 25734 RVA: 0x001BAE78 File Offset: 0x001B9078
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 ScaleToFloat(GStruct126 value, float precision)
	{
		return GClass1295.ScaleToFloat(value.x, value.y, value.z, precision);
	}

	// Token: 0x06006487 RID: 25735 RVA: 0x0041F2C8 File Offset: 0x0041D4C8
	public static ushort ScaleFloatToUShort(float value, float minValue, float maxValue, ushort minTarget, ushort maxTarget)
	{
		int num = (int)(maxTarget - minTarget);
		float num2 = maxValue - minValue;
		float num3 = value - minValue;
		return minTarget + (ushort)(num3 / num2 * (float)num);
	}

	// Token: 0x06006488 RID: 25736 RVA: 0x0041F2EC File Offset: 0x0041D4EC
	public static float ScaleUShortToFloat(ushort value, ushort minValue, ushort maxValue, float minTarget, float maxTarget)
	{
		float num = maxTarget - minTarget;
		ushort num2 = maxValue - minValue;
		ushort num3 = value - minValue;
		return minTarget + (float)num3 / (float)num2 * num;
	}

	// Token: 0x06006489 RID: 25737 RVA: 0x0041F314 File Offset: 0x0041D514
	public static int LargestAbsoluteComponentIndex(Vector4 value, out float largestAbs, out Vector3 withoutLargest)
	{
		Vector4 vector = new Vector4(Mathf.Abs(value.x), Mathf.Abs(value.y), Mathf.Abs(value.z), Mathf.Abs(value.w));
		largestAbs = vector.x;
		withoutLargest = new Vector3(value.y, value.z, value.w);
		int result = 0;
		if (vector.y > largestAbs)
		{
			result = 1;
			largestAbs = vector.y;
			withoutLargest = new Vector3(value.x, value.z, value.w);
		}
		if (vector.z > largestAbs)
		{
			result = 2;
			largestAbs = vector.z;
			withoutLargest = new Vector3(value.x, value.y, value.w);
		}
		if (vector.w > largestAbs)
		{
			result = 3;
			largestAbs = vector.w;
			withoutLargest = new Vector3(value.x, value.y, value.z);
		}
		return result;
	}

	// Token: 0x0600648A RID: 25738 RVA: 0x001BAE92 File Offset: 0x001B9092
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float smethod_0(Quaternion q, int element)
	{
		switch (element)
		{
		case 0:
			return q.x;
		case 1:
			return q.y;
		case 2:
			return q.z;
		case 3:
			return q.w;
		default:
			return 0f;
		}
	}

	// Token: 0x0600648B RID: 25739 RVA: 0x0041F410 File Offset: 0x0041D610
	public static uint CompressQuaternion(Quaternion q)
	{
		float num2;
		Vector3 vector;
		int num = GClass1295.LargestAbsoluteComponentIndex(new Vector4(q.x, q.y, q.z, q.w), out num2, out vector);
		if (GClass1295.smethod_0(q, num) < 0f)
		{
			vector = -vector;
		}
		ushort num3 = GClass1295.ScaleFloatToUShort(vector.x, -0.707107f, 0.707107f, 0, 1023);
		ushort num4 = GClass1295.ScaleFloatToUShort(vector.y, -0.707107f, 0.707107f, 0, 1023);
		ushort num5 = GClass1295.ScaleFloatToUShort(vector.z, -0.707107f, 0.707107f, 0, 1023);
		return (uint)(num << 30 | (int)num3 << 20 | (int)num4 << 10 | (int)num5);
	}

	// Token: 0x0600648C RID: 25740 RVA: 0x001BAECB File Offset: 0x001B90CB
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Quaternion smethod_1(Quaternion value)
	{
		Vector4 vector = new Vector4(value.x, value.y, value.z, value.w);
		if (Vector4.Dot(vector, vector) <= 1.1754944E-38f)
		{
			return Quaternion.identity;
		}
		return value.normalized;
	}

	// Token: 0x0600648D RID: 25741 RVA: 0x0041F4C0 File Offset: 0x0041D6C0
	public static Quaternion DecompressQuaternion(uint data)
	{
		ushort value = (ushort)(data & 1023U);
		ushort value2 = (ushort)(data >> 10 & 1023U);
		ushort value3 = (ushort)(data >> 20 & 1023U);
		int num = (int)(data >> 30);
		float num2 = GClass1295.ScaleUShortToFloat(value3, 0, 1023, -0.707107f, 0.707107f);
		float num3 = GClass1295.ScaleUShortToFloat(value2, 0, 1023, -0.707107f, 0.707107f);
		float num4 = GClass1295.ScaleUShortToFloat(value, 0, 1023, -0.707107f, 0.707107f);
		float num5 = Mathf.Sqrt(1f - num2 * num2 - num3 * num3 - num4 * num4);
		Vector4 vector;
		switch (num)
		{
		case 0:
			vector = new Vector4(num5, num2, num3, num4);
			break;
		case 1:
			vector = new Vector4(num2, num5, num3, num4);
			break;
		case 2:
			vector = new Vector4(num2, num3, num5, num4);
			break;
		default:
			vector = new Vector4(num2, num3, num4, num5);
			break;
		}
		return GClass1295.smethod_1(new Quaternion(vector.x, vector.y, vector.z, vector.w));
	}

	// Token: 0x0600648E RID: 25742 RVA: 0x0041F5B8 File Offset: 0x0041D7B8
	public static void CompressVarUInt(EFTWriterClass writer, ulong value)
	{
		if (value <= 240UL)
		{
			writer.WriteByte((byte)value);
			return;
		}
		if (value <= 2287UL)
		{
			writer.WriteByte((byte)((value - 240UL >> 8) + 241UL));
			writer.WriteByte((byte)(value - 240UL & 255UL));
			return;
		}
		if (value <= 67823UL)
		{
			writer.WriteByte(249);
			writer.WriteByte((byte)(value - 2288UL >> 8));
			writer.WriteByte((byte)(value - 2288UL & 255UL));
			return;
		}
		if (value <= 16777215UL)
		{
			writer.WriteByte(250);
			writer.WriteByte((byte)(value & 255UL));
			writer.WriteByte((byte)(value >> 8 & 255UL));
			writer.WriteByte((byte)(value >> 16 & 255UL));
			return;
		}
		if (value <= 4294967295UL)
		{
			writer.WriteByte(251);
			writer.WriteByte((byte)(value & 255UL));
			writer.WriteByte((byte)(value >> 8 & 255UL));
			writer.WriteByte((byte)(value >> 16 & 255UL));
			writer.WriteByte((byte)(value >> 24 & 255UL));
			return;
		}
		if (value <= 1099511627775UL)
		{
			writer.WriteByte(252);
			writer.WriteByte((byte)(value & 255UL));
			writer.WriteByte((byte)(value >> 8 & 255UL));
			writer.WriteByte((byte)(value >> 16 & 255UL));
			writer.WriteByte((byte)(value >> 24 & 255UL));
			writer.WriteByte((byte)(value >> 32 & 255UL));
			return;
		}
		if (value <= 281474976710655UL)
		{
			writer.WriteByte(253);
			writer.WriteByte((byte)(value & 255UL));
			writer.WriteByte((byte)(value >> 8 & 255UL));
			writer.WriteByte((byte)(value >> 16 & 255UL));
			writer.WriteByte((byte)(value >> 24 & 255UL));
			writer.WriteByte((byte)(value >> 32 & 255UL));
			writer.WriteByte((byte)(value >> 40 & 255UL));
			return;
		}
		if (value <= 72057594037927935UL)
		{
			writer.WriteByte(254);
			writer.WriteByte((byte)(value & 255UL));
			writer.WriteByte((byte)(value >> 8 & 255UL));
			writer.WriteByte((byte)(value >> 16 & 255UL));
			writer.WriteByte((byte)(value >> 24 & 255UL));
			writer.WriteByte((byte)(value >> 32 & 255UL));
			writer.WriteByte((byte)(value >> 40 & 255UL));
			writer.WriteByte((byte)(value >> 48 & 255UL));
			return;
		}
		writer.WriteByte(byte.MaxValue);
		writer.WriteByte((byte)(value & 255UL));
		writer.WriteByte((byte)(value >> 8 & 255UL));
		writer.WriteByte((byte)(value >> 16 & 255UL));
		writer.WriteByte((byte)(value >> 24 & 255UL));
		writer.WriteByte((byte)(value >> 32 & 255UL));
		writer.WriteByte((byte)(value >> 40 & 255UL));
		writer.WriteByte((byte)(value >> 48 & 255UL));
		writer.WriteByte((byte)(value >> 56 & 255UL));
	}

	// Token: 0x0600648F RID: 25743 RVA: 0x0041F990 File Offset: 0x0041DB90
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CompressVarInt(EFTWriterClass writer, long i)
	{
		ulong value = (ulong)(i >> 63 ^ i << 1);
		GClass1295.CompressVarUInt(writer, value);
	}

	// Token: 0x06006490 RID: 25744 RVA: 0x0041F9B0 File Offset: 0x0041DBB0
	public static ulong DecompressVarUInt(EFTReaderClass reader)
	{
		byte b = reader.ReadByte();
		if (b < 241)
		{
			return (ulong)b;
		}
		byte b2 = reader.ReadByte();
		if (b <= 248)
		{
			return 240UL + ((ulong)b - 241UL << 8) + (ulong)b2;
		}
		byte b3 = reader.ReadByte();
		if (b == 249)
		{
			return 2288UL + ((ulong)b2 << 8) + (ulong)b3;
		}
		byte b4 = reader.ReadByte();
		if (b == 250)
		{
			return (ulong)b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16);
		}
		byte b5 = reader.ReadByte();
		if (b == 251)
		{
			return (ulong)b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16) + ((ulong)b5 << 24);
		}
		byte b6 = reader.ReadByte();
		if (b == 252)
		{
			return (ulong)b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16) + ((ulong)b5 << 24) + ((ulong)b6 << 32);
		}
		byte b7 = reader.ReadByte();
		if (b == 253)
		{
			return (ulong)b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16) + ((ulong)b5 << 24) + ((ulong)b6 << 32) + ((ulong)b7 << 40);
		}
		byte b8 = reader.ReadByte();
		if (b == 254)
		{
			return (ulong)b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16) + ((ulong)b5 << 24) + ((ulong)b6 << 32) + ((ulong)b7 << 40) + ((ulong)b8 << 48);
		}
		byte b9 = reader.ReadByte();
		if (b == 255)
		{
			return (ulong)b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16) + ((ulong)b5 << 24) + ((ulong)b6 << 32) + ((ulong)b7 << 40) + ((ulong)b8 << 48) + ((ulong)b9 << 56);
		}
		throw new IndexOutOfRangeException(string.Format("DecompressVarInt failure: {0}", b));
	}

	// Token: 0x06006491 RID: 25745 RVA: 0x0041FB50 File Offset: 0x0041DD50
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static long DecompressVarInt(EFTReaderClass reader)
	{
		ulong num = GClass1295.DecompressVarUInt(reader);
		return (long)(num >> 1 ^ -(long)(num & 1UL));
	}

	// Token: 0x06006492 RID: 25746 RVA: 0x001BAF04 File Offset: 0x001B9104
	public static short ScaleFloatToShort(float value, float minValue, float maxValue)
	{
		return GClass1295.ScaleFloatToShort(value, minValue, maxValue, short.MinValue, short.MaxValue);
	}

	// Token: 0x06006493 RID: 25747 RVA: 0x0041FB74 File Offset: 0x0041DD74
	public static short ScaleFloatToShort(float value, float minValue, float maxValue, short minTarget, short maxTarget)
	{
		int num = (int)(maxTarget - minTarget);
		float num2 = maxValue - minValue;
		float num3 = Mathf.Clamp(value, minValue, maxValue) - minValue;
		return minTarget + (short)(num3 / num2 * (float)num);
	}

	// Token: 0x06006494 RID: 25748 RVA: 0x001BAF18 File Offset: 0x001B9118
	public static float ScaleShortToFloat(short value, float minTarget, float maxTarget)
	{
		return GClass1295.ScaleShortToFloat(value, short.MinValue, short.MaxValue, minTarget, maxTarget);
	}

	// Token: 0x06006495 RID: 25749 RVA: 0x0041FBA0 File Offset: 0x0041DDA0
	public static float ScaleShortToFloat(short value, short minValue, short maxValue, float minTarget, float maxTarget)
	{
		float num = maxTarget - minTarget;
		ushort num2 = (ushort)(maxValue - minValue);
		ushort num3 = (ushort)(Mathf.Clamp((int)value, (int)minValue, (int)maxValue) - (int)minValue);
		return minTarget + (float)num3 / (float)num2 * num;
	}

	// Token: 0x06006496 RID: 25750 RVA: 0x001BAF2C File Offset: 0x001B912C
	public static byte ScaleFloatToByte(float value, float minValue, float maxValue)
	{
		return GClass1295.ScaleFloatToByte(value, minValue, maxValue, 0, byte.MaxValue);
	}

	// Token: 0x06006497 RID: 25751 RVA: 0x0041FBCC File Offset: 0x0041DDCC
	public static byte ScaleFloatToByte(float value, float minValue, float maxValue, byte minTarget, byte maxTarget)
	{
		int num = (int)(maxTarget - minTarget);
		float num2 = maxValue - minValue;
		float num3 = Mathf.Clamp(value, minValue, maxValue) - minValue;
		return minTarget + (byte)(num3 / num2 * (float)num);
	}

	// Token: 0x06006498 RID: 25752 RVA: 0x001BAF3C File Offset: 0x001B913C
	public static float ScaleByteToFloat(byte value, float minTarget, float maxTarget)
	{
		return GClass1295.ScaleByteToFloat(value, 0, byte.MaxValue, minTarget, maxTarget);
	}

	// Token: 0x06006499 RID: 25753 RVA: 0x0041FBF8 File Offset: 0x0041DDF8
	public static float ScaleByteToFloat(byte value, byte minValue, byte maxValue, float minTarget, float maxTarget)
	{
		float num = maxTarget - minTarget;
		byte b = maxValue - minValue;
		byte b2 = (byte)(Mathf.Clamp((int)value, (int)minValue, (int)maxValue) - (int)minValue);
		return minTarget + (float)b2 / (float)b * num;
	}

	// Token: 0x0600649A RID: 25754 RVA: 0x001BAF4C File Offset: 0x001B914C
	public static byte ScaleIntToByte(int value, int minValue, int maxValue)
	{
		return GClass1295.ScaleIntToByte(value, minValue, maxValue, 0, byte.MaxValue);
	}

	// Token: 0x0600649B RID: 25755 RVA: 0x0041FC24 File Offset: 0x0041DE24
	public static byte ScaleIntToByte(int value, int minValue, int maxValue, byte minTarget, byte maxTarget)
	{
		int num = (int)(maxTarget - minTarget);
		float num2 = (float)(maxValue - minValue);
		float num3 = (float)(Mathf.Clamp(value, minValue, maxValue) - minValue);
		return minTarget + (byte)(num3 / num2 * (float)num);
	}

	// Token: 0x0600649C RID: 25756 RVA: 0x001BAF5C File Offset: 0x001B915C
	public static int ScaleByteToInt(byte value, int minTarget, int maxTarget)
	{
		return GClass1295.ScaleByteToInt(value, 0, byte.MaxValue, minTarget, maxTarget);
	}

	// Token: 0x0600649D RID: 25757 RVA: 0x0041FC54 File Offset: 0x0041DE54
	public static int ScaleByteToInt(byte value, byte minValue, byte maxValue, int minTarget, int maxTarget)
	{
		float num = (float)(maxTarget - minTarget);
		byte b = maxValue - minValue;
		byte b2 = (byte)(Mathf.Clamp((int)value, (int)minValue, (int)maxValue) - (int)minValue);
		return (int)((float)minTarget + (float)b2 / (float)b * num);
	}

	// Token: 0x0600649E RID: 25758 RVA: 0x001BAF6C File Offset: 0x001B916C
	public static GStruct123 ScaleToVector3Short(Vector3 value, float minValue, float maxValue)
	{
		return GClass1295.ScaleToVector3Short(value, minValue, maxValue, short.MinValue, short.MaxValue);
	}

	// Token: 0x0600649F RID: 25759 RVA: 0x001BAF80 File Offset: 0x001B9180
	public static GStruct123 ScaleToVector3Short(Vector3 value, float minValue, float maxValue, short minTarget, short maxTarget)
	{
		return new GStruct123(GClass1295.ScaleFloatToShort(value.x, minValue, maxValue, minTarget, maxTarget), GClass1295.ScaleFloatToShort(value.y, minValue, maxValue, minTarget, maxTarget), GClass1295.ScaleFloatToShort(value.z, minValue, maxValue, minTarget, maxTarget));
	}

	// Token: 0x060064A0 RID: 25760 RVA: 0x001BAFB7 File Offset: 0x001B91B7
	public static Vector3 ScaleFromVector3Short(GStruct123 value, float minTarget, float maxTarget)
	{
		return GClass1295.ScaleFromVector3Short(value, short.MinValue, short.MaxValue, minTarget, maxTarget);
	}

	// Token: 0x060064A1 RID: 25761 RVA: 0x001BAFCB File Offset: 0x001B91CB
	public static Vector3 ScaleFromVector3Short(GStruct123 value, short minValue, short maxValue, float minTarget, float maxTarget)
	{
		return new Vector3(GClass1295.ScaleShortToFloat(value.x, minValue, maxValue, minTarget, maxTarget), GClass1295.ScaleShortToFloat(value.y, minValue, maxValue, minTarget, maxTarget), GClass1295.ScaleShortToFloat(value.z, minValue, maxValue, minTarget, maxTarget));
	}

	// Token: 0x060064A2 RID: 25762 RVA: 0x001BB002 File Offset: 0x001B9202
	public static GStruct122 ScaleToVector3Byte(Vector3 value, float minValue, float maxValue)
	{
		return GClass1295.ScaleToVector3Byte(value, minValue, maxValue, 0, byte.MaxValue);
	}

	// Token: 0x060064A3 RID: 25763 RVA: 0x001BB012 File Offset: 0x001B9212
	public static GStruct122 ScaleToVector3Byte(Vector3 value, float minValue, float maxValue, byte minTarget, byte maxTarget)
	{
		return new GStruct122(GClass1295.ScaleFloatToByte(value.x, minValue, maxValue, minTarget, maxTarget), GClass1295.ScaleFloatToByte(value.y, minValue, maxValue, minTarget, maxTarget), GClass1295.ScaleFloatToByte(value.z, minValue, maxValue, minTarget, maxTarget));
	}

	// Token: 0x060064A4 RID: 25764 RVA: 0x001BB049 File Offset: 0x001B9249
	public static Vector3 ScaleFromVector3Byte(GStruct122 value, float minTarget, float maxTarget)
	{
		return GClass1295.ScaleFromVector3Byte(value, 0, byte.MaxValue, minTarget, maxTarget);
	}

	// Token: 0x060064A5 RID: 25765 RVA: 0x001BB059 File Offset: 0x001B9259
	public static Vector3 ScaleFromVector3Byte(GStruct122 value, byte minValue, byte maxValue, float minTarget, float maxTarget)
	{
		return new Vector3(GClass1295.ScaleByteToFloat(value.x, minValue, maxValue, minTarget, maxTarget), GClass1295.ScaleByteToFloat(value.y, minValue, maxValue, minTarget, maxTarget), GClass1295.ScaleByteToFloat(value.z, minValue, maxValue, minTarget, maxTarget));
	}

	// Token: 0x060064A6 RID: 25766 RVA: 0x001BB090 File Offset: 0x001B9290
	public static GStruct121 ScaleToVector2Short(Vector2 value, float minValue, float maxValue)
	{
		return GClass1295.ScaleToVector2Short(value, minValue, maxValue, short.MinValue, short.MaxValue);
	}

	// Token: 0x060064A7 RID: 25767 RVA: 0x001BB0A4 File Offset: 0x001B92A4
	public static GStruct121 ScaleToVector2Short(Vector2 value, float minValue, float maxValue, short minTarget, short maxTarget)
	{
		return new GStruct121(GClass1295.ScaleFloatToShort(value.x, minValue, maxValue, minTarget, maxTarget), GClass1295.ScaleFloatToShort(value.y, minValue, maxValue, minTarget, maxTarget));
	}

	// Token: 0x060064A8 RID: 25768 RVA: 0x001BB0CB File Offset: 0x001B92CB
	public static Vector2 ScaleFromVector2Short(GStruct121 value, short minTarget, short maxTarget)
	{
		return GClass1295.ScaleFromVector2Short(value, short.MinValue, short.MaxValue, (float)minTarget, (float)maxTarget);
	}

	// Token: 0x060064A9 RID: 25769 RVA: 0x001BB0E1 File Offset: 0x001B92E1
	public static Vector2 ScaleFromVector2Short(GStruct121 value, short minValue, short maxValue, float minTarget, float maxTarget)
	{
		return new Vector2(GClass1295.ScaleShortToFloat(value.x, minValue, maxValue, minTarget, maxTarget), GClass1295.ScaleShortToFloat(value.y, minValue, maxValue, minTarget, maxTarget));
	}

	// Token: 0x060064AA RID: 25770 RVA: 0x001BB108 File Offset: 0x001B9308
	public static GStruct120 ScaleToVector2Byte(Vector2 value, float minValue, float maxValue)
	{
		return GClass1295.ScaleToVector2Byte(value, minValue, maxValue, 0, byte.MaxValue);
	}

	// Token: 0x060064AB RID: 25771 RVA: 0x001BB118 File Offset: 0x001B9318
	public static GStruct120 ScaleToVector2Byte(Vector2 value, float minValue, float maxValue, byte minTarget, byte maxTarget)
	{
		return new GStruct120(GClass1295.ScaleFloatToByte(value.x, minValue, maxValue, minTarget, maxTarget), GClass1295.ScaleFloatToByte(value.y, minValue, maxValue, minTarget, maxTarget));
	}

	// Token: 0x060064AC RID: 25772 RVA: 0x001BB13F File Offset: 0x001B933F
	public static Vector2 ScaleFromVector2Byte(GStruct120 value, float minTarget, float maxTarget)
	{
		return GClass1295.ScaleFromVector2Byte(value, 0, byte.MaxValue, minTarget, maxTarget);
	}

	// Token: 0x060064AD RID: 25773 RVA: 0x001BB14F File Offset: 0x001B934F
	public static Vector2 ScaleFromVector2Byte(GStruct120 value, byte minValue, byte maxValue, float minTarget, float maxTarget)
	{
		return new Vector2(GClass1295.ScaleByteToFloat(value.x, minValue, maxValue, minTarget, maxTarget), GClass1295.ScaleByteToFloat(value.y, minValue, maxValue, minTarget, maxTarget));
	}

	// Token: 0x060064AE RID: 25774 RVA: 0x001BB176 File Offset: 0x001B9376
	public static void AttachToMask(ref byte mask, byte index, bool value)
	{
		if (!value)
		{
			return;
		}
		mask |= (byte)(1 << (int)index);
	}

	// Token: 0x060064AF RID: 25775 RVA: 0x001BB189 File Offset: 0x001B9389
	public static bool AttachedToMask(byte mask, byte index)
	{
		return (int)mask == ((int)mask | 1 << (int)index);
	}

	// Token: 0x04005910 RID: 22800
	[NonSerialized]
	public const float Float_0 = -0.707107f;

	// Token: 0x04005911 RID: 22801
	[NonSerialized]
	public const float Float_1 = 0.707107f;

	// Token: 0x04005912 RID: 22802
	[NonSerialized]
	public const ushort Ushort_0 = 1023;
}
