using System;
using System.Runtime.InteropServices;
using UnityEngine;

// Token: 0x02000CA0 RID: 3232
public abstract class GClass1290
{
	// Token: 0x0600642F RID: 25647 RVA: 0x001BAAA8 File Offset: 0x001B8CA8
	public static void WriteByte(this EFTWriterClass writer, byte value)
	{
		writer.method_1<byte>(value);
	}

	// Token: 0x06006430 RID: 25648 RVA: 0x001BAAB1 File Offset: 0x001B8CB1
	public static void WriteByteNullable(this EFTWriterClass writer, byte? value)
	{
		writer.method_2<byte>(value);
	}

	// Token: 0x06006431 RID: 25649 RVA: 0x001BAABA File Offset: 0x001B8CBA
	public static void WriteSByte(this EFTWriterClass writer, sbyte value)
	{
		writer.method_1<sbyte>(value);
	}

	// Token: 0x06006432 RID: 25650 RVA: 0x001BAAC3 File Offset: 0x001B8CC3
	public static void WriteSByteNullable(this EFTWriterClass writer, sbyte? value)
	{
		writer.method_2<sbyte>(value);
	}

	// Token: 0x06006433 RID: 25651 RVA: 0x001BAACC File Offset: 0x001B8CCC
	public static void WriteChar(this EFTWriterClass writer, char value)
	{
		writer.method_1<ushort>((ushort)value);
	}

	// Token: 0x06006434 RID: 25652 RVA: 0x0041EE94 File Offset: 0x0041D094
	public static void WriteCharNullable(this EFTWriterClass writer, char? value)
	{
		char? c = value;
		writer.method_2<ushort>((c != null) ? new ushort?((ushort)c.GetValueOrDefault()) : null);
	}

	// Token: 0x06006435 RID: 25653 RVA: 0x001BAAD5 File Offset: 0x001B8CD5
	public static void WriteBool(this EFTWriterClass writer, bool value)
	{
		writer.method_1<byte>(value ? 1 : 0);
	}

	// Token: 0x06006436 RID: 25654 RVA: 0x0041EECC File Offset: 0x0041D0CC
	public static void WriteBoolNullable(this EFTWriterClass writer, bool? value)
	{
		writer.method_2<byte>((value != null) ? new byte?(value.Value ? 1 : 0) : null);
	}

	// Token: 0x06006437 RID: 25655 RVA: 0x001BAAE5 File Offset: 0x001B8CE5
	public static void WriteShort(this EFTWriterClass writer, short value)
	{
		writer.method_1<short>(value);
	}

	// Token: 0x06006438 RID: 25656 RVA: 0x001BAAEE File Offset: 0x001B8CEE
	public static void WriteShortNullable(this EFTWriterClass writer, short? value)
	{
		writer.method_2<short>(value);
	}

	// Token: 0x06006439 RID: 25657 RVA: 0x001BAAF7 File Offset: 0x001B8CF7
	public static void WriteUShort(this EFTWriterClass writer, ushort value)
	{
		writer.method_1<ushort>(value);
	}

	// Token: 0x0600643A RID: 25658 RVA: 0x001BAB00 File Offset: 0x001B8D00
	public static void WriteUShortNullable(this EFTWriterClass writer, ushort? value)
	{
		writer.method_2<ushort>(value);
	}

	// Token: 0x0600643B RID: 25659 RVA: 0x001BAB09 File Offset: 0x001B8D09
	public static void WriteInt(this EFTWriterClass writer, int value)
	{
		writer.method_1<int>(value);
	}

	// Token: 0x0600643C RID: 25660 RVA: 0x001BAB12 File Offset: 0x001B8D12
	public static void WriteIntNullable(this EFTWriterClass writer, int? value)
	{
		writer.method_2<int>(value);
	}

	// Token: 0x0600643D RID: 25661 RVA: 0x001BAB1B File Offset: 0x001B8D1B
	public static void WriteUInt(this EFTWriterClass writer, uint value)
	{
		writer.method_1<uint>(value);
	}

