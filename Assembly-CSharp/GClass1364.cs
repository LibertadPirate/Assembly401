using System;
using BitPacking;
using UnityEngine;

// Token: 0x02000D0E RID: 3342
public class GClass1364 : IDataReader, ISerializer
{
	// Token: 0x06006798 RID: 26520 RVA: 0x001BD33B File Offset: 0x001BB53B
	public GClass1364(byte[] buffer)
	{
		this.Ginterface127_0 = new GClass1363(buffer);
	}

	// Token: 0x17000E96 RID: 3734
	// (get) Token: 0x06006799 RID: 26521 RVA: 0x001BD34F File Offset: 0x001BB54F
	public byte[] Buffer
	{
		get
		{
			return this.Ginterface127_0.Buffer;
		}
	}

	// Token: 0x17000E97 RID: 3735
	// (get) Token: 0x0600679A RID: 26522 RVA: 0x001BD35C File Offset: 0x001BB55C
	public int BitsRead
	{
		get
		{
			return this.Ginterface127_0.BitsRead;
		}
	}

	// Token: 0x17000E98 RID: 3736
	// (get) Token: 0x0600679B RID: 26523 RVA: 0x001BD369 File Offset: 0x001BB569
	public int BitsCount
	{
		get
		{
			return this.Ginterface127_0.BitsCount;
		}
	}

	// Token: 0x17000E99 RID: 3737
	// (get) Token: 0x0600679C RID: 26524 RVA: 0x001BD376 File Offset: 0x001BB576
	public int BitsRemain
	{
		get
		{
			return this.BitsCount - this.BitsRead;
		}
	}

	// Token: 0x17000E9A RID: 3738
	// (get) Token: 0x0600679D RID: 26525 RVA: 0x001BD385 File Offset: 0x001BB585
	public int BytesRead
	{
		get
		{
			return this.Ginterface127_0.BytesRead;
		}
	}

	// Token: 0x17000E9B RID: 3739
	// (get) Token: 0x0600679E RID: 26526 RVA: 0x001BD392 File Offset: 0x001BB592
	public bool IsOverflow
	{
		get
		{
			return this.Ginterface127_0.IsOverflow;
		}
	}

	// Token: 0x17000E9C RID: 3740
	// (get) Token: 0x0600679F RID: 26527 RVA: 0x001BD39F File Offset: 0x001BB59F
	public EBitStreamMode StreamMode
	{
		get
		{
			return EBitStreamMode.Reading;
		}
	}

	// Token: 0x060067A0 RID: 26528 RVA: 0x00427BC4 File Offset: 0x00425DC4
	public int ReadLimitedInt32(int min, int max)
	{
		int bits = GClass1365.BitRequired((long)min, (long)max);
		return (int)(this.Ginterface127_0.ReadBits(bits) + (uint)min);
	}

	// Token: 0x060067A1 RID: 26529 RVA: 0x00427BEC File Offset: 0x00425DEC
	public uint ReadUInt32UsingBitRange(int[] rangeBits)
	{
		int num = 0;
		int num2 = rangeBits.Length;
		for (int i = 0; i < num2 - 1; i++)
		{
			int max = num + ((1 << rangeBits[i]) - 1);
			if (this.ReadBool())
			{
				return (uint)this.ReadLimitedInt32(num, max);
			}
			num += 1 << rangeBits[i];
		}
		return (uint)this.ReadLimitedInt32(num, num + ((1 << rangeBits[num2 - 1]) - 1));
	}

	// Token: 0x060067A2 RID: 26530 RVA: 0x00427C4C File Offset: 0x00425E4C
	public float ReadLimitedFloat(float min, float max, float res)
	{
		float delta;
		int maxIntegerValue;
		int bits;
		GClass1365.CalculateDataForQuantizing(min, max, res, out delta, out maxIntegerValue, out bits);
		return GClass1365.DequantizeUIntToFloat(this.ReadBits(bits), min, maxIntegerValue, delta);
	}

