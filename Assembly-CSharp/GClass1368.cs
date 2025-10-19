using System;
using BitPacking;
using UnityEngine;

// Token: 0x02000D11 RID: 3345
public class GClass1368 : GInterface131, ISerializer
{
	// Token: 0x060067E7 RID: 26599 RVA: 0x001BD63F File Offset: 0x001BB83F
	public GClass1368(byte[] buffer)
	{
		this.IMeasureStatistics = new GClass1367(buffer);
	}

	// Token: 0x17000EA3 RID: 3747
	// (get) Token: 0x060067E8 RID: 26600 RVA: 0x001BD653 File Offset: 0x001BB853
	public bool IsOverflow
	{
		get
		{
			return this.IMeasureStatistics.IsOverflow;
		}
	}

	// Token: 0x17000EA4 RID: 3748
	// (get) Token: 0x060067E9 RID: 26601 RVA: 0x001BD660 File Offset: 0x001BB860
	public int BitsWritten
	{
		get
		{
			return this.IMeasureStatistics.BitsWritten;
		}
	}

	// Token: 0x17000EA5 RID: 3749
	// (get) Token: 0x060067EA RID: 26602 RVA: 0x001BD66D File Offset: 0x001BB86D
	public int BitsCount
	{
		get
		{
			return this.IMeasureStatistics.BitsCount;
		}
	}

	// Token: 0x17000EA6 RID: 3750
	// (get) Token: 0x060067EB RID: 26603 RVA: 0x001BD67A File Offset: 0x001BB87A
	public int BitsRemain
	{
		get
		{
			return this.BitsCount - this.BitsWritten;
		}
	}

	// Token: 0x17000EA7 RID: 3751
	// (get) Token: 0x060067EC RID: 26604 RVA: 0x001BD689 File Offset: 0x001BB889
	public int BytesWritten
	{
		get
		{
			return this.IMeasureStatistics.BytesWritten;
		}
	}

	// Token: 0x17000EA8 RID: 3752
	// (get) Token: 0x060067ED RID: 26605 RVA: 0x001BD696 File Offset: 0x001BB896
	public byte[] Buffer
	{
		get
		{
			return this.IMeasureStatistics.Buffer;
		}
	}

	// Token: 0x17000EA9 RID: 3753
	// (get) Token: 0x060067EE RID: 26606 RVA: 0x001BD6A3 File Offset: 0x001BB8A3
	public EBitStreamMode StreamMode
	{
		get
		{
			return EBitStreamMode.Writing;
		}
	}

	// Token: 0x060067EF RID: 26607 RVA: 0x004282E0 File Offset: 0x004264E0
	public void WriteLimitedInt32(int value, int min, int max, BitPackingTag tag)
	{
		if (min >= max || value < min || value > max)
		{
			Debug.LogErrorFormat("BitWriterStream::WriteLimitedInt32 Data Loss Error. Min {0}, Max {1}, Value {2} tag:{3}", new object[]
			{
				min,
				max,
				value,
				tag
			});
		}
		int bits = GClass1365.BitRequired((long)min, (long)max);
		uint value2 = (uint)(value - min);
		this.IMeasureStatistics.WriteBits(value2, bits);
	}

	// Token: 0x060067F0 RID: 26608 RVA: 0x0042834C File Offset: 0x0042654C
	public void WriteUInt32UsingBitRange(uint value, int[] rangeBits, BitPackingTag tag)
	{
		int num = 0;
		int num2 = rangeBits.Length;
		for (int i = 0; i < num2 - 1; i++)
		{
			int num3 = num + ((1 << rangeBits[i]) - 1);
			bool flag = (ulong)value <= (ulong)((long)num3);
			this.Write(flag);
			if (flag)
			{
				this.WriteLimitedInt32((int)value, num, num3, tag);
				return;
			}
			num += 1 << rangeBits[i];
		}
		this.WriteLimitedInt32((int)value, num, num + ((1 << rangeBits[num2 - 1]) - 1), tag);
	}

	// Token: 0x060067F1 RID: 26609 RVA: 0x004283C0 File Offset: 0x004265C0
	public void WriteLimitedFloat(float value, float min, float max, float res, BitPackingTag tag)
	{
		if (min >= max || value < min || value > max)
		{
			Debug.LogErrorFormat("BitWriterStream::WriteLimitedFloat Data Loss Error. Min {0}, Max {1}, Value {2}, tag:{3} ", new object[]
			{
				min,
				max,
				value,
				tag
			});
		}
		float delta;
		int maxIntegerValue;
		int bits;
		GClass1365.CalculateDataForQuantizing(min, max, res, out delta, out maxIntegerValue, out bits);
		uint value2 = GClass1365.QuantizeFloatValue(value, min, delta, maxIntegerValue);
		this.WriteBits(value2, bits);
	}

