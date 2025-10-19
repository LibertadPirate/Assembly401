using System;

// Token: 0x02000F53 RID: 3923
public class GClass1705 : GInterface382
{
	// Token: 0x06007AEB RID: 31467 RVA: 0x001CA48C File Offset: 0x001C868C
	public void Deserialize(EFTReaderClass reader)
	{
		this.errorCode = (int)reader.ReadUShort();
	}

	// Token: 0x06007AEC RID: 31468 RVA: 0x001CA49A File Offset: 0x001C869A
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteUShort((ushort)this.errorCode);
	}

	// Token: 0x0400673E RID: 26430
	public int errorCode;
}
