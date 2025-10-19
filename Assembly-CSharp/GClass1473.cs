using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E07 RID: 3591
public class GClass1473
{
	// Token: 0x06006F28 RID: 28456 RVA: 0x004453C8 File Offset: 0x004435C8
	public GClass1473(Class946 socket)
	{
		this.Class946_0 = socket;
		this.Gclass1485_0.SubscribeReusable<GClass1473.Class937>(new Action<GClass1473.Class937>(this.method_3));
		this.Gclass1485_0.SubscribeReusable<GClass1473.Class936, IPEndPoint>(new Action<GClass1473.Class936, IPEndPoint>(this.method_2));
		this.Gclass1485_0.SubscribeReusable<GClass1473.Class938, IPEndPoint>(new Action<GClass1473.Class938, IPEndPoint>(this.method_4));
	}

	// Token: 0x06006F29 RID: 28457 RVA: 0x00445464 File Offset: 0x00443664
	public void method_0(IPEndPoint senderEndPoint, Class941 packet)
	{
		GClass1482 gclass1482_ = this.Gclass1482_0;
		lock (gclass1482_)
		{
			this.Gclass1482_0.SetSource(packet.RawData, 1, packet.Size);
			this.Gclass1485_0.ReadAllPackets(this.Gclass1482_0, senderEndPoint);
		}
	}

	// Token: 0x06006F2A RID: 28458 RVA: 0x001C2212 File Offset: 0x001C0412
	public void Init(INATIntroductionListener listener)
	{
		this.INATIntroductionListener = listener;
	}

	// Token: 0x06006F2B RID: 28459 RVA: 0x004454C8 File Offset: 0x004436C8
	public void method_1<T>(T packet, IPEndPoint target) where T : class, new()
	{
		SocketError socketError = SocketError.Success;
		this.Gclass1484_0.Reset();
		this.Gclass1484_0.Put(16);
		this.Gclass1485_0.Write<T>(this.Gclass1484_0, packet);
		this.Class946_0.SendTo(this.Gclass1484_0.Data, 0, this.Gclass1484_0.Length, target, ref socketError);
	}

	// Token: 0x06006F2C RID: 28460 RVA: 0x00445528 File Offset: 0x00443728
	public void NatIntroduce(IPEndPoint hostInternal, IPEndPoint hostExternal, IPEndPoint clientInternal, IPEndPoint clientExternal, string additionalInfo)
	{
		GClass1473.Class937 @class = new GClass1473.Class937
		{
			Token = additionalInfo
		};
		@class.Internal = hostInternal;
		@class.External = hostExternal;
		this.method_1<GClass1473.Class937>(@class, clientExternal);
		@class.Internal = clientInternal;
		@class.External = clientExternal;
		this.method_1<GClass1473.Class937>(@class, hostExternal);
	}

	// Token: 0x06006F2D RID: 28461 RVA: 0x00445574 File Offset: 0x00443774
	public void PollEvents()
	{
		if (this.INATIntroductionListener != null && (this.Queue_1.Count != 0 || this.Queue_0.Count != 0))
		{
			Queue<GClass1473.Struct256> queue_ = this.Queue_1;
			lock (queue_)
			{
				while (this.Queue_1.Count > 0)
				{
					GClass1473.Struct256 @struct = this.Queue_1.Dequeue();
					this.INATIntroductionListener.OnNatIntroductionSuccess(@struct.TargetEndPoint, @struct.Type, @struct.Token);
				}
			}
			Queue<GClass1473.Struct255> queue_2 = this.Queue_0;
			lock (queue_2)
			{
				while (this.Queue_0.Count > 0)
				{
					GClass1473.Struct255 struct2 = this.Queue_0.Dequeue();
					this.INATIntroductionListener.OnNatIntroductionRequest(struct2.LocalEndPoint, struct2.RemoteEndPoint, struct2.Token);
				}
			}
			return;
		}
	}

