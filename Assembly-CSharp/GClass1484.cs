using System;
using System.Net;
using System.Text;

// Token: 0x02000E27 RID: 3623
public class GClass1484
{
	// Token: 0x17000FAC RID: 4012
	// (get) Token: 0x06007077 RID: 28791 RVA: 0x001C32C6 File Offset: 0x001C14C6
	public int Capacity
	{
		get
		{
			return this.Byte_0.Length;
		}
	}

	// Token: 0x06007078 RID: 28792 RVA: 0x001C32D0 File Offset: 0x001C14D0
	public GClass1484() : this(true, 64)
	{
	}

	// Token: 0x06007079 RID: 28793 RVA: 0x001C32DB File Offset: 0x001C14DB
	public GClass1484(bool autoResize) : this(autoResize, 64)
	{
	}

	// Token: 0x0600707A RID: 28794 RVA: 0x001C32E6 File Offset: 0x001C14E6
	public GClass1484(bool autoResize, int initialSize)
	{
		this.Byte_0 = new byte[initialSize];
		this.Bool_0 = autoResize;
	}

	// Token: 0x0600707B RID: 28795 RVA: 0x001C3301 File Offset: 0x001C1501
	public static GClass1484 FromBytes(byte[] bytes, bool copy)
	{
		if (copy)
		{
			GClass1484 gclass = new GClass1484(true, bytes.Length);
			gclass.Put(bytes);
			return gclass;
		}
		return new GClass1484(true, 0)
		{
			Byte_0 = bytes,
			Int_0 = bytes.Length
		};
	}

	// Token: 0x0600707C RID: 28796 RVA: 0x001C332E File Offset: 0x001C152E
	public static GClass1484 FromBytes(byte[] bytes, int offset, int length)
	{
		GClass1484 gclass = new GClass1484(true, bytes.Length);
		gclass.Put(bytes, offset, length);
		return gclass;
	}

	// Token: 0x0600707D RID: 28797 RVA: 0x001C3342 File Offset: 0x001C1542
	public static GClass1484 FromString(string value)
	{
		GClass1484 gclass = new GClass1484();
		gclass.Put(value);
		return gclass;
	}

	// Token: 0x0600707E RID: 28798 RVA: 0x0044A6FC File Offset: 0x004488FC
	public void ResizeIfNeed(int newSize)
	{
		int i = this.Byte_0.Length;
		if (i < newSize)
		{
			while (i < newSize)
			{
				i *= 2;
			}
			Array.Resize<byte>(ref this.Byte_0, i);
		}
	}

	// Token: 0x0600707F RID: 28799 RVA: 0x001C3350 File Offset: 0x001C1550
	public void Reset(int size)
	{
		this.ResizeIfNeed(size);
		this.Int_0 = 0;
	}

	// Token: 0x06007080 RID: 28800 RVA: 0x001C3360 File Offset: 0x001C1560
	public void Reset()
	{
		this.Int_0 = 0;
	}

	// Token: 0x06007081 RID: 28801 RVA: 0x0044A72C File Offset: 0x0044892C
	public byte[] CopyData()
	{
		byte[] array = new byte[this.Int_0];
		Buffer.BlockCopy(this.Byte_0, 0, array, 0, this.Int_0);
		return array;
	}

	// Token: 0x17000FAD RID: 4013
	// (get) Token: 0x06007082 RID: 28802 RVA: 0x001C3369 File Offset: 0x001C1569
	public byte[] Data
	{
		get
		{
			return this.Byte_0;
		}
	}

	// Token: 0x17000FAE RID: 4014
	// (get) Token: 0x06007083 RID: 28803 RVA: 0x001C3371 File Offset: 0x001C1571
	public int Length
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x06007084 RID: 28804 RVA: 0x001C3379 File Offset: 0x001C1579
	public int SetPosition(int position)
	{
		int int_ = this.Int_0;
		this.Int_0 = position;
		return int_;
	}

