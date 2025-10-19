using System;

// Token: 0x02000CAA RID: 3242
public struct GStruct121
{
	// Token: 0x060064B3 RID: 25779 RVA: 0x001BB1DA File Offset: 0x001B93DA
	public GStruct121(short x, short y)
	{
		this.x = x;
		this.y = y;
	}

	// Token: 0x060064B4 RID: 25780 RVA: 0x001BB1EA File Offset: 0x001B93EA
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteShort(this.x);
		writer.WriteShort(this.y);
	}

	// Token: 0x060064B5 RID: 25781 RVA: 0x001BB204 File Offset: 0x001B9404
	public void Deserialize(EFTReaderClass reader)
	{
		this.x = reader.ReadShort();
		this.y = reader.ReadShort();
	}

	// Token: 0x04005915 RID: 22805
	public short x;

	// Token: 0x04005916 RID: 22806
	public short y;
}