	// Token: 0x060067A3 RID: 26531 RVA: 0x00427C78 File Offset: 0x00425E78
	public string ReadLimitedString(char min, char max, uint? maxSize = 1600)
	{
		if (this.ReadBool())
		{
			return null;
		}
		this.ReadAlign();
		int num = this.ReadInt32();
		if (maxSize != null)
		{
			long num2 = (long)num;
			uint? num3 = maxSize;
			long? num4 = (num3 != null) ? new long?((long)((ulong)num3.GetValueOrDefault())) : null;
			if (num2 > num4.GetValueOrDefault() & num4 != null)
			{
				throw GClass1369.InvalidMaxSize(num, maxSize.Value, this.Ginterface127_0);
			}
		}
		char[] array = new char[num];
		int bits = GClass1365.BitRequired((long)((ulong)min), (long)((ulong)max));
		for (int i = 0; i < num; i++)
		{
			uint num5 = this.Ginterface127_0.ReadBits(bits);
			array[i] = (char)(num5 + (uint)min);
		}
		return new string(array);
	}

	// Token: 0x060067A4 RID: 26532 RVA: 0x001BD3A2 File Offset: 0x001BB5A2
	public uint ReadBits(int bits)
	{
		return this.Ginterface127_0.ReadBits(bits);
	}

	// Token: 0x060067A5 RID: 26533 RVA: 0x001BD3B0 File Offset: 0x001BB5B0
	public void ReadBytes(byte[] destinationBytes, int destinationStartIndex, int length)
	{
		this.ReadAlign();
		this.Ginterface127_0.ReadBytes(destinationBytes, destinationStartIndex, length);
	}

	// Token: 0x060067A6 RID: 26534 RVA: 0x00427D34 File Offset: 0x00425F34
	public byte[] ReadBytesAlloc(uint? maxSize)
	{
		ushort num = this.ReadUInt16();
		if (maxSize != null)
		{
			uint num2 = (uint)num;
			uint? num3 = maxSize;
			if (num2 > num3.GetValueOrDefault() & num3 != null)
			{
				throw GClass1369.InvalidMaxSize((int)num, maxSize.Value, this.Ginterface127_0);
			}
		}
		byte[] array = new byte[(int)num];
		this.ReadBytes(array, 0, array.Length);
		return array;
	}

	// Token: 0x060067A7 RID: 26535 RVA: 0x001BD3C6 File Offset: 0x001BB5C6
	public char ReadChar()
	{
		return (char)this.Ginterface127_0.ReadBits(16);
	}

	// Token: 0x060067A8 RID: 26536 RVA: 0x001BD3D6 File Offset: 0x001BB5D6
	public byte ReadByte()
	{
		return (byte)this.Ginterface127_0.ReadBits(8);
	}

	// Token: 0x060067A9 RID: 26537 RVA: 0x001BD3E5 File Offset: 0x001BB5E5
	public short ReadInt16()
	{
		return (short)this.Ginterface127_0.ReadBits(16);
	}

	// Token: 0x060067AA RID: 26538 RVA: 0x001BD3F5 File Offset: 0x001BB5F5
	public ushort ReadUInt16()
	{
		return (ushort)this.Ginterface127_0.ReadBits(16);
	}

	// Token: 0x060067AB RID: 26539 RVA: 0x001BD405 File Offset: 0x001BB605
	public int ReadInt32()
	{
		return (int)this.Ginterface127_0.ReadBits(32);
	}

	// Token: 0x060067AC RID: 26540 RVA: 0x001BD414 File Offset: 0x001BB614
	public uint ReadUInt32()
	{
		return this.Ginterface127_0.ReadBits(32);
	}

	// Token: 0x060067AD RID: 26541 RVA: 0x00427D90 File Offset: 0x00425F90
	public long ReadInt64()
	{
		uint num = this.ReadUInt32();
		return (long)((ulong)this.ReadUInt32() << 32 | (ulong)num);
	}

	// Token: 0x060067AE RID: 26542 RVA: 0x00427DB4 File Offset: 0x00425FB4
	public ulong ReadUInt64()
	{
		uint num = this.ReadUInt32();
		return (ulong)this.ReadUInt32() << 32 | (ulong)num;
	}

	// Token: 0x060067AF RID: 26543 RVA: 0x00427DD8 File Offset: 0x00425FD8
	public float ReadFloat()
	{
		return new GStruct135
		{
			UInt = this.ReadUInt32()
		}.Float;
	}

	// Token: 0x060067B0 RID: 26544 RVA: 0x00427E00 File Offset: 0x00426000
	public double ReadDouble()
	{
		return new GStruct133
		{
			Ulong = this.ReadUInt64()
		}.Double;
	}

