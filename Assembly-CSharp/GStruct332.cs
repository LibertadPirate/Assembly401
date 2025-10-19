using System;

// Token: 0x02001775 RID: 6005
public struct GStruct332 : GInterface382
{
	// Token: 0x0600BCA9 RID: 48297 RVA: 0x001F4FC1 File Offset: 0x001F31C1
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteFloat(this.Framerate);
		writer.WriteFloat(this.FixedFramerate);
	}

	// Token: 0x0600BCAA RID: 48298 RVA: 0x001F4FDB File Offset: 0x001F31DB
	public void Deserialize(EFTReaderClass reader)
	{
		this.Framerate = reader.ReadFloat();
		this.FixedFramerate = reader.ReadFloat();
	}

	// Token: 0x040096B7 RID: 38583
	public float Framerate;

	// Token: 0x040096B8 RID: 38584
	public float FixedFramerate;
}