	// Token: 0x060067F2 RID: 26610 RVA: 0x00428430 File Offset: 0x00426630
	public void WriteLimitedString(string value, char min, char max, BitPackingTag tag, uint? maxSize)
	{
		if (value != null && maxSize != null && (long)value.Length > (long)((ulong)maxSize.Value))
		{
			throw GClass1369.InvalidMaxSize(value.Length, maxSize.Value);
		}
		if (min > max)
		{
			Debug.LogError("BitWriterStream::WriteLimitedString min > max");
		}
		bool flag = value == null;
		this.Write(flag);
		if (!flag)
		{
			this.WriteAlign();
			int length = value.Length;
			this.Write(length);
			int bits = GClass1365.BitRequired((long)((ulong)min), (long)((ulong)max));
			for (int i = 0; i < length; i++)
			{
				char c = value[i];
				if (c < min | c > max)
				{
					Debug.LogErrorFormat("BitWriterStream::WriteLimitedString Data Loss Error. Min {0}, Max {1}, Value '{2}', tag {3}", new object[]
					{
						min,
						max,
						value,
						tag
					});
				}
				uint value2 = (uint)(c - min);
				this.IMeasureStatistics.WriteBits(value2, bits);
			}
		}
	}

	// Token: 0x060067F3 RID: 26611 RVA: 0x001BD6A6 File Offset: 0x001BB8A6
	public void WriteBits(uint value, int bits)
	{
		this.IMeasureStatistics.WriteBits(value, bits);
	}

	// Token: 0x060067F4 RID: 26612 RVA: 0x001BD6B5 File Offset: 0x001BB8B5
	public void WriteBytes(byte[] data, int startIndex, int length)
	{
		this.WriteAlign();
		this.IMeasureStatistics.WriteBytes(data, startIndex, length);
	}

	// Token: 0x060067F5 RID: 26613 RVA: 0x001BD6CB File Offset: 0x001BB8CB
	public void WriteBytesAndSize(byte[] data)
	{
		this.Write((ushort)data.Length);
		this.WriteBytes(data, 0, data.Length);
	}

	// Token: 0x060067F6 RID: 26614 RVA: 0x001BD6E2 File Offset: 0x001BB8E2
	public void Write(char value)
	{
		this.WriteBits((uint)value, 16);
	}

	// Token: 0x060067F7 RID: 26615 RVA: 0x001BD6ED File Offset: 0x001BB8ED
	public void Write(byte value)
	{
		this.WriteBits((uint)value, 8);
	}

	// Token: 0x060067F8 RID: 26616 RVA: 0x001BD6F7 File Offset: 0x001BB8F7
	public void Write(short value)
	{
		this.WriteBits((uint)value, 16);
	}

	// Token: 0x060067F9 RID: 26617 RVA: 0x001BD702 File Offset: 0x001BB902
	public void Write(ushort value)
	{
		this.WriteBits((uint)value, 16);
	}

	// Token: 0x060067FA RID: 26618 RVA: 0x001BD70D File Offset: 0x001BB90D
	public void Write(int value)
	{
		this.WriteBits((uint)value, 32);
	}

	// Token: 0x060067FB RID: 26619 RVA: 0x001BD718 File Offset: 0x001BB918
	public void Write(uint value)
	{
		this.WriteBits(value, 32);
	}

	// Token: 0x060067FC RID: 26620 RVA: 0x00428514 File Offset: 0x00426714
	public void Write(long value)
	{
		uint value2 = (uint)(value & 4294967295L);
		uint value3 = (uint)((ulong)value >> 32);
		this.Write(value2);
		this.Write(value3);
	}

	// Token: 0x060067FD RID: 26621 RVA: 0x00428544 File Offset: 0x00426744
	public void Write(ulong value)
	{
		uint value2 = (uint)(value & 4294967295UL);
		uint value3 = (uint)(value >> 32);
		this.Write(value2);
		this.Write(value3);
	}

	// Token: 0x060067FE RID: 26622 RVA: 0x00428574 File Offset: 0x00426774
	public void Write(float value)
	{
		GStruct135 gstruct = new GStruct135
		{
			Float = value
		};
		this.Write(gstruct.UInt);
	}

	// Token: 0x060067FF RID: 26623 RVA: 0x004285A0 File Offset: 0x004267A0
	public void Write(double value)
	{
		GStruct133 gstruct = new GStruct133
		{
			Double = value
		};
		this.Write(gstruct.Ulong);
	}