	// Token: 0x060067B1 RID: 26545 RVA: 0x00427E28 File Offset: 0x00426028
	public string ReadString(uint? maxSize)
	{
		if (this.ReadBool())
		{
			return null;
		}
		this.ReadAlign();
		int num = this.ReadInt32();
		if (num >= 0)
		{
			if (maxSize != null)
			{
				long num2 = (long)num;
				uint? num3 = maxSize;
				long? num4 = (num3 != null) ? new long?((long)((ulong)num3.GetValueOrDefault())) : null;
				if (num2 > num4.GetValueOrDefault() & num4 != null)
				{
					goto IL_9E;
				}
			}
			if (num > 1000000)
			{
				throw GClass1369.InvalidMaxSize(num, 1000000U, this.Ginterface127_0);
			}
			char[] array = new char[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = this.ReadChar();
			}
			return new string(array);
		}
		IL_9E:
		throw GClass1369.InvalidMaxSize(num, maxSize.GetValueOrDefault(), this.Ginterface127_0);
	}

	// Token: 0x060067B2 RID: 26546 RVA: 0x00427EF0 File Offset: 0x004260F0
	public Vector3 ReadVector3()
	{
		float x = this.ReadFloat();
		float y = this.ReadFloat();
		float z = this.ReadFloat();
		return new Vector3(x, y, z);
	}

	// Token: 0x060067B3 RID: 26547 RVA: 0x00427F18 File Offset: 0x00426118
	public Vector2 ReadVector2()
	{
		float x = this.ReadFloat();
		float y = this.ReadFloat();
		return new Vector2(x, y);
	}

	// Token: 0x060067B4 RID: 26548 RVA: 0x00427F38 File Offset: 0x00426138
	public Quaternion ReadQuaternion()
	{
		float x = this.ReadFloat();
		float y = this.ReadFloat();
		float z = this.ReadFloat();
		float w = this.ReadFloat();
		return new Quaternion(x, y, z, w);
	}

	// Token: 0x060067B5 RID: 26549 RVA: 0x001BD423 File Offset: 0x001BB623
	public bool ReadBool()
	{
		return this.ReadBits(1) > 0U;
	}

	// Token: 0x060067B6 RID: 26550 RVA: 0x00427F68 File Offset: 0x00426168
	public TEnum ReadEnum<[Attribute1] TEnum>() where TEnum : struct, ValueType, Enum, IConvertible
	{
		long min = GClass1365.GClass1366<TEnum>.Min;
		long max = GClass1365.GClass1366<TEnum>.Max;
		int bits = GClass1365.BitRequired(min, max);
		return GClass1365.GClass1366<TEnum>.ToEnum((long)this.Ginterface127_0.ReadBits(bits) + min);
	}

	// Token: 0x060067B7 RID: 26551 RVA: 0x00427FA0 File Offset: 0x004261A0
	public bool ReadCheck(uint magic, string message = null)
	{
		this.ReadAlign();
		uint num = this.ReadBits(32);
		return magic == num;
	}

	// Token: 0x060067B8 RID: 26552 RVA: 0x001BD42F File Offset: 0x001BB62F
	public void ReadAlign()
	{
		this.Ginterface127_0.ReadAlign();
	}

	// Token: 0x060067B9 RID: 26553 RVA: 0x001BD43C File Offset: 0x001BB63C
	public void Reset()
	{
		this.Ginterface127_0.Reset();
	}

	// Token: 0x060067BA RID: 26554 RVA: 0x001BD449 File Offset: 0x001BB649
	public void SerializeLimitedInt32(ref int value, int min, int max, BitPackingTag tag)
	{
		value = this.ReadLimitedInt32(min, max);
	}

	// Token: 0x060067BB RID: 26555 RVA: 0x001BD455 File Offset: 0x001BB655
	public void SerializeUInt32UsingBitRange(ref uint value, int[] rangeBits, BitPackingTag tag)
	{
		value = this.ReadUInt32UsingBitRange(rangeBits);
	}

	// Token: 0x060067BC RID: 26556 RVA: 0x001BD460 File Offset: 0x001BB660
	public void SerializeLimitedFloat(ref float value, float min, float max, float res, BitPackingTag tag)
	{
		value = this.ReadLimitedFloat(min, max, res);
	}

	// Token: 0x060067BD RID: 26557 RVA: 0x001BD46E File Offset: 0x001BB66E
	public void SerializeLimitedString(ref string value, char min, char max, BitPackingTag tag, uint? maxSize = 1600)
	{
		value = this.ReadLimitedString(min, max, maxSize);
	}

	// Token: 0x060067BE RID: 26558 RVA: 0x001BD47C File Offset: 0x001BB67C
	public void SerializeBits(ref uint value, int bits)
	{
		value = this.ReadBits(bits);
	}

