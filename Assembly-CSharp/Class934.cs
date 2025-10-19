using System;
using System.Collections.Generic;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E21 RID: 3617
public class Class934 : Class933
{
	// Token: 0x06007010 RID: 28688 RVA: 0x00449458 File Offset: 0x00447658
	public Class934(GClass1477 peer, bool ordered, byte id) : base(peer)
	{
		this.Byte_0 = id;
		this.Int_5 = 64;
		this.Bool_2 = ordered;
		this.Struct257_0 = new Class934.Struct257[this.Int_5];
		for (int i = 0; i < this.Struct257_0.Length; i++)
		{
			this.Struct257_0[i] = default(Class934.Struct257);
		}
		if (this.Bool_2)
		{
			this.DeliveryMethod_0 = DeliveryMethod.ReliableOrdered;
			this.Class941_1 = new Class941[this.Int_5];
		}
		else
		{
			this.DeliveryMethod_0 = DeliveryMethod.ReliableUnordered;
			this.Bool_0 = new bool[this.Int_5];
		}
		this.Int_3 = 0;
		this.Int_1 = 0;
		this.Int_2 = 0;
		this.Int_4 = 0;
		this.Class941_0 = new Class941(PacketProperty.Ack, (this.Int_5 - 1) / 8 + 2)
		{
			ChannelId = id
		};
	}

	// Token: 0x06007011 RID: 28689 RVA: 0x00449530 File Offset: 0x00447730
	public void method_1(Class941 packet)
	{
		if (packet.Size != this.Class941_0.Size)
		{
			return;
		}
		ushort sequence = packet.Sequence;
		int num = GClass1479.smethod_1(this.Int_3, (int)sequence);
		if (sequence >= 32768 || num < 0)
		{
			return;
		}
		if (num >= this.Int_5)
		{
			return;
		}
		byte[] rawData = packet.RawData;
		Class934.Struct257[] struct257_ = this.Struct257_0;
		lock (struct257_)
		{
			for (int num2 = this.Int_3; num2 != this.Int_1; num2 = (num2 + 1) % 32768)
			{
				if (GClass1479.smethod_1(num2, (int)sequence) >= this.Int_5)
				{
					break;
				}
				int num3 = num2 % this.Int_5;
				int num4 = 4 + num3 / 8;
				int num5 = num3 % 8;
				if (((int)rawData[num4] & 1 << num5) == 0)
				{
					if (this.Gclass1477_0.NetManager.EnableStatistics)
					{
						this.Gclass1477_0.Statistics.IncrementPacketLoss();
						this.Gclass1477_0.NetManager.Statistics.IncrementPacketLoss();
					}
				}
				else
				{
					if (num2 == this.Int_3)
					{
						this.Int_3 = (this.Int_3 + 1) % 32768;
					}
					this.Struct257_0[num3].Clear(this.Gclass1477_0);
				}
			}
		}
	}

	// Token: 0x06007012 RID: 28690 RVA: 0x0044968C File Offset: 0x0044788C
	public override bool vmethod_0()
	{
		if (this.Bool_1)
		{
			this.Bool_1 = false;
			Class941 class941_ = this.Class941_0;
			lock (class941_)
			{
				this.Gclass1477_0.method_16(this.Class941_0);
			}
		}
		long ticks = DateTime.UtcNow.Ticks;
		bool flag2 = false;
		Class934.Struct257[] struct257_ = this.Struct257_0;
		lock (struct257_)
		{
			Queue<Class941> queue_ = this.Queue_0;
			lock (queue_)
			{
				while (this.Queue_0.Count > 0)
				{
					if (GClass1479.smethod_1(this.Int_1, this.Int_3) >= this.Int_5)
					{
						break;
					}
					Class941 @class = this.Queue_0.Dequeue();
					@class.Sequence = (ushort)this.Int_1;
					@class.ChannelId = this.Byte_0;
					this.Struct257_0[this.Int_1 % this.Int_5].Init(@class);
					this.Int_1 = (this.Int_1 + 1) % 32768;
				}
			}
			for (int num = this.Int_3; num != this.Int_1; num = (num + 1) % 32768)
			{
				bool flag4;
				this.Struct257_0[num % this.Int_5].TrySend(ticks, this.Gclass1477_0, out flag4);
				if (flag4)
				{
					flag2 = true;
				}
			}
		}
		return flag2 || this.Bool_1 || this.Queue_0.Count > 0;
	}

