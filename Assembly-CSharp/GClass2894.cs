using System;

// Token: 0x02001756 RID: 5974
public class GClass2894 : GClass2893<GClass2900>
{
	// Token: 0x0600BBEB RID: 48107 RVA: 0x001F46D6 File Offset: 0x001F28D6
	public GClass2894(int capacity) : base(capacity)
	{
	}

	// Token: 0x0600BBEC RID: 48108 RVA: 0x001F46DF File Offset: 0x001F28DF
	public override void WriteFields(EFTWriterClass writer)
	{
		base.WriteFields(writer);
		writer.WriteFloat(this.WorldTime);
	}

	// Token: 0x0600BBED RID: 48109 RVA: 0x001F46F4 File Offset: 0x001F28F4
	public override void ReadFields(EFTReaderClass reader)
	{
		base.ReadFields(reader);
		this.WorldTime = reader.ReadFloat();
	}

	// Token: 0x0600BBEE RID: 48110 RVA: 0x001F4709 File Offset: 0x001F2909
	public override GClass2900 CreateInstanceValue()
	{
		return GClass2901.GetInstance();
	}

	// Token: 0x04009639 RID: 38457
	public float WorldTime;
}
