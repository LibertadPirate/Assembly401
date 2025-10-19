using System;
using System.Runtime.CompilerServices;
using FlyingWormConsole3.LiteNetLib.Utils;

// Token: 0x02000E2C RID: 3628
public class GClass1487
{
	// Token: 0x17000FAF RID: 4015
	// (get) Token: 0x060070D1 RID: 28881 RVA: 0x001C3A23 File Offset: 0x001C1C23
	// (set) Token: 0x060070D2 RID: 28882 RVA: 0x001C3A2B File Offset: 0x001C1C2B
	public byte[] Bytes { get; set; }

	// Token: 0x17000FB0 RID: 4016
	// (get) Token: 0x060070D3 RID: 28883 RVA: 0x001C3A34 File Offset: 0x001C1C34
	public NtpLeapIndicator LeapIndicator
	{
		get
		{
			return (NtpLeapIndicator)((this.Bytes[0] & 192) >> 6);
		}
	}

	// Token: 0x17000FB1 RID: 4017
	// (get) Token: 0x060070D4 RID: 28884 RVA: 0x001C3A46 File Offset: 0x001C1C46
	// (set) Token: 0x060070D5 RID: 28885 RVA: 0x001C3A55 File Offset: 0x001C1C55
	public int VersionNumber
	{
		get
		{
			return (this.Bytes[0] & 56) >> 3;
		}
		set
		{
			this.Bytes[0] = (byte)(((int)this.Bytes[0] & -57) | value << 3);
		}
	}

	// Token: 0x17000FB2 RID: 4018
	// (get) Token: 0x060070D6 RID: 28886 RVA: 0x001C3A6F File Offset: 0x001C1C6F
	// (set) Token: 0x060070D7 RID: 28887 RVA: 0x001C3A7B File Offset: 0x001C1C7B
	public NtpMode Mode
	{
		get
		{
			return (NtpMode)(this.Bytes[0] & 7);
		}
		set
		{
			this.Bytes[0] = (byte)(((NtpMode)this.Bytes[0] & (NtpMode)(-8)) | value);
		}
	}

	// Token: 0x17000FB3 RID: 4019
	// (get) Token: 0x060070D8 RID: 28888 RVA: 0x001C3A93 File Offset: 0x001C1C93
	public int Stratum
	{
		get
		{
			return (int)this.Bytes[1];
		}
	}

	// Token: 0x17000FB4 RID: 4020
	// (get) Token: 0x060070D9 RID: 28889 RVA: 0x001C3A9D File Offset: 0x001C1C9D
	public int Poll
	{
		get
		{
			return (int)this.Bytes[2];
		}
	}

	// Token: 0x17000FB5 RID: 4021
	// (get) Token: 0x060070DA RID: 28890 RVA: 0x001C3AA7 File Offset: 0x001C1CA7
	public int Precision
	{
		get
		{
			return (int)((sbyte)this.Bytes[3]);
		}
	}

	// Token: 0x17000FB6 RID: 4022
	// (get) Token: 0x060070DB RID: 28891 RVA: 0x001C3AB2 File Offset: 0x001C1CB2
	public TimeSpan RootDelay
	{
		get
		{
			return this.method_5(4);
		}
	}

	// Token: 0x17000FB7 RID: 4023
	// (get) Token: 0x060070DC RID: 28892 RVA: 0x001C3ABB File Offset: 0x001C1CBB
	public TimeSpan RootDispersion
	{
		get
		{
			return this.method_5(8);
		}
	}

	// Token: 0x17000FB8 RID: 4024
	// (get) Token: 0x060070DD RID: 28893 RVA: 0x001C3AC4 File Offset: 0x001C1CC4
	public uint ReferenceId
	{
		get
		{
			return this.method_9(12);
		}
	}

	// Token: 0x17000FB9 RID: 4025
	// (get) Token: 0x060070DE RID: 28894 RVA: 0x001C3ACE File Offset: 0x001C1CCE
	public DateTime? ReferenceTimestamp
	{
		get
		{
			return this.method_3(16);
		}
	}

	// Token: 0x17000FBA RID: 4026
	// (get) Token: 0x060070DF RID: 28895 RVA: 0x001C3AD8 File Offset: 0x001C1CD8
	public DateTime? OriginTimestamp
	{
		get
		{
			return this.method_3(24);
		}
	}

