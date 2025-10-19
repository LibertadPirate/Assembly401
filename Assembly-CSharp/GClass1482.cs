using System;
using System.Net;
using System.Text;

// Token: 0x02000E26 RID: 3622
public class GClass1482
{
	// Token: 0x17000FA4 RID: 4004
	// (get) Token: 0x06007026 RID: 28710 RVA: 0x001C2D62 File Offset: 0x001C0F62
	public byte[] RawData
	{
		get
		{
			return this.Byte_0;
		}
	}

	// Token: 0x17000FA5 RID: 4005
	// (get) Token: 0x06007027 RID: 28711 RVA: 0x001C2D6A File Offset: 0x001C0F6A
	public int RawDataSize
	{
		get
		{
			return this.Int_1;
		}
	}

	// Token: 0x17000FA6 RID: 4006
	// (get) Token: 0x06007028 RID: 28712 RVA: 0x001C2D72 File Offset: 0x001C0F72
	public int UserDataOffset
	{
		get
		{
			return this.Int_2;
		}
	}

	// Token: 0x17000FA7 RID: 4007
	// (get) Token: 0x06007029 RID: 28713 RVA: 0x001C2D7A File Offset: 0x001C0F7A
	public int UserDataSize
	{
		get
		{
			return this.Int_1 - this.Int_2;
		}
	}

	// Token: 0x17000FA8 RID: 4008
	// (get) Token: 0x0600702A RID: 28714 RVA: 0x001C2D89 File Offset: 0x001C0F89
	public bool IsNull
	{
		get
		{
			return this.Byte_0 == null;
		}
	}

	// Token: 0x17000FA9 RID: 4009
	// (get) Token: 0x0600702B RID: 28715 RVA: 0x001C2D94 File Offset: 0x001C0F94
	public int Position
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17000FAA RID: 4010
	// (get) Token: 0x0600702C RID: 28716 RVA: 0x001C2D9C File Offset: 0x001C0F9C
	public bool EndOfData
	{
		get
		{
			return this.Int_0 == this.Int_1;
		}
	}

	// Token: 0x17000FAB RID: 4011
	// (get) Token: 0x0600702D RID: 28717 RVA: 0x001C2DAC File Offset: 0x001C0FAC
	public int AvailableBytes
	{
		get
		{
			return this.Int_1 - this.Int_0;
		}
	}

	// Token: 0x0600702E RID: 28718 RVA: 0x001C2DBB File Offset: 0x001C0FBB
	public void SkipBytes(int count)
	{
		this.Int_0 += count;
	}

	// Token: 0x0600702F RID: 28719 RVA: 0x001C2DCB File Offset: 0x001C0FCB
	public void SetSource(GClass1484 dataWriter)
	{
		this.Byte_0 = dataWriter.Data;
		this.Int_0 = 0;
		this.Int_2 = 0;
		this.Int_1 = dataWriter.Length;
	}

	// Token: 0x06007030 RID: 28720 RVA: 0x001C2DF3 File Offset: 0x001C0FF3
	public void SetSource(byte[] source)
	{
		this.Byte_0 = source;
		this.Int_0 = 0;
		this.Int_2 = 0;
		this.Int_1 = source.Length;
	}

	// Token: 0x06007031 RID: 28721 RVA: 0x001C2E13 File Offset: 0x001C1013
	public void SetSource(byte[] source, int offset)
	{
		this.Byte_0 = source;
		this.Int_0 = offset;
		this.Int_2 = offset;
		this.Int_1 = source.Length;
	}

	// Token: 0x06007032 RID: 28722 RVA: 0x001C2E33 File Offset: 0x001C1033
	public void SetSource(byte[] source, int offset, int maxSize)
	{
		this.Byte_0 = source;
		this.Int_0 = offset;
		this.Int_2 = offset;
		this.Int_1 = maxSize;
	}

	// Token: 0x06007033 RID: 28723 RVA: 0x001C2E51 File Offset: 0x001C1051
	public GClass1482()
	{
	}

	// Token: 0x06007034 RID: 28724 RVA: 0x001C2E59 File Offset: 0x001C1059
	public GClass1482(GClass1484 writer)
	{
		this.SetSource(writer);
	}

	// Token: 0x06007035 RID: 28725 RVA: 0x001C2E68 File Offset: 0x001C1068
	public GClass1482(byte[] source)
	{
		this.SetSource(source);
	}