	// Token: 0x0600643E RID: 25662 RVA: 0x001BAB24 File Offset: 0x001B8D24
	public static void WriteUIntNullable(this EFTWriterClass writer, uint? value)
	{
		writer.method_2<uint>(value);
	}

	// Token: 0x0600643F RID: 25663 RVA: 0x001BAB2D File Offset: 0x001B8D2D
	public static void WriteLong(this EFTWriterClass writer, long value)
	{
		writer.method_1<long>(value);
	}

	// Token: 0x06006440 RID: 25664 RVA: 0x001BAB36 File Offset: 0x001B8D36
	public static void WriteLongNullable(this EFTWriterClass writer, long? value)
	{
		writer.method_2<long>(value);
	}

	// Token: 0x06006441 RID: 25665 RVA: 0x001BAB3F File Offset: 0x001B8D3F
	public static void WriteULong(this EFTWriterClass writer, ulong value)
	{
		writer.method_1<ulong>(value);
	}

	// Token: 0x06006442 RID: 25666 RVA: 0x001BAB48 File Offset: 0x001B8D48
	public static void WriteULongNullable(this EFTWriterClass writer, ulong? value)
	{
		writer.method_2<ulong>(value);
	}

	// Token: 0x06006443 RID: 25667 RVA: 0x001BAB51 File Offset: 0x001B8D51
	public static void WriteFloat(this EFTWriterClass writer, float value)
	{
		writer.method_1<float>(value);
	}

	// Token: 0x06006444 RID: 25668 RVA: 0x001BAB5A File Offset: 0x001B8D5A
	public static void WriteFloatNullable(this EFTWriterClass writer, float? value)
	{
		writer.method_2<float>(value);
	}

	// Token: 0x06006445 RID: 25669 RVA: 0x001BAB63 File Offset: 0x001B8D63
	public static void WriteTimeSpan(this EFTWriterClass writer, TimeSpan value)
	{
		writer.method_1<long>(value.Ticks);
	}

	// Token: 0x06006446 RID: 25670 RVA: 0x001BAB72 File Offset: 0x001B8D72
	public static void WriteDouble(this EFTWriterClass writer, double value)
	{
		writer.method_1<double>(value);
	}

	// Token: 0x06006447 RID: 25671 RVA: 0x001BAB7B File Offset: 0x001B8D7B
	public static void WriteDoubleNullable(this EFTWriterClass writer, double? value)
	{
		writer.method_2<double>(value);
	}

	// Token: 0x06006448 RID: 25672 RVA: 0x001BAB84 File Offset: 0x001B8D84
	public static void WriteDecimal(this EFTWriterClass writer, decimal value)
	{
		writer.method_1<decimal>(value);
	}

	// Token: 0x06006449 RID: 25673 RVA: 0x001BAB8D File Offset: 0x001B8D8D
	public static void WriteDecimalNullable(this EFTWriterClass writer, decimal? value)
	{
		writer.method_2<decimal>(value);
	}

	// Token: 0x0600644A RID: 25674 RVA: 0x0041EF08 File Offset: 0x0041D108
	public static void WriteString(this EFTWriterClass writer, string value)
	{
		if (value == null)
		{
			writer.WriteUShort(0);
			return;
		}
		int maxByteCount = writer.Utf8Encoding_0.GetMaxByteCount(value.Length);
		writer.method_0(writer.Position + 2 + maxByteCount);
		int bytes = writer.Utf8Encoding_0.GetBytes(value, 0, value.Length, writer.Byte_0, writer.Position + 2);
		if (bytes >= 32768)
		{
			throw new IndexOutOfRangeException(string.Format("NetworkWriter.Write(string) too long: {0}. Limit: {1}", bytes, 32768));
		}
		writer.WriteUShort(checked((ushort)(bytes + 1)));
		writer.Position += bytes;
	}

	// Token: 0x0600644B RID: 25675 RVA: 0x001BAB96 File Offset: 0x001B8D96
	public static void WriteBytesAndSizeSegment(this EFTWriterClass writer, ArraySegment<byte> buffer)
	{
		writer.WriteBytesAndSize(buffer.Array, buffer.Offset, buffer.Count);
	}

