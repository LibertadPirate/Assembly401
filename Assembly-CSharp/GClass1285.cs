using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000C9B RID: 3227
public abstract class GClass1285
{
	// Token: 0x060063DC RID: 25564 RVA: 0x001BA7B7 File Offset: 0x001B89B7
	public static byte ReadByte(this EFTReaderClass reader)
	{
		return reader.method_0<byte>();
	}

	// Token: 0x060063DD RID: 25565 RVA: 0x001BA7BF File Offset: 0x001B89BF
	public static byte? ReadByteNullable(this EFTReaderClass reader)
	{
		return reader.method_1<byte>();
	}

	// Token: 0x060063DE RID: 25566 RVA: 0x001BA7C7 File Offset: 0x001B89C7
	public static sbyte ReadSByte(this EFTReaderClass reader)
	{
		return reader.method_0<sbyte>();
	}

	// Token: 0x060063DF RID: 25567 RVA: 0x001BA7CF File Offset: 0x001B89CF
	public static sbyte? ReadSByteNullable(this EFTReaderClass reader)
	{
		return reader.method_1<sbyte>();
	}

	// Token: 0x060063E0 RID: 25568 RVA: 0x001BA7D7 File Offset: 0x001B89D7
	public static char ReadChar(this EFTReaderClass reader)
	{
		return (char)reader.method_0<ushort>();
	}

	// Token: 0x060063E1 RID: 25569 RVA: 0x0041EA54 File Offset: 0x0041CC54
	public static char? ReadCharNullable(this EFTReaderClass reader)
	{
		ushort? num = reader.method_1<ushort>();
		if (num == null)
		{
			return null;
		}
		return new char?((char)num.GetValueOrDefault());
	}

	// Token: 0x060063E2 RID: 25570 RVA: 0x001BA7DF File Offset: 0x001B89DF
	public static bool ReadBool(this EFTReaderClass reader)
	{
		return reader.method_0<byte>() > 0;
	}

	// Token: 0x060063E3 RID: 25571 RVA: 0x0041EA88 File Offset: 0x0041CC88
	public static bool? ReadBoolNullable(this EFTReaderClass reader)
	{
		byte? b = reader.method_1<byte>();
		if (b == null)
		{
			return null;
		}
		return new bool?(b.Value > 0);
	}

	// Token: 0x060063E4 RID: 25572 RVA: 0x001BA7EA File Offset: 0x001B89EA
	public static short ReadShort(this EFTReaderClass reader)
	{
		return (short)reader.ReadUShort();
	}

	// Token: 0x060063E5 RID: 25573 RVA: 0x001BA7F3 File Offset: 0x001B89F3
	public static short? ReadShortNullable(this EFTReaderClass reader)
	{
		return reader.method_1<short>();
	}

	// Token: 0x060063E6 RID: 25574 RVA: 0x001BA7FB File Offset: 0x001B89FB
	public static ushort ReadUShort(this EFTReaderClass reader)
	{
		return reader.method_0<ushort>();
	}

	// Token: 0x060063E7 RID: 25575 RVA: 0x001BA803 File Offset: 0x001B8A03
	public static ushort? ReadUShortNullable(this EFTReaderClass reader)
	{
		return reader.method_1<ushort>();
	}

	// Token: 0x060063E8 RID: 25576 RVA: 0x001BA80B File Offset: 0x001B8A0B
	public static int ReadInt(this EFTReaderClass reader)
	{
		return reader.method_0<int>();
	}

	// Token: 0x060063E9 RID: 25577 RVA: 0x001BA813 File Offset: 0x001B8A13
	public static int? ReadIntNullable(this EFTReaderClass reader)
	{
		return reader.method_1<int>();
	}

	// Token: 0x060063EA RID: 25578 RVA: 0x001BA81B File Offset: 0x001B8A1B
	public static uint ReadUInt(this EFTReaderClass reader)
	{
		return reader.method_0<uint>();
	}

	// Token: 0x060063EB RID: 25579 RVA: 0x001BA823 File Offset: 0x001B8A23
	public static uint? ReadUIntNullable(this EFTReaderClass reader)
	{
		return reader.method_1<uint>();
	}

	// Token: 0x060063EC RID: 25580 RVA: 0x001BA82B File Offset: 0x001B8A2B
	public static long ReadLong(this EFTReaderClass reader)
	{
		return reader.method_0<long>();
	}

