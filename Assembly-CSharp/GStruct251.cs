using System;

// Token: 0x02001108 RID: 4360
public struct GStruct251
{
	// Token: 0x0600874F RID: 34639 RVA: 0x0048F88C File Offset: 0x0048DA8C
	public void Serialize(GInterface131 writer)
	{
		writer.Write((byte)this.Tag);
		GStruct251.ETag tag = this.Tag;
		if (tag == GStruct251.ETag.Command)
		{
			this.CommandPacket.Serialize(writer);
			return;
		}
		if (tag != GStruct251.ETag.Status)
		{
			throw new ArgumentOutOfRangeException();
		}
		writer.Serialize(ref this.StatusPacket);
	}

	// Token: 0x06008750 RID: 34640 RVA: 0x0048F8D4 File Offset: 0x0048DAD4
	public void Deserialize(IDataReader reader)
	{
		this.Tag = (GStruct251.ETag)reader.ReadByte();
		GStruct251.ETag tag = this.Tag;
		if (tag == GStruct251.ETag.Command)
		{
			this.CommandPacket.Deserialize(reader);
			return;
		}
		if (tag != GStruct251.ETag.Status)
		{
			throw new ArgumentOutOfRangeException();
		}
		reader.Serialize(ref this.StatusPacket);
	}

	// Token: 0x0400711B RID: 28955
	public GStruct251.ETag Tag;

	// Token: 0x0400711C RID: 28956
	public GStruct252 CommandPacket;

	// Token: 0x0400711D RID: 28957
	public GStruct378 StatusPacket;

	// Token: 0x020029FB RID: 10747
	public enum ETag
	{
		// Token: 0x0400EF54 RID: 61268
		Command = 1,
		// Token: 0x0400EF55 RID: 61269
		Status
	}
}