	// Token: 0x06006F2E RID: 28462 RVA: 0x001C221B File Offset: 0x001C041B
	public void SendNatIntroduceRequest(string host, int port, string additionalInfo)
	{
		this.SendNatIntroduceRequest(GClass1479.MakeEndPoint(host, port), additionalInfo);
	}

	// Token: 0x06006F2F RID: 28463 RVA: 0x00445678 File Offset: 0x00443878
	public void SendNatIntroduceRequest(IPEndPoint masterServerEndPoint, string additionalInfo)
	{
		string localIp = GClass1479.GetLocalIp(LocalAddrType.IPv4);
		if (string.IsNullOrEmpty(localIp))
		{
			localIp = GClass1479.GetLocalIp(LocalAddrType.IPv6);
		}
		this.method_1<GClass1473.Class936>(new GClass1473.Class936
		{
			Internal = GClass1479.MakeEndPoint(localIp, this.Class946_0.LocalPort),
			Token = additionalInfo
		}, masterServerEndPoint);
	}

	// Token: 0x06006F30 RID: 28464 RVA: 0x004456C8 File Offset: 0x004438C8
	public void method_2(GClass1473.Class936 req, IPEndPoint senderEndPoint)
	{
		Queue<GClass1473.Struct255> queue_ = this.Queue_0;
		lock (queue_)
		{
			this.Queue_0.Enqueue(new GClass1473.Struct255
			{
				LocalEndPoint = req.Internal,
				RemoteEndPoint = senderEndPoint,
				Token = req.Token
			});
		}
	}

	// Token: 0x06006F31 RID: 28465 RVA: 0x00445738 File Offset: 0x00443938
	public void method_3(GClass1473.Class937 req)
	{
		GClass1473.Class938 @class = new GClass1473.Class938
		{
			Token = req.Token
		};
		this.method_1<GClass1473.Class938>(@class, req.Internal);
		SocketError socketError = SocketError.Success;
		this.Class946_0.Ttl = 2;
		this.Class946_0.SendTo(new byte[]
		{
			17
		}, 0, 1, req.External, ref socketError);
		this.Class946_0.Ttl = 255;
		@class.IsExternal = true;
		this.method_1<GClass1473.Class938>(@class, req.External);
	}

	// Token: 0x06006F32 RID: 28466 RVA: 0x004457B8 File Offset: 0x004439B8
	public void method_4(GClass1473.Class938 req, IPEndPoint senderEndPoint)
	{
		Queue<GClass1473.Struct256> queue_ = this.Queue_1;
		lock (queue_)
		{
			this.Queue_1.Enqueue(new GClass1473.Struct256
			{
				TargetEndPoint = senderEndPoint,
				Type = (req.IsExternal ? NatAddressType.External : NatAddressType.Internal),
				Token = req.Token
			});
		}
	}

	// Token: 0x04006102 RID: 24834
	[NonSerialized]
	public Class946 Class946_0;

	// Token: 0x04006103 RID: 24835
	[NonSerialized]
	public Queue<GClass1473.Struct255> Queue_0 = new Queue<GClass1473.Struct255>();

	// Token: 0x04006104 RID: 24836
	[NonSerialized]
	public Queue<GClass1473.Struct256> Queue_1 = new Queue<GClass1473.Struct256>();

	// Token: 0x04006105 RID: 24837
	[NonSerialized]
	public GClass1482 Gclass1482_0 = new GClass1482();

	// Token: 0x04006106 RID: 24838
	[NonSerialized]
	public GClass1484 Gclass1484_0 = new GClass1484();

	// Token: 0x04006107 RID: 24839
	[NonSerialized]
	public GClass1485 Gclass1485_0 = new GClass1485(256);

	// Token: 0x04006108 RID: 24840
	[NonSerialized]
	public INATIntroductionListener INATIntroductionListener;

	// Token: 0x04006109 RID: 24841
	public const int MaxTokenLength = 256;

	// Token: 0x020027DE RID: 10206
	public struct Struct255
	{
		// Token: 0x0400E6D7 RID: 59095
		public IPEndPoint LocalEndPoint;