	// Token: 0x17000FBB RID: 4027
	// (get) Token: 0x060070E0 RID: 28896 RVA: 0x001C3AE2 File Offset: 0x001C1CE2
	public DateTime? ReceiveTimestamp
	{
		get
		{
			return this.method_3(32);
		}
	}

	// Token: 0x17000FBC RID: 4028
	// (get) Token: 0x060070E1 RID: 28897 RVA: 0x001C3AEC File Offset: 0x001C1CEC
	// (set) Token: 0x060070E2 RID: 28898 RVA: 0x001C3AF6 File Offset: 0x001C1CF6
	public DateTime? TransmitTimestamp
	{
		get
		{
			return this.method_3(40);
		}
		set
		{
			this.method_4(40, value);
		}
	}

	// Token: 0x17000FBD RID: 4029
	// (get) Token: 0x060070E3 RID: 28899 RVA: 0x001C3B01 File Offset: 0x001C1D01
	// (set) Token: 0x060070E4 RID: 28900 RVA: 0x001C3B09 File Offset: 0x001C1D09
	public DateTime? DestinationTimestamp { get; set; }

	// Token: 0x17000FBE RID: 4030
	// (get) Token: 0x060070E5 RID: 28901 RVA: 0x0044B11C File Offset: 0x0044931C
	public TimeSpan RoundTripTime
	{
		get
		{
			this.method_2();
			return this.ReceiveTimestamp.Value - this.OriginTimestamp.Value + (this.DestinationTimestamp.Value - this.TransmitTimestamp.Value);
		}
	}

	// Token: 0x17000FBF RID: 4031
	// (get) Token: 0x060070E6 RID: 28902 RVA: 0x0044B178 File Offset: 0x00449378
	public TimeSpan CorrectionOffset
	{
		get
		{
			this.method_2();
			return TimeSpan.FromTicks((this.ReceiveTimestamp.Value - this.OriginTimestamp.Value - (this.DestinationTimestamp.Value - this.TransmitTimestamp.Value)).Ticks / 2L);
		}
	}

	// Token: 0x060070E7 RID: 28903 RVA: 0x001C3B12 File Offset: 0x001C1D12
	public GClass1487() : this(new byte[48])
	{
		this.Mode = NtpMode.Client;
		this.VersionNumber = 4;
		this.TransmitTimestamp = new DateTime?(DateTime.UtcNow);
	}

	// Token: 0x060070E8 RID: 28904 RVA: 0x001C3B3F File Offset: 0x001C1D3F
	public GClass1487(byte[] bytes)
	{
		if (bytes.Length < 48)
		{
			throw new ArgumentException("SNTP reply packet must be at least 48 bytes long.", "bytes");
		}
		this.Bytes = bytes;
	}

	// Token: 0x060070E9 RID: 28905 RVA: 0x001C3B65 File Offset: 0x001C1D65
	public static GClass1487 FromServerResponse(byte[] bytes, DateTime destinationTimestamp)
	{
		return new GClass1487(bytes)
		{
			DestinationTimestamp = new DateTime?(destinationTimestamp)
		};
	}

	// Token: 0x060070EA RID: 28906 RVA: 0x0044B1EC File Offset: 0x004493EC
	public void method_0()
	{
		if (this.Mode != NtpMode.Client)
		{
			throw new InvalidOperationException("This is not a request SNTP packet.");
		}
		if (this.VersionNumber == 0)
		{
			throw new InvalidOperationException("Protocol version of the request is not specified.");
		}
		if (this.TransmitTimestamp == null)
		{
			throw new InvalidOperationException("TransmitTimestamp must be set in request packet.");
		}
	}

	// Token: 0x060070EB RID: 28907 RVA: 0x0044B23C File Offset: 0x0044943C
	public void method_1()
	{
		if (this.Mode != NtpMode.Server)
		{
			throw new InvalidOperationException("This is not a reply SNTP packet.");
		}
		if (this.VersionNumber == 0)
		{
			throw new InvalidOperationException("Protocol version of the reply is not specified.");
		}
		if (this.Stratum == 0)
		{
			throw new InvalidOperationException(string.Format("Received Kiss-o'-Death SNTP packet with code 0x{0:x}.", this.ReferenceId));
		}
		if (this.LeapIndicator == NtpLeapIndicator.AlarmCondition)
		{
			throw new InvalidOperationException("SNTP server has unsynchronized clock.");
		}
		this.method_2();
	}

