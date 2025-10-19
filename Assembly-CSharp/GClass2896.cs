using System;

// Token: 0x02001759 RID: 5977
public class GClass2896 : GClass2893<GStruct329>
{
	// Token: 0x0600BBF5 RID: 48117 RVA: 0x001F4753 File Offset: 0x001F2953
	public GClass2896(int capacity) : base(capacity)
	{
	}

	// Token: 0x0600BBF6 RID: 48118 RVA: 0x001F475C File Offset: 0x001F295C
	public override void WriteFields(EFTWriterClass writer)
	{
		base.WriteFields(writer);
		writer.WriteFloat(this.WorldTime);
	}

	// Token: 0x0600BBF7 RID: 48119 RVA: 0x001F4771 File Offset: 0x001F2971
	public override void ReadFields(EFTReaderClass reader)
	{
		base.ReadFields(reader);
		this.WorldTime = reader.ReadFloat();
	}

	// Token: 0x0600BBF8 RID: 48120 RVA: 0x001F4786 File Offset: 0x001F2986
	public override GStruct329 CreateInstanceValue()
	{
		return GStruct329.CreateInstance();
	}

	// Token: 0x0400963D RID: 38461
	public float WorldTime;
}