	// Token: 0x06007036 RID: 28726 RVA: 0x001C2E77 File Offset: 0x001C1077
	public GClass1482(byte[] source, int offset)
	{
		this.SetSource(source, offset);
	}

	// Token: 0x06007037 RID: 28727 RVA: 0x001C2E87 File Offset: 0x001C1087
	public GClass1482(byte[] source, int offset, int maxSize)
	{
		this.SetSource(source, offset, maxSize);
	}

	// Token: 0x06007038 RID: 28728 RVA: 0x0044A000 File Offset: 0x00448200
	public IPEndPoint GetNetEndPoint()
	{
		string @string = this.GetString(1000);
		int @int = this.GetInt();
		return GClass1479.MakeEndPoint(@string, @int);
	}

	// Token: 0x06007039 RID: 28729 RVA: 0x001C2E98 File Offset: 0x001C1098
	public byte GetByte()
	{
		byte result = this.Byte_0[this.Int_0];
		this.Int_0++;
		return result;
	}

	// Token: 0x0600703A RID: 28730 RVA: 0x001C2EB5 File Offset: 0x001C10B5
	public sbyte GetSByte()
	{
		sbyte result = (sbyte)this.Byte_0[this.Int_0];
		this.Int_0++;
		return result;
	}

	// Token: 0x0600703B RID: 28731 RVA: 0x0044A028 File Offset: 0x00448228
	public bool[] GetBoolArray()
	{
		ushort num = BitConverter.ToUInt16(this.Byte_0, this.Int_0);
		this.Int_0 += 2;
		bool[] array = new bool[(int)num];
		Buffer.BlockCopy(this.Byte_0, this.Int_0, array, 0, (int)num);
		this.Int_0 += (int)num;
		return array;
	}

	// Token: 0x0600703C RID: 28732 RVA: 0x0044A080 File Offset: 0x00448280
	public ushort[] GetUShortArray()
	{
		ushort num = BitConverter.ToUInt16(this.Byte_0, this.Int_0);
		this.Int_0 += 2;
		ushort[] array = new ushort[(int)num];
		Buffer.BlockCopy(this.Byte_0, this.Int_0, array, 0, (int)(num * 2));
		this.Int_0 += (int)(num * 2);
		return array;
	}

	// Token: 0x0600703D RID: 28733 RVA: 0x0044A0DC File Offset: 0x004482DC
	public short[] GetShortArray()
	{
		ushort num = BitConverter.ToUInt16(this.Byte_0, this.Int_0);
		this.Int_0 += 2;
		short[] array = new short[(int)num];
		Buffer.BlockCopy(this.Byte_0, this.Int_0, array, 0, (int)(num * 2));
		this.Int_0 += (int)(num * 2);
		return array;
	}

	// Token: 0x0600703E RID: 28734 RVA: 0x0044A138 File Offset: 0x00448338
	public long[] GetLongArray()
	{
		ushort num = BitConverter.ToUInt16(this.Byte_0, this.Int_0);
		this.Int_0 += 2;
		long[] array = new long[(int)num];
		Buffer.BlockCopy(this.Byte_0, this.Int_0, array, 0, (int)(num * 8));
		this.Int_0 += (int)(num * 8);
		return array;
	}

	// Token: 0x0600703F RID: 28735 RVA: 0x0044A194 File Offset: 0x00448394
	public ulong[] GetULongArray()
	{
		ushort num = BitConverter.ToUInt16(this.Byte_0, this.Int_0);
		this.Int_0 += 2;
		ulong[] array = new ulong[(int)num];
		Buffer.BlockCopy(this.Byte_0, this.Int_0, array, 0, (int)(num * 8));
		this.Int_0 += (int)(num * 8);
		return array;
	}

	// Token: 0x06007040 RID: 28736 RVA: 0x0044A1F0 File Offset: 0x004483F0
	public int[] GetIntArray()
	{
		ushort num = BitConverter.ToUInt16(this.Byte_0, this.Int_0);
		this.Int_0 += 2;
		int[] array = new int[(int)num];
		Buffer.BlockCopy(this.Byte_0, this.Int_0, array, 0, (int)(num * 4));
		this.Int_0 += (int)(num * 4);
		return array;
	}

