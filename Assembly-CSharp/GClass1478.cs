using System;
using System.Threading;

// Token: 0x02000E1E RID: 3614
public class GClass1478
{
	// Token: 0x17000F9E RID: 3998
	// (get) Token: 0x06006FF8 RID: 28664 RVA: 0x001C2BD9 File Offset: 0x001C0DD9
	public long PacketsSent
	{
		get
		{
			return Interlocked.Read(ref this.Long_0);
		}
	}

	// Token: 0x17000F9F RID: 3999
	// (get) Token: 0x06006FF9 RID: 28665 RVA: 0x001C2BE6 File Offset: 0x001C0DE6
	public long PacketsReceived
	{
		get
		{
			return Interlocked.Read(ref this.Long_1);
		}
	}

	// Token: 0x17000FA0 RID: 4000
	// (get) Token: 0x06006FFA RID: 28666 RVA: 0x001C2BF3 File Offset: 0x001C0DF3
	public long BytesSent
	{
		get
		{
			return Interlocked.Read(ref this.Long_2);
		}
	}

	// Token: 0x17000FA1 RID: 4001
	// (get) Token: 0x06006FFB RID: 28667 RVA: 0x001C2C00 File Offset: 0x001C0E00
	public long BytesReceived
	{
		get
		{
			return Interlocked.Read(ref this.Long_3);
		}
	}

	// Token: 0x17000FA2 RID: 4002
	// (get) Token: 0x06006FFC RID: 28668 RVA: 0x001C2C0D File Offset: 0x001C0E0D
	public long PacketLoss
	{
		get
		{
			return Interlocked.Read(ref this.Long_4);
		}
	}

	// Token: 0x17000FA3 RID: 4003
	// (get) Token: 0x06006FFD RID: 28669 RVA: 0x0044903C File Offset: 0x0044723C
	public long PacketLossPercent
	{
		get
		{
			long packetsSent = this.PacketsSent;
			long packetLoss = this.PacketLoss;
			if (packetsSent != 0L)
			{
				return packetLoss * 100L / packetsSent;
			}
			return 0L;
		}
	}

	// Token: 0x06006FFE RID: 28670 RVA: 0x00449074 File Offset: 0x00447274
	public void Reset()
	{
		Interlocked.Exchange(ref this.Long_0, 0L);
		Interlocked.Exchange(ref this.Long_1, 0L);
		Interlocked.Exchange(ref this.Long_2, 0L);
		Interlocked.Exchange(ref this.Long_3, 0L);
		Interlocked.Exchange(ref this.Long_4, 0L);
	}

	// Token: 0x06006FFF RID: 28671 RVA: 0x001C2C1A File Offset: 0x001C0E1A
	public void IncrementPacketsSent()
	{
		Interlocked.Increment(ref this.Long_0);
	}

	// Token: 0x06007000 RID: 28672 RVA: 0x001C2C28 File Offset: 0x001C0E28
	public void IncrementPacketsReceived()
	{
		Interlocked.Increment(ref this.Long_1);
	}

	// Token: 0x06007001 RID: 28673 RVA: 0x001C2C36 File Offset: 0x001C0E36
	public void AddBytesSent(long bytesSent)
	{
		Interlocked.Add(ref this.Long_2, bytesSent);
	}

	// Token: 0x06007002 RID: 28674 RVA: 0x001C2C45 File Offset: 0x001C0E45
	public void AddBytesReceived(long bytesReceived)
	{
		Interlocked.Add(ref this.Long_3, bytesReceived);
	}

	// Token: 0x06007003 RID: 28675 RVA: 0x001C2C54 File Offset: 0x001C0E54
	public void IncrementPacketLoss()
	{
		Interlocked.Increment(ref this.Long_4);
	}

	// Token: 0x06007004 RID: 28676 RVA: 0x001C2C62 File Offset: 0x001C0E62
	public void AddPacketLoss(long packetLoss)
	{
		Interlocked.Add(ref this.Long_4, packetLoss);
	}

	// Token: 0x06007005 RID: 28677 RVA: 0x004490EC File Offset: 0x004472EC
	public override string ToString()
	{
		return string.Format("BytesReceived: {0}\nPacketsReceived: {1}\nBytesSent: {2}\nPacketsSent: {3}\nPacketLoss: {4}\nPacketLossPercent: {5}\n", new object[]
		{
			this.BytesReceived,
			this.PacketsReceived,
			this.BytesSent,
			this.PacketsSent,
			this.PacketLoss,
			this.PacketLossPercent
		});
	}

	// Token: 0x040061DC RID: 25052
	[NonSerialized]
	public long Long_0;

	// Token: 0x040061DD RID: 25053
	[NonSerialized]
	public long Long_1;

	// Token: 0x040061DE RID: 25054
	[NonSerialized]
	public long Long_2;

	// Token: 0x040061DF RID: 25055
	[NonSerialized]
	public long Long_3;

	// Token: 0x040061E0 RID: 25056
	[NonSerialized]
	public long Long_4;
}