	// Token: 0x06006800 RID: 26624 RVA: 0x004285CC File Offset: 0x004267CC
	public void Write(string value)
	{
		bool flag = value == null;
		this.Write(flag);
		if (!flag)
		{
			this.WriteAlign();
			int length = value.Length;
			this.Write(length);
			for (int i = 0; i < length; i++)
			{
				char value2 = value[i];
				this.Write(value2);
			}
		}
	}

	// Token: 0x06006801 RID: 26625 RVA: 0x001BD723 File Offset: 0x001BB923
	public void Write(Vector3 value)
	{
		this.Write(value.x);
		this.Write(value.y);
		this.Write(value.z);
	}

	// Token: 0x06006802 RID: 26626 RVA: 0x001BD749 File Offset: 0x001BB949
	public void Write(Vector2 value)
	{
		this.Write(value.x);
		this.Write(value.y);
	}

	// Token: 0x06006803 RID: 26627 RVA: 0x001BD763 File Offset: 0x001BB963
	public void Write(Quaternion value)
	{
		this.Write(value.x);
		this.Write(value.y);
		this.Write(value.z);
		this.Write(value.w);
	}

	// Token: 0x06006804 RID: 26628 RVA: 0x001BD795 File Offset: 0x001BB995
	public void Write(bool value)
	{
		this.WriteBits(value ? 1U : 0U, 1);
	}

	// Token: 0x06006805 RID: 26629 RVA: 0x00428618 File Offset: 0x00426818
	public void Write(GInterface131 value)
	{
		int num = value.BitsWritten / 8;
		int num2 = value.BitsWritten % 8;
		for (int i = 0; i < num; i++)
		{
			this.WriteBits((uint)value.Buffer[4 * (i / 4) + (4 - i % 4 - 1)], 8);
		}
		if (num2 > 0)
		{
			this.WriteBits((uint)value.Buffer[4 * (num / 4) + (4 - num % 4 - 1)], num2);
		}
	}

	// Token: 0x06006806 RID: 26630 RVA: 0x001BD7A5 File Offset: 0x001BB9A5
	public void WriteCheck(uint checkNumber)
	{
		this.WriteAlign();
		this.WriteBits(checkNumber, 32);
	}

	// Token: 0x06006807 RID: 26631 RVA: 0x001BD7B6 File Offset: 0x001BB9B6
	public void WriteAlign()
	{
		this.IMeasureStatistics.WriteByteAlign();
	}

	// Token: 0x06006808 RID: 26632 RVA: 0x00428680 File Offset: 0x00426880
	public void Write<[Attribute1] TEnum>(TEnum value) where TEnum : struct, ValueType, Enum, IConvertible
	{
		long min = GClass1365.GClass1366<TEnum>.Min;
		long max = GClass1365.GClass1366<TEnum>.Max;
		long num = GClass1365.GClass1366<TEnum>.ToInt(value);
		int bits = GClass1365.BitRequired(min, max);
		uint value2 = (uint)(num - min);
		this.IMeasureStatistics.WriteBits(value2, bits);
	}

	// Token: 0x06006809 RID: 26633 RVA: 0x001BD7C3 File Offset: 0x001BB9C3
	public void Flush()
	{
		this.IMeasureStatistics.FlushBits();
	}

	// Token: 0x0600680A RID: 26634 RVA: 0x001BD7D0 File Offset: 0x001BB9D0
	public void Reset()
	{
		this.IMeasureStatistics.Reset();
	}

	// Token: 0x0600680B RID: 26635 RVA: 0x001BD7DD File Offset: 0x001BB9DD
	public void SerializeLimitedInt32(ref int value, int min, int max, BitPackingTag tag)
	{
		this.WriteLimitedInt32(value, min, max, tag);
	}

	// Token: 0x0600680C RID: 26636 RVA: 0x001BD7EB File Offset: 0x001BB9EB
	public void SerializeUInt32UsingBitRange(ref uint value, int[] rangeBits, BitPackingTag tag)
	{
		this.WriteUInt32UsingBitRange(value, rangeBits, tag);
	}

	// Token: 0x0600680D RID: 26637 RVA: 0x001BD7F7 File Offset: 0x001BB9F7
	public void SerializeLimitedFloat(ref float value, float min, float max, float res, BitPackingTag tag)
	{
		this.WriteLimitedFloat(value, min, max, res, tag);
	}

	// Token: 0x0600680E RID: 26638 RVA: 0x001BD807 File Offset: 0x001BBA07
	public void SerializeLimitedString(ref string value, char min, char max, BitPackingTag tag, uint? maxSize = 1600)
	{
		this.WriteLimitedString(value, min, max, tag, maxSize);
	}

	// Token: 0x0600680F RID: 26639 RVA: 0x001BD817 File Offset: 0x001BBA17
	public void SerializeBits(ref uint value, int bits)
	{
		this.WriteBits(value, bits);
	}

