using System;

// Token: 0x02000E10 RID: 3600
public class GClass1483 : GClass1482
{
	// Token: 0x06006F3E RID: 28478 RVA: 0x001C22AD File Offset: 0x001C04AD
	public GClass1483(GClass1476 manager, Class939 evt)
	{
		this.Gclass1476_0 = manager;
		this.Class939_0 = evt;
	}

	// Token: 0x06006F3F RID: 28479 RVA: 0x001C22C3 File Offset: 0x001C04C3
	public void method_0(Class941 packet, int headerSize)
	{
		if (packet == null)
		{
			return;
		}
		this.Class941_0 = packet;
		base.SetSource(packet.RawData, headerSize, packet.Size);
	}

	// Token: 0x06006F40 RID: 28480 RVA: 0x001C22E3 File Offset: 0x001C04E3
	public void method_1()
	{
		base.Clear();
		if (this.Class941_0 != null)
		{
			this.Gclass1476_0.Class944_0.Recycle(this.Class941_0);
		}
		this.Class941_0 = null;
		this.Gclass1476_0.method_13(this.Class939_0);
	}

	// Token: 0x06006F41 RID: 28481 RVA: 0x001C2321 File Offset: 0x001C0521
	public void Recycle()
	{
		if (this.Gclass1476_0.AutoRecycle)
		{
			throw new Exception("Recycle called with AutoRecycle enabled");
		}
		this.method_1();
	}

	// Token: 0x0400612A RID: 24874
	[NonSerialized]
	public Class941 Class941_0;

	// Token: 0x0400612B RID: 24875
	[NonSerialized]
	public GClass1476 Gclass1476_0;

	// Token: 0x0400612C RID: 24876
	[NonSerialized]
	public Class939 Class939_0;
}
