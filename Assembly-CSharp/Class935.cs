using System;
using System.Collections.Generic;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E22 RID: 3618
public class Class935 : Class933
{
	// Token: 0x06007014 RID: 28692 RVA: 0x001C2CBE File Offset: 0x001C0EBE
	public Class935(GClass1477 peer, bool reliable, byte id) : base(peer)
	{
		this.Byte_0 = id;
		this.Bool_0 = reliable;
		if (this.Bool_0)
		{
			this.Class941_1 = new Class941(PacketProperty.Ack, 0)
			{
				ChannelId = id
			};
		}
	}

	// Token: 0x06007015 RID: 28693 RVA: 0x00449AC8 File Offset: 0x00447CC8
	public override bool vmethod_0()
	{
		if (this.Bool_0 && this.Queue_0.Count == 0)
		{
			long ticks = DateTime.UtcNow.Ticks;
			if ((double)(ticks - this.Long_0) >= this.Gclass1477_0.Double_0 * 10000.0)
			{
				Class941 class941_ = this.Class941_0;
				if (class941_ != null)
				{
					this.Long_0 = ticks;
					this.Gclass1477_0.method_16(class941_);
				}
			}
		}
		else
		{
			Queue<Class941> queue_ = this.Queue_0;
			lock (queue_)
			{
				while (this.Queue_0.Count > 0)
				{
					Class941 @class = this.Queue_0.Dequeue();
					this.Int_1 = (this.Int_1 + 1) % 32768;
					@class.Sequence = (ushort)this.Int_1;
					@class.ChannelId = this.Byte_0;
					this.Gclass1477_0.method_16(@class);
					if (this.Bool_0 && this.Queue_0.Count == 0)
					{
						this.Long_0 = DateTime.UtcNow.Ticks;
						this.Class941_0 = @class;
					}
					else
					{
						this.Gclass1477_0.NetManager.Class944_0.Recycle(@class);
					}
				}
			}
		}
		if (this.Bool_0 && this.Bool_1)
		{
			this.Bool_1 = false;
			this.Class941_1.Sequence = this.Ushort_0;
			this.Gclass1477_0.method_16(this.Class941_1);
		}
		return this.Class941_0 != null;
	}

	// Token: 0x06007016 RID: 28694 RVA: 0x00449C5C File Offset: 0x00447E5C
	public override bool ProcessPacket(Class941 packet)
	{
		if (packet.IsFragmented)
		{
			return false;
		}
		if (packet.Property == PacketProperty.Ack)
		{
			if (this.Bool_0 && this.Class941_0 != null && packet.Sequence == this.Class941_0.Sequence)
			{
				this.Class941_0 = null;
			}
			return false;
		}
		int num = GClass1479.smethod_1((int)packet.Sequence, (int)this.Ushort_0);
		bool result = false;
		if (packet.Sequence < 32768 && num > 0)
		{
			if (this.Gclass1477_0.NetManager.EnableStatistics)
			{
				this.Gclass1477_0.Statistics.AddPacketLoss((long)(num - 1));
				this.Gclass1477_0.NetManager.Statistics.AddPacketLoss((long)(num - 1));
			}
			this.Ushort_0 = packet.Sequence;
			this.Gclass1477_0.NetManager.method_22(packet, this.Bool_0 ? DeliveryMethod.ReliableSequenced : DeliveryMethod.Sequenced, 4, this.Gclass1477_0);
			result = true;
		}
		if (this.Bool_0)
		{
			this.Bool_1 = true;
			base.method_0();
		}
		return result;
	}

	// Token: 0x040061F4 RID: 25076
	[NonSerialized]
	public int Int_1;

	// Token: 0x040061F5 RID: 25077
	[NonSerialized]
	public ushort Ushort_0;

	// Token: 0x040061F6 RID: 25078
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040061F7 RID: 25079
	[NonSerialized]
	public Class941 Class941_0;

	// Token: 0x040061F8 RID: 25080
	[NonSerialized]
	public Class941 Class941_1;

	// Token: 0x040061F9 RID: 25081
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040061FA RID: 25082
	[NonSerialized]
	public byte Byte_0;

	// Token: 0x040061FB RID: 25083
	[NonSerialized]
	public long Long_0;
}