	// Token: 0x06007041 RID: 28737 RVA: 0x0044A24C File Offset: 0x0044844C
	public uint[] GetUIntArray()
	{
		ushort num = BitConverter.ToUInt16(this.Byte_0, this.Int_0);
		this.Int_0 += 2;
		uint[] array = new uint[(int)num];
		Buffer.BlockCopy(this.Byte_0, this.Int_0, array, 0, (int)(num * 4));
		this.Int_0 += (int)(num * 4);
		return array;
	}

	// Token: 0x06007042 RID: 28738 RVA: 0x0044A2A8 File Offset: 0x004484A8
	public float[] GetFloatArray()
	{
		ushort num = BitConverter.ToUInt16(this.Byte_0, this.Int_0);
		this.Int_0 += 2;
		float[] array = new float[(int)num];
		Buffer.BlockCopy(this.Byte_0, this.Int_0, array, 0, (int)(num * 4));
		this.Int_0 += (int)(num * 4);
		return array;
	}

	// Token: 0x06007043 RID: 28739 RVA: 0x0044A304 File Offset: 0x00448504
	public double[] GetDoubleArray()
	{
		ushort num = BitConverter.ToUInt16(this.Byte_0, this.Int_0);
		this.Int_0 += 2;
		double[] array = new double[(int)num];
		Buffer.BlockCopy(this.Byte_0, this.Int_0, array, 0, (int)(num * 8));
		this.Int_0 += (int)(num * 8);
		return array;
	}

	// Token: 0x06007044 RID: 28740 RVA: 0x0044A360 File Offset: 0x00448560
	public string[] GetStringArray()
	{
		ushort num = BitConverter.ToUInt16(this.Byte_0, this.Int_0);
		this.Int_0 += 2;
		string[] array = new string[(int)num];
		for (int i = 0; i < (int)num; i++)
		{
			array[i] = this.GetString();
		}
		return array;
	}

	// Token: 0x06007045 RID: 28741 RVA: 0x0044A3AC File Offset: 0x004485AC
	public string[] GetStringArray(int maxStringLength)
	{
		ushort num = BitConverter.ToUInt16(this.Byte_0, this.Int_0);
		this.Int_0 += 2;
		string[] array = new string[(int)num];
		for (int i = 0; i < (int)num; i++)
		{
			array[i] = this.GetString(maxStringLength);
		}
		return array;
	}

	// Token: 0x06007046 RID: 28742 RVA: 0x001C2ED3 File Offset: 0x001C10D3
	public bool GetBool()
	{
		bool result = this.Byte_0[this.Int_0] > 0;
		this.Int_0++;
		return result;
	}

	// Token: 0x06007047 RID: 28743 RVA: 0x001C2EF3 File Offset: 0x001C10F3
	public char GetChar()
	{
		char result = BitConverter.ToChar(this.Byte_0, this.Int_0);
		this.Int_0 += 2;
		return result;
	}

	// Token: 0x06007048 RID: 28744 RVA: 0x001C2F14 File Offset: 0x001C1114
	public ushort GetUShort()
	{
		ushort result = BitConverter.ToUInt16(this.Byte_0, this.Int_0);
		this.Int_0 += 2;
		return result;
	}

	// Token: 0x06007049 RID: 28745 RVA: 0x001C2F35 File Offset: 0x001C1135
	public short GetShort()
	{
		short result = BitConverter.ToInt16(this.Byte_0, this.Int_0);
		this.Int_0 += 2;
		return result;
	}

	// Token: 0x0600704A RID: 28746 RVA: 0x001C2F56 File Offset: 0x001C1156
	public long GetLong()
	{
		long result = BitConverter.ToInt64(this.Byte_0, this.Int_0);
		this.Int_0 += 8;
		return result;
	}

	// Token: 0x0600704B RID: 28747 RVA: 0x001C2F77 File Offset: 0x001C1177
	public ulong GetULong()
	{
		ulong result = BitConverter.ToUInt64(this.Byte_0, this.Int_0);
		this.Int_0 += 8;
		return result;
	}

	// Token: 0x0600704C RID: 28748 RVA: 0x001C2F98 File Offset: 0x001C1198
	public int GetInt()
	{
		int result = BitConverter.ToInt32(this.Byte_0, this.Int_0);
		this.Int_0 += 4;
		return result;
	}

	// Token: 0x0600704D RID: 28749 RVA: 0x001C2FB9 File Offset: 0x001C11B9
	public uint GetUInt()
	{
		uint result = BitConverter.ToUInt32(this.Byte_0, this.Int_0);
		this.Int_0 += 4;
		return result;
	}