	// Token: 0x06007085 RID: 28805 RVA: 0x001C3388 File Offset: 0x001C1588
	public void Put(float value)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + 4);
		}
		GClass1481.GetBytes(this.Byte_0, this.Int_0, value);
		this.Int_0 += 4;
	}

	// Token: 0x06007086 RID: 28806 RVA: 0x001C33C0 File Offset: 0x001C15C0
	public void Put(double value)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + 8);
		}
		GClass1481.GetBytes(this.Byte_0, this.Int_0, value);
		this.Int_0 += 8;
	}

	// Token: 0x06007087 RID: 28807 RVA: 0x001C33F8 File Offset: 0x001C15F8
	public void Put(long value)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + 8);
		}
		GClass1481.GetBytes(this.Byte_0, this.Int_0, value);
		this.Int_0 += 8;
	}

	// Token: 0x06007088 RID: 28808 RVA: 0x001C3430 File Offset: 0x001C1630
	public void Put(ulong value)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + 8);
		}
		GClass1481.GetBytes(this.Byte_0, this.Int_0, value);
		this.Int_0 += 8;
	}

	// Token: 0x06007089 RID: 28809 RVA: 0x001C3468 File Offset: 0x001C1668
	public void Put(int value)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + 4);
		}
		GClass1481.GetBytes(this.Byte_0, this.Int_0, value);
		this.Int_0 += 4;
	}

	// Token: 0x0600708A RID: 28810 RVA: 0x001C34A0 File Offset: 0x001C16A0
	public void Put(uint value)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + 4);
		}
		GClass1481.GetBytes(this.Byte_0, this.Int_0, value);
		this.Int_0 += 4;
	}

	// Token: 0x0600708B RID: 28811 RVA: 0x001C34D8 File Offset: 0x001C16D8
	public void Put(char value)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + 2);
		}
		GClass1481.GetBytes(this.Byte_0, this.Int_0, (ushort)value);
		this.Int_0 += 2;
	}

	// Token: 0x0600708C RID: 28812 RVA: 0x001C3510 File Offset: 0x001C1710
	public void Put(ushort value)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + 2);
		}
		GClass1481.GetBytes(this.Byte_0, this.Int_0, value);
		this.Int_0 += 2;
	}

	// Token: 0x0600708D RID: 28813 RVA: 0x001C3548 File Offset: 0x001C1748
	public void Put(short value)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + 2);
		}
		GClass1481.GetBytes(this.Byte_0, this.Int_0, value);
		this.Int_0 += 2;
	}

	// Token: 0x0600708E RID: 28814 RVA: 0x001C3580 File Offset: 0x001C1780
	public void Put(sbyte value)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + 1);
		}
		this.Byte_0[this.Int_0] = (byte)value;
		this.Int_0++;
	}

	// Token: 0x0600708F RID: 28815 RVA: 0x001C35B5 File Offset: 0x001C17B5
	public void Put(byte value)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + 1);
		}
		this.Byte_0[this.Int_0] = value;
		this.Int_0++;
	}

	// Token: 0x06007090 RID: 28816 RVA: 0x001C35E9 File Offset: 0x001C17E9
	public void Put(byte[] data, int offset, int length)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + length);
		}
		Buffer.BlockCopy(data, offset, this.Byte_0, this.Int_0, length);
		this.Int_0 += length;
	}

	// Token: 0x06007091 RID: 28817 RVA: 0x001C3623 File Offset: 0x001C1823
	public void Put(byte[] data)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + data.Length);
		}
		Buffer.BlockCopy(data, 0, this.Byte_0, this.Int_0, data.Length);
		this.Int_0 += data.Length;
	}

	// Token: 0x06007092 RID: 28818 RVA: 0x0044A75C File Offset: 0x0044895C
	public void PutSBytesWithLength(sbyte[] data, int offset, int length)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + length + 4);
		}
		GClass1481.GetBytes(this.Byte_0, this.Int_0, length);
		Buffer.BlockCopy(data, offset, this.Byte_0, this.Int_0 + 4, length);
		this.Int_0 += length + 4;
	}

	// Token: 0x06007093 RID: 28819 RVA: 0x0044A7BC File Offset: 0x004489BC
	public void PutSBytesWithLength(sbyte[] data)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + data.Length + 4);
		}
		GClass1481.GetBytes(this.Byte_0, this.Int_0, data.Length);
		Buffer.BlockCopy(data, 0, this.Byte_0, this.Int_0 + 4, data.Length);
		this.Int_0 += data.Length + 4;
	}

	// Token: 0x06007094 RID: 28820 RVA: 0x0044A824 File Offset: 0x00448A24
	public void PutBytesWithLength(byte[] data, int offset, int length)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + length + 4);
		}
		GClass1481.GetBytes(this.Byte_0, this.Int_0, length);
		Buffer.BlockCopy(data, offset, this.Byte_0, this.Int_0 + 4, length);
		this.Int_0 += length + 4;
	}

	// Token: 0x06007095 RID: 28821 RVA: 0x0044A884 File Offset: 0x00448A84
	public void PutBytesWithLength(byte[] data)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + data.Length + 4);
		}
		GClass1481.GetBytes(this.Byte_0, this.Int_0, data.Length);
		Buffer.BlockCopy(data, 0, this.Byte_0, this.Int_0 + 4, data.Length);
		this.Int_0 += data.Length + 4;
	}

	// Token: 0x06007096 RID: 28822 RVA: 0x001C3663 File Offset: 0x001C1863
	public void Put(bool value)
	{
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + 1);
		}
		this.Byte_0[this.Int_0] = (value ? 1 : 0);
		this.Int_0++;
	}

	// Token: 0x06007097 RID: 28823 RVA: 0x0044A8EC File Offset: 0x00448AEC
	public void method_0(Array arr, int sz)
	{
		ushort num = (arr == null) ? 0 : ((ushort)arr.Length);
		sz *= (int)num;
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + sz + 2);
		}
		GClass1481.GetBytes(this.Byte_0, this.Int_0, num);
		if (arr != null)
		{
			Buffer.BlockCopy(arr, 0, this.Byte_0, this.Int_0 + 2, sz);
		}
		this.Int_0 += sz + 2;
	}

	// Token: 0x06007098 RID: 28824 RVA: 0x001C369E File Offset: 0x001C189E
	public void PutArray(float[] value)
	{
		this.method_0(value, 4);
	}

	// Token: 0x06007099 RID: 28825 RVA: 0x001C36A8 File Offset: 0x001C18A8
	public void PutArray(double[] value)
	{
		this.method_0(value, 8);
	}

	// Token: 0x0600709A RID: 28826 RVA: 0x001C36B2 File Offset: 0x001C18B2
	public void PutArray(long[] value)
	{
		this.method_0(value, 8);
	}

	// Token: 0x0600709B RID: 28827 RVA: 0x001C36BC File Offset: 0x001C18BC
	public void PutArray(ulong[] value)
	{
		this.method_0(value, 8);
	}

	// Token: 0x0600709C RID: 28828 RVA: 0x001C36C6 File Offset: 0x001C18C6
	public void PutArray(int[] value)
	{
		this.method_0(value, 4);
	}

	// Token: 0x0600709D RID: 28829 RVA: 0x001C36D0 File Offset: 0x001C18D0
	public void PutArray(uint[] value)
	{
		this.method_0(value, 4);
	}

	// Token: 0x0600709E RID: 28830 RVA: 0x001C36DA File Offset: 0x001C18DA
	public void PutArray(ushort[] value)
	{
		this.method_0(value, 2);
	}

	// Token: 0x0600709F RID: 28831 RVA: 0x001C36E4 File Offset: 0x001C18E4
	public void PutArray(short[] value)
	{
		this.method_0(value, 2);
	}

	// Token: 0x060070A0 RID: 28832 RVA: 0x001C36EE File Offset: 0x001C18EE
	public void PutArray(bool[] value)
	{
		this.method_0(value, 1);
	}

	// Token: 0x060070A1 RID: 28833 RVA: 0x0044A964 File Offset: 0x00448B64
	public void PutArray(string[] value)
	{
		ushort num = (value == null) ? 0 : ((ushort)value.Length);
		this.Put(num);
		for (int i = 0; i < (int)num; i++)
		{
			this.Put(value[i]);
		}
	}

	// Token: 0x060070A2 RID: 28834 RVA: 0x0044A998 File Offset: 0x00448B98
	public void PutArray(string[] value, int maxLength)
	{
		ushort num = (value == null) ? 0 : ((ushort)value.Length);
		this.Put(num);
		for (int i = 0; i < (int)num; i++)
		{
			this.Put(value[i], maxLength);
		}
	}

	// Token: 0x060070A3 RID: 28835 RVA: 0x001C36F8 File Offset: 0x001C18F8
	public void Put(IPEndPoint endPoint)
	{
		this.Put(endPoint.Address.ToString());
		this.Put(endPoint.Port);
	}

	// Token: 0x060070A4 RID: 28836 RVA: 0x0044A9D0 File Offset: 0x00448BD0
	public void Put(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			this.Put(0);
			return;
		}
		int byteCount = Encoding.UTF8.GetByteCount(value);
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + byteCount + 4);
		}
		this.Put(byteCount);
		Encoding.UTF8.GetBytes(value, 0, value.Length, this.Byte_0, this.Int_0);
		this.Int_0 += byteCount;
	}

	// Token: 0x060070A5 RID: 28837 RVA: 0x0044AA48 File Offset: 0x00448C48
	public void Put(string value, int maxLength)
	{
		if (string.IsNullOrEmpty(value))
		{
			this.Put(0);
			return;
		}
		int charCount = (value.Length > maxLength) ? maxLength : value.Length;
		int byteCount = Encoding.UTF8.GetByteCount(value);
		if (this.Bool_0)
		{
			this.ResizeIfNeed(this.Int_0 + byteCount + 4);
		}
		this.Put(byteCount);
		Encoding.UTF8.GetBytes(value, 0, charCount, this.Byte_0, this.Int_0);
		this.Int_0 += byteCount;
	}

	// Token: 0x060070A6 RID: 28838 RVA: 0x001C3717 File Offset: 0x001C1917
	public void Put<T>(T obj) where T : GInterface143
	{
		obj.Serialize(this);
	}

	// Token: 0x04006203 RID: 25091
	[NonSerialized]
	public byte[] Byte_0;

	// Token: 0x04006204 RID: 25092
	[NonSerialized]
	public int Int_0;

	// Token: 0x04006205 RID: 25093
	[NonSerialized]
	public const int Int_1 = 64;

	// Token: 0x04006206 RID: 25094
	[NonSerialized]
	public bool Bool_0;
}