	// Token: 0x060063ED RID: 25581 RVA: 0x001BA833 File Offset: 0x001B8A33
	public static long? ReadLongNullable(this EFTReaderClass reader)
	{
		return reader.method_1<long>();
	}

	// Token: 0x060063EE RID: 25582 RVA: 0x001BA83B File Offset: 0x001B8A3B
	public static ulong ReadULong(this EFTReaderClass reader)
	{
		return reader.method_0<ulong>();
	}

	// Token: 0x060063EF RID: 25583 RVA: 0x001BA843 File Offset: 0x001B8A43
	public static ulong? ReadULongNullable(this EFTReaderClass reader)
	{
		return reader.method_1<ulong>();
	}

	// Token: 0x060063F0 RID: 25584 RVA: 0x001BA84B File Offset: 0x001B8A4B
	public static float ReadFloat(this EFTReaderClass reader)
	{
		return reader.method_0<float>();
	}

	// Token: 0x060063F1 RID: 25585 RVA: 0x001BA853 File Offset: 0x001B8A53
	public static float? ReadFloatNullable(this EFTReaderClass reader)
	{
		return reader.method_1<float>();
	}

	// Token: 0x060063F2 RID: 25586 RVA: 0x001BA85B File Offset: 0x001B8A5B
	public static double ReadDouble(this EFTReaderClass reader)
	{
		return reader.method_0<double>();
	}

	// Token: 0x060063F3 RID: 25587 RVA: 0x001BA863 File Offset: 0x001B8A63
	public static double? ReadDoubleNullable(this EFTReaderClass reader)
	{
		return reader.method_1<double>();
	}

	// Token: 0x060063F4 RID: 25588 RVA: 0x001BA86B File Offset: 0x001B8A6B
	public static decimal ReadDecimal(this EFTReaderClass reader)
	{
		return reader.method_0<decimal>();
	}

	// Token: 0x060063F5 RID: 25589 RVA: 0x001BA873 File Offset: 0x001B8A73
	public static decimal? ReadDecimalNullable(this EFTReaderClass reader)
	{
		return reader.method_1<decimal>();
	}

	// Token: 0x060063F6 RID: 25590 RVA: 0x001BA87B File Offset: 0x001B8A7B
	public static TimeSpan ReadTimeSpan(this EFTReaderClass reader)
	{
		return new TimeSpan(reader.ReadLong());
	}

	// Token: 0x060063F7 RID: 25591 RVA: 0x0041EAC0 File Offset: 0x0041CCC0
	public static string ReadString(this EFTReaderClass reader)
	{
		ushort num = reader.ReadUShort();
		if (num == 0)
		{
			return null;
		}
		int num2 = (int)(num - 1);
		if (num2 >= 32768)
		{
			throw new EndOfStreamException(string.Format("ReadString too long: {0}. Limit is: {1}", num2, 32768));
		}
		ArraySegment<byte> arraySegment = reader.ReadBytesSegment(num2);
		return reader.Utf8Encoding_0.GetString(arraySegment.Array, arraySegment.Offset, arraySegment.Count);
	}

	// Token: 0x060063F8 RID: 25592 RVA: 0x0041EB30 File Offset: 0x0041CD30
	public static byte[] ReadBytesAndSize(this EFTReaderClass reader)
	{
		uint num = reader.ReadUInt();
		if (num != 0U)
		{
			return reader.ReadBytes(checked((int)(num - 1U)));
		}
		return null;
	}

	// Token: 0x060063F9 RID: 25593 RVA: 0x0041EB54 File Offset: 0x0041CD54
	public static byte[] ReadBytes(this EFTReaderClass reader, int count)
	{
		byte[] array = new byte[count];
		reader.ReadBytes(array, count);
		return array;
	}

	// Token: 0x060063FA RID: 25594 RVA: 0x0041EB74 File Offset: 0x0041CD74
	public static ArraySegment<byte> ReadBytesAndSizeSegment(this EFTReaderClass reader)
	{
		uint num = reader.ReadUInt();
		if (num != 0U)
		{
			return reader.ReadBytesSegment(checked((int)(num - 1U)));
		}
		return default(ArraySegment<byte>);
	}

	// Token: 0x060063FB RID: 25595 RVA: 0x001BA888 File Offset: 0x001B8A88
	public static Vector2 ReadVector2(this EFTReaderClass reader)
	{
		return reader.method_0<Vector2>();
	}