	// Token: 0x0600644C RID: 25676 RVA: 0x001BABB3 File Offset: 0x001B8DB3
	public static void WriteBytesAndSize(this EFTWriterClass writer, byte[] buffer)
	{
		writer.WriteBytesAndSize(buffer, 0, (buffer != null) ? buffer.Length : 0);
	}

	// Token: 0x0600644D RID: 25677 RVA: 0x001BABC6 File Offset: 0x001B8DC6
	public static void WriteBytesAndSize(this EFTWriterClass writer, byte[] buffer, int offset, int count)
	{
		if (buffer == null)
		{
			writer.WriteUInt(0U);
			return;
		}
		writer.WriteUInt(checked((uint)count) + 1U);
		writer.WriteBytes(buffer, offset, count);
	}

	// Token: 0x0600644E RID: 25678 RVA: 0x001BABE6 File Offset: 0x001B8DE6
	public static void WriteVector2(this EFTWriterClass writer, Vector2 value)
	{
		writer.method_1<Vector2>(value);
	}

	// Token: 0x0600644F RID: 25679 RVA: 0x001BABEF File Offset: 0x001B8DEF
	public static void WriteVector2Nullable(this EFTWriterClass writer, Vector2? value)
	{
		writer.method_2<Vector2>(value);
	}

	// Token: 0x06006450 RID: 25680 RVA: 0x001BABF8 File Offset: 0x001B8DF8
	public static void WriteVector3(this EFTWriterClass writer, Vector3 value)
	{
		writer.method_1<Vector3>(value);
	}

	// Token: 0x06006451 RID: 25681 RVA: 0x001BAC01 File Offset: 0x001B8E01
	public static void WriteVector3Nullable(this EFTWriterClass writer, Vector3? value)
	{
		writer.method_2<Vector3>(value);
	}

	// Token: 0x06006452 RID: 25682 RVA: 0x001BAC0A File Offset: 0x001B8E0A
	public static void WriteVector4(this EFTWriterClass writer, Vector4 value)
	{
		writer.method_1<Vector4>(value);
	}

	// Token: 0x06006453 RID: 25683 RVA: 0x001BAC13 File Offset: 0x001B8E13
	public static void WriteVector4Nullable(this EFTWriterClass writer, Vector4? value)
	{
		writer.method_2<Vector4>(value);
	}

	// Token: 0x06006454 RID: 25684 RVA: 0x001BAC1C File Offset: 0x001B8E1C
	public static void WriteVector2Int(this EFTWriterClass writer, Vector2Int value)
	{
		writer.method_1<Vector2Int>(value);
	}

	// Token: 0x06006455 RID: 25685 RVA: 0x001BAC25 File Offset: 0x001B8E25
	public static void WriteVector2IntNullable(this EFTWriterClass writer, Vector2Int? value)
	{
		writer.method_2<Vector2Int>(value);
	}

	// Token: 0x06006456 RID: 25686 RVA: 0x001BAC2E File Offset: 0x001B8E2E
	public static void WriteVector3Int(this EFTWriterClass writer, Vector3Int value)
	{
		writer.method_1<Vector3Int>(value);
	}

	// Token: 0x06006457 RID: 25687 RVA: 0x001BAC37 File Offset: 0x001B8E37
	public static void WriteVector3IntNullable(this EFTWriterClass writer, Vector3Int? value)
	{
		writer.method_2<Vector3Int>(value);
	}

	// Token: 0x06006458 RID: 25688 RVA: 0x001BAC40 File Offset: 0x001B8E40
	public static void WriteColor(this EFTWriterClass writer, Color value)
	{
		writer.method_1<Color>(value);
	}

	// Token: 0x06006459 RID: 25689 RVA: 0x001BAC49 File Offset: 0x001B8E49
	public static void WriteColorNullable(this EFTWriterClass writer, Color? value)
	{
		writer.method_2<Color>(value);
	}

	// Token: 0x0600645A RID: 25690 RVA: 0x001BAC52 File Offset: 0x001B8E52
	public static void WriteColor32(this EFTWriterClass writer, Color32 value)
	{
		writer.method_1<Color32>(value);
	}

