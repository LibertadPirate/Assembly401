using System;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E14 RID: 3604
public class Class941
{
	// Token: 0x06006F96 RID: 28566 RVA: 0x004470A4 File Offset: 0x004452A4
	static Class941()
	{
		for (int i = 0; i < Class941.Int_1.Length; i++)
		{
			switch ((byte)i)
			{
			case 1:
			case 2:
				Class941.Int_1[i] = 4;
				break;
			case 3:
				Class941.Int_1[i] = 3;
				break;
			case 4:
				Class941.Int_1[i] = 11;
				break;
			case 5:
				Class941.Int_1[i] = 14;
				break;
			case 6:
				Class941.Int_1[i] = 11;
				break;
			case 7:
				Class941.Int_1[i] = 9;
				break;
			default:
				Class941.Int_1[i] = 1;
				break;
			}
		}
	}

	// Token: 0x17000F8B RID: 3979
	// (get) Token: 0x06006F97 RID: 28567 RVA: 0x001C2697 File Offset: 0x001C0897
	// (set) Token: 0x06006F98 RID: 28568 RVA: 0x001C26A5 File Offset: 0x001C08A5
	public PacketProperty Property
	{
		get
		{
			return (PacketProperty)(this.RawData[0] & 31);
		}
		set
		{
			this.RawData[0] = ((this.RawData[0] & 224) | (byte)value);
		}
	}

	// Token: 0x17000F8C RID: 3980
	// (get) Token: 0x06006F99 RID: 28569 RVA: 0x001C26C0 File Offset: 0x001C08C0
	// (set) Token: 0x06006F9A RID: 28570 RVA: 0x001C26D0 File Offset: 0x001C08D0
	public byte ConnectionNumber
	{
		get
		{
			return (byte)((this.RawData[0] & 96) >> 5);
		}
		set
		{
			this.RawData[0] = (byte)((int)(this.RawData[0] & 159) | (int)value << 5);
		}
	}

	// Token: 0x17000F8D RID: 3981
	// (get) Token: 0x06006F9B RID: 28571 RVA: 0x001C26ED File Offset: 0x001C08ED
	// (set) Token: 0x06006F9C RID: 28572 RVA: 0x001C26FB File Offset: 0x001C08FB
	public ushort Sequence
	{
		get
		{
			return BitConverter.ToUInt16(this.RawData, 1);
		}
		set
		{
			GClass1481.GetBytes(this.RawData, 1, value);
		}
	}

	// Token: 0x17000F8E RID: 3982
	// (get) Token: 0x06006F9D RID: 28573 RVA: 0x001C270A File Offset: 0x001C090A
	public bool IsFragmented
	{
		get
		{
			return (this.RawData[0] & 128) > 0;
		}
	}

	// Token: 0x06006F9E RID: 28574 RVA: 0x001C271D File Offset: 0x001C091D
	public void MarkFragmented()
	{
		byte[] rawData = this.RawData;
		int num = 0;
		rawData[num] |= 128;
	}

	// Token: 0x17000F8F RID: 3983
	// (get) Token: 0x06006F9F RID: 28575 RVA: 0x001C2735 File Offset: 0x001C0935
	// (set) Token: 0x06006FA0 RID: 28576 RVA: 0x001C273F File Offset: 0x001C093F
	public byte ChannelId
	{
		get
		{
			return this.RawData[3];
		}
		set
		{
			this.RawData[3] = value;
		}
	}

	// Token: 0x17000F90 RID: 3984
	// (get) Token: 0x06006FA1 RID: 28577 RVA: 0x001C274A File Offset: 0x001C094A
	// (set) Token: 0x06006FA2 RID: 28578 RVA: 0x001C2758 File Offset: 0x001C0958
	public ushort FragmentId
	{
		get
		{
			return BitConverter.ToUInt16(this.RawData, 4);
		}
		set
		{
			GClass1481.GetBytes(this.RawData, 4, value);
		}
	}

	// Token: 0x17000F91 RID: 3985
	// (get) Token: 0x06006FA3 RID: 28579 RVA: 0x001C2767 File Offset: 0x001C0967
	// (set) Token: 0x06006FA4 RID: 28580 RVA: 0x001C2775 File Offset: 0x001C0975
	public ushort FragmentPart
	{
		get
		{
			return BitConverter.ToUInt16(this.RawData, 6);
		}
		set
		{
			GClass1481.GetBytes(this.RawData, 6, value);
		}
	}

	// Token: 0x17000F92 RID: 3986
	// (get) Token: 0x06006FA5 RID: 28581 RVA: 0x001C2784 File Offset: 0x001C0984
	// (set) Token: 0x06006FA6 RID: 28582 RVA: 0x001C2792 File Offset: 0x001C0992
	public ushort FragmentsTotal
	{
		get
		{
			return BitConverter.ToUInt16(this.RawData, 8);
		}
		set
		{
			GClass1481.GetBytes(this.RawData, 8, value);
		}
	}

	// Token: 0x06006FA7 RID: 28583 RVA: 0x001C27A1 File Offset: 0x001C09A1
	public Class941(int size)
	{
		this.RawData = new byte[size];
		this.Size = size;
	}

	// Token: 0x06006FA8 RID: 28584 RVA: 0x001C27BC File Offset: 0x001C09BC
	public Class941(PacketProperty property, int size)
	{
		size += Class941.GetHeaderSize(property);
		this.RawData = new byte[size];
		this.Property = property;
		this.Size = size;
	}

	// Token: 0x06006FA9 RID: 28585 RVA: 0x001C27EA File Offset: 0x001C09EA
	public static int GetHeaderSize(PacketProperty property)
	{
		return Class941.Int_1[(int)property];
	}

	// Token: 0x06006FAA RID: 28586 RVA: 0x001C27F3 File Offset: 0x001C09F3
	public int GetHeaderSize()
	{
		return Class941.Int_1[(int)(this.RawData[0] & 31)];
	}

	// Token: 0x06006FAB RID: 28587 RVA: 0x0044715C File Offset: 0x0044535C
	public bool Verify()
	{
		byte b = this.RawData[0] & 31;
		if ((int)b > Class941.Int_0)
		{
			return false;
		}
		int num = Class941.Int_1[(int)b];
		bool flag = (this.RawData[0] & 128) > 0;
		return this.Size >= num && (!flag || this.Size >= num + 6);
	}

	// Token: 0x0400617B RID: 24955
	[NonSerialized]
	public static int Int_0 = Enum.GetValues(typeof(PacketProperty)).Length;

	// Token: 0x0400617C RID: 24956
	[NonSerialized]
	public static int[] Int_1 = new int[Class941.Int_0 + 1];

	// Token: 0x0400617D RID: 24957
	public byte[] RawData;

	// Token: 0x0400617E RID: 24958
	public int Size;

	// Token: 0x0400617F RID: 24959
	public object UserData;

	// Token: 0x04006180 RID: 24960
	public Class941 Next;
}
