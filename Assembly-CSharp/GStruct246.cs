using System;
using EFT;

// Token: 0x02001102 RID: 4354
public struct GStruct246
{
	// Token: 0x06008744 RID: 34628 RVA: 0x001D2274 File Offset: 0x001D0474
	public void method_0(GInterface131 writer)
	{
		writer.Write(this.Reload);
		if (this.Reload)
		{
			writer.Serialize(ref this.MagId);
		}
	}

	// Token: 0x06008745 RID: 34629 RVA: 0x001D2296 File Offset: 0x001D0496
	public void method_1(IDataReader reader)
	{
		this.Reload = reader.ReadBool();
		if (this.Reload)
		{
			reader.Serialize(ref this.MagId);
		}
	}

	// Token: 0x06008746 RID: 34630 RVA: 0x001D22B8 File Offset: 0x001D04B8
	public static void DeserializeDiffUsing(IDataReader reader, ref GStruct246 quickReloadMagPacket, GStruct246 quickReloadMag)
	{
		quickReloadMagPacket.method_1(reader);
	}

	// Token: 0x06008747 RID: 34631 RVA: 0x001D22C1 File Offset: 0x001D04C1
	public static void SerializeDiffUsing(GInterface131 writer, GStruct246 quickReloadMagPacket, GStruct246 quickReloadMag)
	{
		quickReloadMagPacket.method_0(writer);
	}

	// Token: 0x06008748 RID: 34632 RVA: 0x001D22CB File Offset: 0x001D04CB
	public override string ToString()
	{
		return string.Format("Reload: {0}, MagId: {1}", this.Reload, this.MagId);
	}

	// Token: 0x04007107 RID: 28935
	public bool Reload;

	// Token: 0x04007108 RID: 28936
	public MongoID MagId;
}