	// Token: 0x0600704E RID: 28750 RVA: 0x001C2FDA File Offset: 0x001C11DA
	public float GetFloat()
	{
		float result = BitConverter.ToSingle(this.Byte_0, this.Int_0);
		this.Int_0 += 4;
		return result;
	}

	// Token: 0x0600704F RID: 28751 RVA: 0x001C2FFB File Offset: 0x001C11FB
	public double GetDouble()
	{
		double result = BitConverter.ToDouble(this.Byte_0, this.Int_0);
		this.Int_0 += 8;
		return result;
	}

	// Token: 0x06007050 RID: 28752 RVA: 0x0044A3F8 File Offset: 0x004485F8
	public string GetString(int maxLength)
	{
		int @int = this.GetInt();
		if (@int <= 0 || @int > maxLength * 2)
		{
			return string.Empty;
		}
		if (Encoding.UTF8.GetCharCount(this.Byte_0, this.Int_0, @int) > maxLength)
		{
			return string.Empty;
		}
		string @string = Encoding.UTF8.GetString(this.Byte_0, this.Int_0, @int);
		this.Int_0 += @int;
		return @string;
	}

	// Token: 0x06007051 RID: 28753 RVA: 0x0044A464 File Offset: 0x00448664
	public string GetString()
	{
		int @int = this.GetInt();
		if (@int <= 0)
		{
			return string.Empty;
		}
		string @string = Encoding.UTF8.GetString(this.Byte_0, this.Int_0, @int);
		this.Int_0 += @int;
		return @string;
	}

	// Token: 0x06007052 RID: 28754 RVA: 0x001C301C File Offset: 0x001C121C
	public ArraySegment<byte> GetRemainingBytesSegment()
	{
		ArraySegment<byte> result = new ArraySegment<byte>(this.Byte_0, this.Int_0, this.AvailableBytes);
		this.Int_0 = this.Byte_0.Length;
		return result;
	}

	// Token: 0x06007053 RID: 28755 RVA: 0x0044A4A8 File Offset: 0x004486A8
	public T Get<T>() where T : GInterface143, new()
	{
		T result = Activator.CreateInstance<T>();
		result.Deserialize(this);
		return result;
	}

	// Token: 0x06007054 RID: 28756 RVA: 0x0044A4CC File Offset: 0x004486CC
	public byte[] GetRemainingBytes()
	{
		byte[] array = new byte[this.AvailableBytes];
		Buffer.BlockCopy(this.Byte_0, this.Int_0, array, 0, this.AvailableBytes);
		this.Int_0 = this.Byte_0.Length;
		return array;
	}

	// Token: 0x06007055 RID: 28757 RVA: 0x001C3043 File Offset: 0x001C1243
	public void GetBytes(byte[] destination, int start, int count)
	{
		Buffer.BlockCopy(this.Byte_0, this.Int_0, destination, start, count);
		this.Int_0 += count;
	}

	// Token: 0x06007056 RID: 28758 RVA: 0x001C3067 File Offset: 0x001C1267
	public void GetBytes(byte[] destination, int count)
	{
		Buffer.BlockCopy(this.Byte_0, this.Int_0, destination, 0, count);
		this.Int_0 += count;
	}

	// Token: 0x06007057 RID: 28759 RVA: 0x0044A510 File Offset: 0x00448710
	public sbyte[] GetSBytesWithLength()
	{
		int @int = this.GetInt();
		sbyte[] array = new sbyte[@int];
		Buffer.BlockCopy(this.Byte_0, this.Int_0, array, 0, @int);
		this.Int_0 += @int;
		return array;
	}

	// Token: 0x06007058 RID: 28760 RVA: 0x0044A550 File Offset: 0x00448750
	public byte[] GetBytesWithLength()
	{
		int @int = this.GetInt();
		byte[] array = new byte[@int];
		Buffer.BlockCopy(this.Byte_0, this.Int_0, array, 0, @int);
		this.Int_0 += @int;
		return array;
	}

	// Token: 0x06007059 RID: 28761 RVA: 0x001C308B File Offset: 0x001C128B
	public byte PeekByte()
	{
		return this.Byte_0[this.Int_0];
	}

	// Token: 0x0600705A RID: 28762 RVA: 0x001C309A File Offset: 0x001C129A
	public sbyte PeekSByte()
	{
		return (sbyte)this.Byte_0[this.Int_0];
	}