	// Token: 0x060063FC RID: 25596 RVA: 0x001BA890 File Offset: 0x001B8A90
	public static Vector2? ReadVector2Nullable(this EFTReaderClass reader)
	{
		return reader.method_1<Vector2>();
	}

	// Token: 0x060063FD RID: 25597 RVA: 0x001BA898 File Offset: 0x001B8A98
	public static Vector3 ReadVector3(this EFTReaderClass reader)
	{
		return reader.method_0<Vector3>();
	}

	// Token: 0x060063FE RID: 25598 RVA: 0x001BA8A0 File Offset: 0x001B8AA0
	public static Vector3? ReadVector3Nullable(this EFTReaderClass reader)
	{
		return reader.method_1<Vector3>();
	}

	// Token: 0x060063FF RID: 25599 RVA: 0x001BA8A8 File Offset: 0x001B8AA8
	public static Vector4 ReadVector4(this EFTReaderClass reader)
	{
		return reader.method_0<Vector4>();
	}

	// Token: 0x06006400 RID: 25600 RVA: 0x001BA8B0 File Offset: 0x001B8AB0
	public static Vector4? ReadVector4Nullable(this EFTReaderClass reader)
	{
		return reader.method_1<Vector4>();
	}

	// Token: 0x06006401 RID: 25601 RVA: 0x001BA8B8 File Offset: 0x001B8AB8
	public static Vector2Int ReadVector2Int(this EFTReaderClass reader)
	{
		return reader.method_0<Vector2Int>();
	}

	// Token: 0x06006402 RID: 25602 RVA: 0x001BA8C0 File Offset: 0x001B8AC0
	public static Vector2Int? ReadVector2IntNullable(this EFTReaderClass reader)
	{
		return reader.method_1<Vector2Int>();
	}

	// Token: 0x06006403 RID: 25603 RVA: 0x001BA8C8 File Offset: 0x001B8AC8
	public static Vector3Int ReadVector3Int(this EFTReaderClass reader)
	{
		return reader.method_0<Vector3Int>();
	}

	// Token: 0x06006404 RID: 25604 RVA: 0x001BA8D0 File Offset: 0x001B8AD0
	public static Vector3Int? ReadVector3IntNullable(this EFTReaderClass reader)
	{
		return reader.method_1<Vector3Int>();
	}

	// Token: 0x06006405 RID: 25605 RVA: 0x001BA8D8 File Offset: 0x001B8AD8
	public static Color ReadColor(this EFTReaderClass reader)
	{
		return reader.method_0<Color>();
	}

	// Token: 0x06006406 RID: 25606 RVA: 0x001BA8E0 File Offset: 0x001B8AE0
	public static Color? ReadColorNullable(this EFTReaderClass reader)
	{
		return reader.method_1<Color>();
	}

	// Token: 0x06006407 RID: 25607 RVA: 0x001BA8E8 File Offset: 0x001B8AE8
	public static Color32 ReadColor32(this EFTReaderClass reader)
	{
		return reader.method_0<Color32>();
	}

	// Token: 0x06006408 RID: 25608 RVA: 0x001BA8F0 File Offset: 0x001B8AF0
	public static Color32? ReadColor32Nullable(this EFTReaderClass reader)
	{
		return reader.method_1<Color32>();
	}

	// Token: 0x06006409 RID: 25609 RVA: 0x001BA8F8 File Offset: 0x001B8AF8
	public static Quaternion ReadQuaternion(this EFTReaderClass reader)
	{
		return reader.method_0<Quaternion>();
	}

	// Token: 0x0600640A RID: 25610 RVA: 0x001BA900 File Offset: 0x001B8B00
	public static Quaternion? ReadQuaternionNullable(this EFTReaderClass reader)
	{
		return reader.method_1<Quaternion>();
	}

	// Token: 0x0600640B RID: 25611 RVA: 0x001BA908 File Offset: 0x001B8B08
	public static Rect ReadRect(this EFTReaderClass reader)
	{
		return reader.method_0<Rect>();
	}

	// Token: 0x0600640C RID: 25612 RVA: 0x001BA910 File Offset: 0x001B8B10
	public static Rect? ReadRectNullable(this EFTReaderClass reader)
	{
		return reader.method_1<Rect>();
	}