	// Token: 0x06006810 RID: 26640 RVA: 0x001BD822 File Offset: 0x001BBA22
	public void SerializeBytes(ref byte[] data, int startIndex, int length)
	{
		this.WriteBytes(data, startIndex, length);
	}

	// Token: 0x06006811 RID: 26641 RVA: 0x001BD82E File Offset: 0x001BBA2E
	public void SerializeBytesAndSize(ref byte[] data, uint? maxSize)
	{
		if (data != null && maxSize != null && (long)data.Length > (long)((ulong)maxSize.Value))
		{
			throw GClass1369.InvalidMaxSize(data.Length, maxSize.Value);
		}
		this.WriteBytesAndSize(data);
	}

	// Token: 0x06006812 RID: 26642 RVA: 0x001BD865 File Offset: 0x001BBA65
	public void Serialize(ref char value)
	{
		this.Write(value);
	}

	// Token: 0x06006813 RID: 26643 RVA: 0x001BD86F File Offset: 0x001BBA6F
	public void Serialize(ref byte value)
	{
		this.Write(value);
	}

	// Token: 0x06006814 RID: 26644 RVA: 0x001BD879 File Offset: 0x001BBA79
	public void Serialize(ref short value)
	{
		this.Write(value);
	}

	// Token: 0x06006815 RID: 26645 RVA: 0x001BD883 File Offset: 0x001BBA83
	public void Serialize(ref ushort value)
	{
		this.Write(value);
	}

	// Token: 0x06006816 RID: 26646 RVA: 0x001BD88D File Offset: 0x001BBA8D
	public void Serialize(ref int value)
	{
		this.Write(value);
	}

	// Token: 0x06006817 RID: 26647 RVA: 0x001BD897 File Offset: 0x001BBA97
	public void Serialize(ref uint value)
	{
		this.Write(value);
	}

	// Token: 0x06006818 RID: 26648 RVA: 0x001BD8A1 File Offset: 0x001BBAA1
	public void Serialize(ref long value)
	{
		this.Write(value);
	}

	// Token: 0x06006819 RID: 26649 RVA: 0x001BD8AB File Offset: 0x001BBAAB
	public void Serialize(ref ulong value)
	{
		this.Write(value);
	}

	// Token: 0x0600681A RID: 26650 RVA: 0x001BD8B5 File Offset: 0x001BBAB5
	public void Serialize(ref float value)
	{
		this.Write(value);
	}

	// Token: 0x0600681B RID: 26651 RVA: 0x001BD8BF File Offset: 0x001BBABF
	public void Serialize(ref double value)
	{
		this.Write(value);
	}

	// Token: 0x0600681C RID: 26652 RVA: 0x001BD8C9 File Offset: 0x001BBAC9
	public void Serialize(ref string value, uint? maxSize)
	{
		if (value != null && maxSize != null && (long)value.Length > (long)((ulong)maxSize.Value))
		{
			throw GClass1369.InvalidMaxSize(value.Length, maxSize.Value);
		}
		this.Write(value);
	}

	// Token: 0x0600681D RID: 26653 RVA: 0x001BD906 File Offset: 0x001BBB06
	public void Serialize(ref Vector3 value)
	{
		this.Write(value);
	}

	// Token: 0x0600681E RID: 26654 RVA: 0x001BD914 File Offset: 0x001BBB14
	public void Serialize(ref Vector2 value)
	{
		this.Write(value);
	}

	// Token: 0x0600681F RID: 26655 RVA: 0x001BD922 File Offset: 0x001BBB22
	public void Serialize(ref Quaternion value)
	{
		this.Write(value);
	}

	// Token: 0x06006820 RID: 26656 RVA: 0x001BD930 File Offset: 0x001BBB30
	public void Serialize(ref bool value)
	{
		this.Write(value);
	}

	// Token: 0x06006821 RID: 26657 RVA: 0x001BD93A File Offset: 0x001BBB3A
	public void Serialize<[Attribute1] TEnum>(ref TEnum value) where TEnum : struct, ValueType, Enum, IConvertible
	{
		this.Write<TEnum>(value);
	}

	// Token: 0x06006822 RID: 26658 RVA: 0x001BD948 File Offset: 0x001BBB48
	public bool SerializeCheck(uint checkNumber, string message = null)
	{
		this.WriteCheck(checkNumber);
		return true;
	}

	// Token: 0x06006823 RID: 26659 RVA: 0x001BD952 File Offset: 0x001BBB52
	public void SerializeAlign()
	{
		this.WriteAlign();
	}

	// Token: 0x04005B8F RID: 23439
	[NonSerialized]
	public IMeasureStatistics IMeasureStatistics;
}