	// Token: 0x06007013 RID: 28691 RVA: 0x00449840 File Offset: 0x00447A40
	public override bool ProcessPacket(Class941 packet)
	{
		if (packet.Property == PacketProperty.Ack)
		{
			this.method_1(packet);
			return false;
		}
		int sequence = (int)packet.Sequence;
		if (sequence >= 32768)
		{
			return false;
		}
		int num = GClass1479.smethod_1(sequence, this.Int_4);
		if (GClass1479.smethod_1(sequence, this.Int_2) > this.Int_5)
		{
			return false;
		}
		if (num < 0)
		{
			return false;
		}
		if (num >= this.Int_5 * 2)
		{
			return false;
		}
		Class941 class941_ = this.Class941_0;
		int num3;
		lock (class941_)
		{
			int num4;
			int num5;
			if (num >= this.Int_5)
			{
				int num2 = (this.Int_4 + num - this.Int_5 + 1) % 32768;
				this.Class941_0.Sequence = (ushort)num2;
				while (this.Int_4 != num2)
				{
					num3 = this.Int_4 % this.Int_5;
					num4 = 4 + num3 / 8;
					num5 = num3 % 8;
					byte[] rawData = this.Class941_0.RawData;
					int num6 = num4;
					rawData[num6] &= (byte)(~(byte)(1 << num5));
					this.Int_4 = (this.Int_4 + 1) % 32768;
				}
			}
			this.Bool_1 = true;
			num3 = sequence % this.Int_5;
			num4 = 4 + num3 / 8;
			num5 = num3 % 8;
			if (((int)this.Class941_0.RawData[num4] & 1 << num5) != 0)
			{
				return false;
			}
			byte[] rawData2 = this.Class941_0.RawData;
			int num7 = num4;
			rawData2[num7] |= (byte)(1 << num5);
		}
		base.method_0();
		if (sequence == this.Int_2)
		{
			this.Gclass1477_0.method_10(this.DeliveryMethod_0, packet);
			this.Int_2 = (this.Int_2 + 1) % 32768;
			if (this.Bool_2)
			{
				Class941 p;
				while ((p = this.Class941_1[this.Int_2 % this.Int_5]) != null)
				{
					this.Class941_1[this.Int_2 % this.Int_5] = null;
					this.Gclass1477_0.method_10(this.DeliveryMethod_0, p);
					this.Int_2 = (this.Int_2 + 1) % 32768;
				}
			}
			else
			{
				while (this.Bool_0[this.Int_2 % this.Int_5])
				{
					this.Bool_0[this.Int_2 % this.Int_5] = false;
					this.Int_2 = (this.Int_2 + 1) % 32768;
				}
			}
			return true;
		}
		if (this.Bool_2)
		{
			this.Class941_1[num3] = packet;
		}
		else
		{
			this.Bool_0[num3] = true;
			this.Gclass1477_0.method_10(this.DeliveryMethod_0, packet);
		}
		return true;
	}

	// Token: 0x040061E6 RID: 25062
	[NonSerialized]
	public Class941 Class941_0;

	// Token: 0x040061E7 RID: 25063
	[NonSerialized]
	public Class934.Struct257[] Struct257_0;

	// Token: 0x040061E8 RID: 25064
	[NonSerialized]
	public Class941[] Class941_1;

	// Token: 0x040061E9 RID: 25065
	[NonSerialized]
	public bool[] Bool_0;

	// Token: 0x040061EA RID: 25066
	[NonSerialized]
	public int Int_1;

	// Token: 0x040061EB RID: 25067
	[NonSerialized]
	public int Int_2;

	// Token: 0x040061EC RID: 25068
	[NonSerialized]
	public int Int_3;

	// Token: 0x040061ED RID: 25069
	[NonSerialized]
	public int Int_4;

	// Token: 0x040061EE RID: 25070
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040061EF RID: 25071
	[NonSerialized]
	public DeliveryMethod DeliveryMethod_0;

	// Token: 0x040061F0 RID: 25072
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040061F1 RID: 25073
	[NonSerialized]
	public int Int_5;

	// Token: 0x040061F2 RID: 25074
	[NonSerialized]
	public const int Int_6 = 8;

	// Token: 0x040061F3 RID: 25075
	[NonSerialized]
	public byte Byte_0;

	// Token: 0x020027E7 RID: 10215
	public struct Struct257
	{
		// Token: 0x06011E2B RID: 73259 RVA: 0x0067655C File Offset: 0x0067475C
		public override string ToString()
		{
			if (this.Class941_0 != null)
			{
				return this.Class941_0.Sequence.ToString();
			}
			return "Empty";
		}

		// Token: 0x06011E2C RID: 73260 RVA: 0x0023A4CD File Offset: 0x002386CD
		public void Init(Class941 packet)
		{
			this.Class941_0 = packet;
			this.Bool_0 = false;
		}

		// Token: 0x06011E2D RID: 73261 RVA: 0x0067658C File Offset: 0x0067478C
		public void TrySend(long currentTime, GClass1477 peer, out bool hasPacket)
		{
			if (this.Class941_0 == null)
			{
				hasPacket = false;
				return;
			}
			hasPacket = true;
			if (this.Bool_0)
			{
				double num = peer.Double_0 * 10000.0;
				if ((double)(currentTime - this.Long_0) < num)
				{
					return;
				}
			}
			this.Long_0 = currentTime;
			this.Bool_0 = true;
			peer.method_16(this.Class941_0);
		}

		// Token: 0x06011E2E RID: 73262 RVA: 0x0023A4DD File Offset: 0x002386DD
		public bool Clear(GClass1477 peer)
		{
			if (this.Class941_0 != null)
			{
				peer.method_17(this.Class941_0);
				this.Class941_0 = null;
				return true;
			}
			return false;
		}

		// Token: 0x0400E6F4 RID: 59124
		[NonSerialized]
		public Class941 Class941_0;

		// Token: 0x0400E6F5 RID: 59125
		[NonSerialized]
		public long Long_0;

		// Token: 0x0400E6F6 RID: 59126
		[NonSerialized]
		public bool Bool_0;
	}
}