	// Token: 0x0600640D RID: 25613 RVA: 0x001BA918 File Offset: 0x001B8B18
	public static Plane ReadPlane(this EFTReaderClass reader)
	{
		return reader.method_0<Plane>();
	}

	// Token: 0x0600640E RID: 25614 RVA: 0x001BA920 File Offset: 0x001B8B20
	public static Plane? ReadPlaneNullable(this EFTReaderClass reader)
	{
		return reader.method_1<Plane>();
	}

	// Token: 0x0600640F RID: 25615 RVA: 0x001BA928 File Offset: 0x001B8B28
	public static Ray ReadRay(this EFTReaderClass reader)
	{
		return reader.method_0<Ray>();
	}

	// Token: 0x06006410 RID: 25616 RVA: 0x001BA930 File Offset: 0x001B8B30
	public static Ray? ReadRayNullable(this EFTReaderClass reader)
	{
		return reader.method_1<Ray>();
	}

	// Token: 0x06006411 RID: 25617 RVA: 0x001BA938 File Offset: 0x001B8B38
	public static Matrix4x4 ReadMatrix4x4(this EFTReaderClass reader)
	{
		return reader.method_0<Matrix4x4>();
	}

	// Token: 0x06006412 RID: 25618 RVA: 0x001BA940 File Offset: 0x001B8B40
	public static Matrix4x4? ReadMatrix4x4Nullable(this EFTReaderClass reader)
	{
		return reader.method_1<Matrix4x4>();
	}

	// Token: 0x06006413 RID: 25619 RVA: 0x0041EBA0 File Offset: 0x0041CDA0
	public static Guid ReadGuid(this EFTReaderClass reader)
	{
		if (reader.Remaining < 16)
		{
			throw new EndOfStreamException(string.Format("ReadGuid out of range: {0}", reader));
		}
		ReadOnlySpan<byte> b = new ReadOnlySpan<byte>(reader.ArraySegment_0.Array, reader.ArraySegment_0.Offset + reader.Position, 16);
		reader.Position += 16;
		return new Guid(b);
	}

	// Token: 0x06006414 RID: 25620 RVA: 0x0041EC00 File Offset: 0x0041CE00
	public static Guid? ReadGuidNullable(this EFTReaderClass reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new Guid?(reader.ReadGuid());
	}

	// Token: 0x06006415 RID: 25621 RVA: 0x0041EC2C File Offset: 0x0041CE2C
	public static List<T> ReadList<T>(this EFTReaderClass reader)
	{
		int num = reader.ReadInt();
		if (num < 0)
		{
			return null;
		}
		List<T> list = new List<T>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(reader.Read<T>());
		}
		return list;
	}

	// Token: 0x06006416 RID: 25622 RVA: 0x0041EC68 File Offset: 0x0041CE68
	public static T[] ReadArray<T>(this EFTReaderClass reader)
	{
		int num = reader.ReadInt();
		if (num < 0)
		{
			return null;
		}
		if (num > reader.Remaining)
		{
			throw new EndOfStreamException(string.Format("Received array that is too large: {0}", num));
		}
		T[] array = new T[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = reader.Read<T>();
		}
		return array;
	}

	// Token: 0x06006417 RID: 25623 RVA: 0x0041ECC4 File Offset: 0x0041CEC4
	public static Uri ReadUri(this EFTReaderClass reader)
	{
		string text = reader.ReadString();
		if (!string.IsNullOrWhiteSpace(text))
		{
			return new Uri(text);
		}
		return null;
	}

	// Token: 0x06006418 RID: 25624 RVA: 0x0041ECE8 File Offset: 0x0041CEE8
	public static Texture2D ReadTexture2D(this EFTReaderClass reader)
	{
		short num = reader.ReadShort();
		if (num == -1)
		{
			return null;
		}
		short height = reader.ReadShort();
		Texture2D texture2D = new Texture2D((int)num, (int)height);
		Color32[] pixels = reader.ReadArray<Color32>();
		texture2D.SetPixels32(pixels);
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x06006419 RID: 25625 RVA: 0x0041ED24 File Offset: 0x0041CF24
	public static Sprite ReadSprite(this EFTReaderClass reader)
	{
		Texture2D texture2D = reader.ReadTexture2D();
		if (texture2D == null)
		{
			return null;
		}
		return Sprite.Create(texture2D, reader.ReadRect(), reader.ReadVector2());
	}
}