	// Token: 0x060067BF RID: 26559 RVA: 0x001BD487 File Offset: 0x001BB687
	public void SerializeBytes(ref byte[] data, int startIndex, int length)
	{
		this.ReadBytes(data, startIndex, length);
	}

	// Token: 0x060067C0 RID: 26560 RVA: 0x001BD493 File Offset: 0x001BB693
	public void SerializeBytesAndSize(ref byte[] data, uint? maxSize)
	{
		data = this.ReadBytesAlloc(maxSize);
	}

	// Token: 0x060067C1 RID: 26561 RVA: 0x001BD49E File Offset: 0x001BB69E
	public void Serialize(ref char value)
	{
		value = this.ReadChar();
	}

	// Token: 0x060067C2 RID: 26562 RVA: 0x001BD4A8 File Offset: 0x001BB6A8
	public void Serialize(ref byte value)
	{
		value = this.ReadByte();
	}

	// Token: 0x060067C3 RID: 26563 RVA: 0x001BD4B2 File Offset: 0x001BB6B2
	public void Serialize(ref short value)
	{
		value = this.ReadInt16();
	}

	// Token: 0x060067C4 RID: 26564 RVA: 0x001BD4BC File Offset: 0x001BB6BC
	public void Serialize(ref ushort value)
	{
		value = this.ReadUInt16();
	}

	// Token: 0x060067C5 RID: 26565 RVA: 0x001BD4C6 File Offset: 0x001BB6C6
	public void Serialize(ref int value)
	{
		value = this.ReadInt32();
	}

	// Token: 0x060067C6 RID: 26566 RVA: 0x001BD4D0 File Offset: 0x001BB6D0
	public void Serialize(ref uint value)
	{
		value = this.ReadUInt32();
	}

	// Token: 0x060067C7 RID: 26567 RVA: 0x001BD4DA File Offset: 0x001BB6DA
	public void Serialize(ref long value)
	{
		value = this.ReadInt64();
	}

	// Token: 0x060067C8 RID: 26568 RVA: 0x001BD4E4 File Offset: 0x001BB6E4
	public void Serialize(ref ulong value)
	{
		value = this.ReadUInt64();
	}

	// Token: 0x060067C9 RID: 26569 RVA: 0x001BD4EE File Offset: 0x001BB6EE
	public void Serialize(ref float value)
	{
		value = this.ReadFloat();
	}

	// Token: 0x060067CA RID: 26570 RVA: 0x001BD4F8 File Offset: 0x001BB6F8
	public void Serialize(ref double value)
	{
		value = this.ReadDouble();
	}

	// Token: 0x060067CB RID: 26571 RVA: 0x001BD502 File Offset: 0x001BB702
	public void Serialize(ref string value, uint? maxSize)
	{
		value = this.ReadString(maxSize);
	}

	// Token: 0x060067CC RID: 26572 RVA: 0x001BD50D File Offset: 0x001BB70D
	public void Serialize(ref Vector3 value)
	{
		value = this.ReadVector3();
	}

	// Token: 0x060067CD RID: 26573 RVA: 0x001BD51B File Offset: 0x001BB71B
	public void Serialize(ref Vector2 value)
	{
		value = this.ReadVector2();
	}

	// Token: 0x060067CE RID: 26574 RVA: 0x001BD529 File Offset: 0x001BB729
	public void Serialize(ref Quaternion value)
	{
		value = this.ReadQuaternion();
	}

	// Token: 0x060067CF RID: 26575 RVA: 0x001BD537 File Offset: 0x001BB737
	public void Serialize(ref bool value)
	{
		value = this.ReadBool();
	}

	// Token: 0x060067D0 RID: 26576 RVA: 0x001BD541 File Offset: 0x001BB741
	public void Serialize<[Attribute1] TEnum>(ref TEnum value) where TEnum : struct, ValueType, Enum, IConvertible
	{
		value = this.ReadEnum<TEnum>();
	}

	// Token: 0x060067D1 RID: 26577 RVA: 0x001BD54F File Offset: 0x001BB74F
	public bool SerializeCheck(uint checkNumber, string message = null)
	{
		return this.ReadCheck(checkNumber, message);
	}

	// Token: 0x060067D2 RID: 26578 RVA: 0x001BD559 File Offset: 0x001BB759
	public void SerializeAlign()
	{
		this.ReadAlign();
	}

	// Token: 0x04005B85 RID: 23429
	[NonSerialized]
	public GInterface127 Ginterface127_0;
}