	// Token: 0x0600645B RID: 25691 RVA: 0x001BAC5B File Offset: 0x001B8E5B
	public static void WriteColor32Nullable(this EFTWriterClass writer, Color32? value)
	{
		writer.method_2<Color32>(value);
	}

	// Token: 0x0600645C RID: 25692 RVA: 0x001BAC64 File Offset: 0x001B8E64
	public static void WriteQuaternion(this EFTWriterClass writer, Quaternion value)
	{
		writer.method_1<Quaternion>(value);
	}

	// Token: 0x0600645D RID: 25693 RVA: 0x001BAC6D File Offset: 0x001B8E6D
	public static void WriteQuaternionNullable(this EFTWriterClass writer, Quaternion? value)
	{
		writer.method_2<Quaternion>(value);
	}

	// Token: 0x0600645E RID: 25694 RVA: 0x001BAC76 File Offset: 0x001B8E76
	public static void WriteRect(this EFTWriterClass writer, Rect value)
	{
		writer.method_1<Rect>(value);
	}

	// Token: 0x0600645F RID: 25695 RVA: 0x001BAC7F File Offset: 0x001B8E7F
	public static void WriteRectNullable(this EFTWriterClass writer, Rect? value)
	{
		writer.method_2<Rect>(value);
	}

	// Token: 0x06006460 RID: 25696 RVA: 0x001BAC88 File Offset: 0x001B8E88
	public static void WritePlane(this EFTWriterClass writer, Plane value)
	{
		writer.method_1<Plane>(value);
	}

	// Token: 0x06006461 RID: 25697 RVA: 0x001BAC91 File Offset: 0x001B8E91
	public static void WritePlaneNullable(this EFTWriterClass writer, Plane? value)
	{
		writer.method_2<Plane>(value);
	}

	// Token: 0x06006462 RID: 25698 RVA: 0x001BAC9A File Offset: 0x001B8E9A
	public static void WriteRay(this EFTWriterClass writer, Ray value)
	{
		writer.method_1<Ray>(value);
	}

	// Token: 0x06006463 RID: 25699 RVA: 0x001BACA3 File Offset: 0x001B8EA3
	public static void WriteRayNullable(this EFTWriterClass writer, Ray? value)
	{
		writer.method_2<Ray>(value);
	}

	// Token: 0x06006464 RID: 25700 RVA: 0x001BACAC File Offset: 0x001B8EAC
	public static void WriteMatrix4x4(this EFTWriterClass writer, Matrix4x4 value)
	{
		writer.method_1<Matrix4x4>(value);
	}

	// Token: 0x06006465 RID: 25701 RVA: 0x001BACB5 File Offset: 0x001B8EB5
	public static void WriteMatrix4x4Nullable(this EFTWriterClass writer, Matrix4x4? value)
	{
		writer.method_2<Matrix4x4>(value);
	}

	// Token: 0x06006466 RID: 25702 RVA: 0x001BACBE File Offset: 0x001B8EBE
	public static void WriteGuid(this EFTWriterClass writer, Guid value)
	{
		writer.method_0(writer.Position + 16);
		value.TryWriteBytes(new Span<byte>(writer.Byte_0, writer.Position, 16));
		writer.Position += 16;
	}

	// Token: 0x06006467 RID: 25703 RVA: 0x001BACF9 File Offset: 0x001B8EF9
	public static void WriteGuidNullable(this EFTWriterClass writer, Guid? value)
	{
		writer.WriteBool(value != null);
		if (value != null)
		{
			writer.WriteGuid(value.Value);
		}
	}

	// Token: 0x06006468 RID: 25704 RVA: 0x001BAD1E File Offset: 0x001B8F1E
	public static void WriteUri(this EFTWriterClass writer, Uri uri)
	{
		writer.WriteString((uri != null) ? uri.ToString() : null);
	}

	// Token: 0x0200275E RID: 10078
	[StructLayout(LayoutKind.Explicit)]
	public struct Struct251
	{
		// Token: 0x0400E47A RID: 58490
		[FieldOffset(0)]
		public double doubleValue;

		// Token: 0x0400E47B RID: 58491
		[FieldOffset(0)]
		public ulong longValue;
	}
}