	// Token: 0x0600705B RID: 28763 RVA: 0x001C30AA File Offset: 0x001C12AA
	public bool PeekBool()
	{
		return this.Byte_0[this.Int_0] > 0;
	}

	// Token: 0x0600705C RID: 28764 RVA: 0x001C30BC File Offset: 0x001C12BC
	public char PeekChar()
	{
		return BitConverter.ToChar(this.Byte_0, this.Int_0);
	}

	// Token: 0x0600705D RID: 28765 RVA: 0x001C30CF File Offset: 0x001C12CF
	public ushort PeekUShort()
	{
		return BitConverter.ToUInt16(this.Byte_0, this.Int_0);
	}

	// Token: 0x0600705E RID: 28766 RVA: 0x001C30E2 File Offset: 0x001C12E2
	public short PeekShort()
	{
		return BitConverter.ToInt16(this.Byte_0, this.Int_0);
	}

	// Token: 0x0600705F RID: 28767 RVA: 0x001C30F5 File Offset: 0x001C12F5
	public long PeekLong()
	{
		return BitConverter.ToInt64(this.Byte_0, this.Int_0);
	}

	// Token: 0x06007060 RID: 28768 RVA: 0x001C3108 File Offset: 0x001C1308
	public ulong PeekULong()
	{
		return BitConverter.ToUInt64(this.Byte_0, this.Int_0);
	}

	// Token: 0x06007061 RID: 28769 RVA: 0x001C311B File Offset: 0x001C131B
	public int PeekInt()
	{
		return BitConverter.ToInt32(this.Byte_0, this.Int_0);
	}

	// Token: 0x06007062 RID: 28770 RVA: 0x001C312E File Offset: 0x001C132E
	public uint PeekUInt()
	{
		return BitConverter.ToUInt32(this.Byte_0, this.Int_0);
	}

	// Token: 0x06007063 RID: 28771 RVA: 0x001C3141 File Offset: 0x001C1341
	public float PeekFloat()
	{
		return BitConverter.ToSingle(this.Byte_0, this.Int_0);
	}

	// Token: 0x06007064 RID: 28772 RVA: 0x001C3154 File Offset: 0x001C1354
	public double PeekDouble()
	{
		return BitConverter.ToDouble(this.Byte_0, this.Int_0);
	}

	// Token: 0x06007065 RID: 28773 RVA: 0x0044A590 File Offset: 0x00448790
	public string PeekString(int maxLength)
	{
		int num = BitConverter.ToInt32(this.Byte_0, this.Int_0);
		if (num <= 0 || num > maxLength * 2)
		{
			return string.Empty;
		}
		if (Encoding.UTF8.GetCharCount(this.Byte_0, this.Int_0 + 4, num) > maxLength)
		{
			return string.Empty;
		}
		return Encoding.UTF8.GetString(this.Byte_0, this.Int_0 + 4, num);
	}

	// Token: 0x06007066 RID: 28774 RVA: 0x0044A5FC File Offset: 0x004487FC
	public string PeekString()
	{
		int num = BitConverter.ToInt32(this.Byte_0, this.Int_0);
		if (num <= 0)
		{
			return string.Empty;
		}
		return Encoding.UTF8.GetString(this.Byte_0, this.Int_0 + 4, num);
	}

	// Token: 0x06007067 RID: 28775 RVA: 0x001C3167 File Offset: 0x001C1367
	public bool TryGetByte(out byte result)
	{
		if (this.AvailableBytes >= 1)
		{
			result = this.GetByte();
			return true;
		}
		result = 0;
		return false;
	}

	// Token: 0x06007068 RID: 28776 RVA: 0x001C3180 File Offset: 0x001C1380
	public bool TryGetSByte(out sbyte result)
	{
		if (this.AvailableBytes >= 1)
		{
			result = this.GetSByte();
			return true;
		}
		result = 0;
		return false;
	}

	// Token: 0x06007069 RID: 28777 RVA: 0x001C3199 File Offset: 0x001C1399
	public bool TryGetBool(out bool result)
	{
		if (this.AvailableBytes >= 1)
		{
			result = this.GetBool();
			return true;
		}
		result = false;
		return false;
	}

	// Token: 0x0600706A RID: 28778 RVA: 0x001C31B2 File Offset: 0x001C13B2
	public bool TryGetChar(out char result)
	{
		if (this.AvailableBytes >= 2)
		{
			result = this.GetChar();
			return true;
		}
		result = '\0';
		return false;
	}