	// Token: 0x060070EC RID: 28908 RVA: 0x0044B2B0 File Offset: 0x004494B0
	public void method_2()
	{
		if (this.OriginTimestamp == null)
		{
			throw new InvalidOperationException("Origin timestamp is missing.");
		}
		if (this.ReceiveTimestamp == null)
		{
			throw new InvalidOperationException("Receive timestamp is missing.");
		}
		if (this.TransmitTimestamp == null)
		{
			throw new InvalidOperationException("Transmit timestamp is missing.");
		}
		if (this.DestinationTimestamp == null)
		{
			throw new InvalidOperationException("Destination timestamp is missing.");
		}
	}

	// Token: 0x060070ED RID: 28909 RVA: 0x0044B32C File Offset: 0x0044952C
	public DateTime? method_3(int offset)
	{
		ulong num = this.method_6(offset);
		if (num == 0UL)
		{
			return null;
		}
		DateTime dateTime_ = GClass1487.DateTime_0;
		return new DateTime?(new DateTime(dateTime_.Ticks + Convert.ToInt64(num * 0.0023283064365386963)));
	}

	// Token: 0x060070EE RID: 28910 RVA: 0x0044B378 File Offset: 0x00449578
	public void method_4(int offset, DateTime? value)
	{
		ulong value2;
		if (value != null)
		{
			double ticks = (double)value.Value.Ticks;
			DateTime dateTime_ = GClass1487.DateTime_0;
			value2 = Convert.ToUInt64((ticks - (double)dateTime_.Ticks) * 429.4967296);
		}
		else
		{
			value2 = 0UL;
		}
		this.method_7(offset, value2);
	}

	// Token: 0x060070EF RID: 28911 RVA: 0x001C3B79 File Offset: 0x001C1D79
	public TimeSpan method_5(int offset)
	{
		return TimeSpan.FromSeconds((double)this.method_8(offset) / 65536.0);
	}

	// Token: 0x060070F0 RID: 28912 RVA: 0x001C3B92 File Offset: 0x001C1D92
	public ulong method_6(int offset)
	{
		return GClass1487.smethod_1(BitConverter.ToUInt64(this.Bytes, offset));
	}

	// Token: 0x060070F1 RID: 28913 RVA: 0x001C3BA5 File Offset: 0x001C1DA5
	public void method_7(int offset, ulong value)
	{
		GClass1481.GetBytes(this.Bytes, offset, GClass1487.smethod_1(value));
	}

	// Token: 0x060070F2 RID: 28914 RVA: 0x001C3BB9 File Offset: 0x001C1DB9
	public int method_8(int offset)
	{
		return (int)this.method_9(offset);
	}

	// Token: 0x060070F3 RID: 28915 RVA: 0x001C3BC2 File Offset: 0x001C1DC2
	public uint method_9(int offset)
	{
		return GClass1487.smethod_0(BitConverter.ToUInt32(this.Bytes, offset));
	}

	// Token: 0x060070F4 RID: 28916 RVA: 0x001C3BD5 File Offset: 0x001C1DD5
	public static uint smethod_0(uint x)
	{
		return (x & 255U) << 24 | (x & 65280U) << 8 | (x & 16711680U) >> 8 | (x & 4278190080U) >> 24;
	}

	// Token: 0x060070F5 RID: 28917 RVA: 0x001C3C00 File Offset: 0x001C1E00
	public static ulong smethod_1(ulong x)
	{
		return (ulong)GClass1487.smethod_0((uint)x) << 32 | (ulong)GClass1487.smethod_0((uint)(x >> 32));
	}

	// Token: 0x0400620D RID: 25101
	[NonSerialized]
	public static DateTime DateTime_0 = new DateTime(1900, 1, 1);

	// Token: 0x0400620E RID: 25102
	[CompilerGenerated]
	[NonSerialized]
	public byte[] Byte_0;

	// Token: 0x0400620F RID: 25103
	[CompilerGenerated]
	[NonSerialized]
	public DateTime? Nullable_0;
}