		// Token: 0x0400E6D8 RID: 59096
		public IPEndPoint RemoteEndPoint;

		// Token: 0x0400E6D9 RID: 59097
		public string Token;
	}

	// Token: 0x020027DF RID: 10207
	public struct Struct256
	{
		// Token: 0x0400E6DA RID: 59098
		public IPEndPoint TargetEndPoint;

		// Token: 0x0400E6DB RID: 59099
		public NatAddressType Type;

		// Token: 0x0400E6DC RID: 59100
		public string Token;
	}

	// Token: 0x020027E0 RID: 10208
	public class Class936
	{
		// Token: 0x17002EAA RID: 11946
		// (get) Token: 0x06011E10 RID: 73232 RVA: 0x0023A3AA File Offset: 0x002385AA
		// (set) Token: 0x06011E11 RID: 73233 RVA: 0x0023A3B2 File Offset: 0x002385B2
		public IPEndPoint Internal { get; set; }

		// Token: 0x17002EAB RID: 11947
		// (get) Token: 0x06011E12 RID: 73234 RVA: 0x0023A3BB File Offset: 0x002385BB
		// (set) Token: 0x06011E13 RID: 73235 RVA: 0x0023A3C3 File Offset: 0x002385C3
		public string Token { get; set; }

		// Token: 0x0400E6DD RID: 59101
		[CompilerGenerated]
		[NonSerialized]
		public IPEndPoint IpendPoint_0;

		// Token: 0x0400E6DE RID: 59102
		[CompilerGenerated]
		[NonSerialized]
		public string String_0;
	}

	// Token: 0x020027E1 RID: 10209
	public class Class937
	{
		// Token: 0x17002EAC RID: 11948
		// (get) Token: 0x06011E15 RID: 73237 RVA: 0x0023A3D4 File Offset: 0x002385D4
		// (set) Token: 0x06011E16 RID: 73238 RVA: 0x0023A3DC File Offset: 0x002385DC
		public IPEndPoint Internal { get; set; }

		// Token: 0x17002EAD RID: 11949
		// (get) Token: 0x06011E17 RID: 73239 RVA: 0x0023A3E5 File Offset: 0x002385E5
		// (set) Token: 0x06011E18 RID: 73240 RVA: 0x0023A3ED File Offset: 0x002385ED
		public IPEndPoint External { get; set; }

		// Token: 0x17002EAE RID: 11950
		// (get) Token: 0x06011E19 RID: 73241 RVA: 0x0023A3F6 File Offset: 0x002385F6
		// (set) Token: 0x06011E1A RID: 73242 RVA: 0x0023A3FE File Offset: 0x002385FE
		public string Token { get; set; }

		// Token: 0x0400E6DF RID: 59103
		[CompilerGenerated]
		[NonSerialized]
		public IPEndPoint IpendPoint_0;

		// Token: 0x0400E6E0 RID: 59104
		[CompilerGenerated]
		[NonSerialized]
		public IPEndPoint IpendPoint_1;

		// Token: 0x0400E6E1 RID: 59105
		[CompilerGenerated]
		[NonSerialized]
		public string String_0;
	}

	// Token: 0x020027E2 RID: 10210
	public class Class938
	{
		// Token: 0x17002EAF RID: 11951
		// (get) Token: 0x06011E1C RID: 73244 RVA: 0x0023A40F File Offset: 0x0023860F
		// (set) Token: 0x06011E1D RID: 73245 RVA: 0x0023A417 File Offset: 0x00238617
		public string Token { get; set; }

		// Token: 0x17002EB0 RID: 11952
		// (get) Token: 0x06011E1E RID: 73246 RVA: 0x0023A420 File Offset: 0x00238620
		// (set) Token: 0x06011E1F RID: 73247 RVA: 0x0023A428 File Offset: 0x00238628
		public bool IsExternal { get; set; }

		// Token: 0x0400E6E2 RID: 59106
		[CompilerGenerated]
		[NonSerialized]
		public string String_0;

		// Token: 0x0400E6E3 RID: 59107
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_0;
	}
}