	// Token: 0x0600706B RID: 28779 RVA: 0x001C31CB File Offset: 0x001C13CB
	public bool TryGetShort(out short result)
	{
		if (this.AvailableBytes >= 2)
		{
			result = this.GetShort();
			return true;
		}
		result = 0;
		return false;
	}

	// Token: 0x0600706C RID: 28780 RVA: 0x001C31E4 File Offset: 0x001C13E4
	public bool TryGetUShort(out ushort result)
	{
		if (this.AvailableBytes >= 2)
		{
			result = this.GetUShort();
			return true;
		}
		result = 0;
		return false;
	}

	// Token: 0x0600706D RID: 28781 RVA: 0x001C31FD File Offset: 0x001C13FD
	public bool TryGetInt(out int result)
	{
		if (this.AvailableBytes >= 4)
		{
			result = this.GetInt();
			return true;
		}
		result = 0;
		return false;
	}

	// Token: 0x0600706E RID: 28782 RVA: 0x001C3216 File Offset: 0x001C1416
	public bool TryGetUInt(out uint result)
	{
		if (this.AvailableBytes >= 4)
		{
			result = this.GetUInt();
			return true;
		}
		result = 0U;
		return false;
	}

	// Token: 0x0600706F RID: 28783 RVA: 0x001C322F File Offset: 0x001C142F
	public bool TryGetLong(out long result)
	{
		if (this.AvailableBytes >= 8)
		{
			result = this.GetLong();
			return true;
		}
		result = 0L;
		return false;
	}

	// Token: 0x06007070 RID: 28784 RVA: 0x001C3250 File Offset: 0x001C1450
	public bool TryGetULong(out ulong result)
	{
		if (this.AvailableBytes >= 8)
		{
			result = this.GetULong();
			return true;
		}
		result = 0UL;
		return false;
	}

	// Token: 0x06007071 RID: 28785 RVA: 0x001C3271 File Offset: 0x001C1471
	public bool TryGetFloat(out float result)
	{
		if (this.AvailableBytes >= 4)
		{
			result = this.GetFloat();
			return true;
		}
		result = 0f;
		return false;
	}

	// Token: 0x06007072 RID: 28786 RVA: 0x001C328E File Offset: 0x001C148E
	public bool TryGetDouble(out double result)
	{
		if (this.AvailableBytes >= 8)
		{
			result = this.GetDouble();
			return true;
		}
		result = 0.0;
		return false;
	}

	// Token: 0x06007073 RID: 28787 RVA: 0x0044A640 File Offset: 0x00448840
	public bool TryGetString(out string result)
	{
		if (this.AvailableBytes >= 4)
		{
			int num = this.PeekInt();
			if (this.AvailableBytes >= num + 4)
			{
				result = this.GetString();
				return true;
			}
		}
		result = null;
		return false;
	}

	// Token: 0x06007074 RID: 28788 RVA: 0x0044A678 File Offset: 0x00448878
	public bool TryGetStringArray(out string[] result)
	{
		ushort num;
		if (!this.TryGetUShort(out num))
		{
			result = null;
			return false;
		}
		result = new string[(int)num];
		for (int i = 0; i < (int)num; i++)
		{
			if (!this.TryGetString(out result[i]))
			{
				result = null;
				return false;
			}
		}
		return true;
	}

	// Token: 0x06007075 RID: 28789 RVA: 0x0044A6C0 File Offset: 0x004488C0
	public bool TryGetBytesWithLength(out byte[] result)
	{
		if (this.AvailableBytes >= 4)
		{
			int num = this.PeekInt();
			if (num >= 0 && this.AvailableBytes >= num + 4)
			{
				result = this.GetBytesWithLength();
				return true;
			}
		}
		result = null;
		return false;
	}

	// Token: 0x06007076 RID: 28790 RVA: 0x001C32AF File Offset: 0x001C14AF
	public void Clear()
	{
		this.Int_0 = 0;
		this.Int_1 = 0;
		this.Byte_0 = null;
	}

	// Token: 0x040061FF RID: 25087
	[NonSerialized]
	public byte[] Byte_0;

	// Token: 0x04006200 RID: 25088
	[NonSerialized]
	public int Int_0;

	// Token: 0x04006201 RID: 25089
	[NonSerialized]
	public int Int_1;

	// Token: 0x04006202 RID: 25090
	[NonSerialized]
	public int Int_2;
}
