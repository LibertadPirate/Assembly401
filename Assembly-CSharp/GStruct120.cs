using System;

// Token: 0x02000CA9 RID: 3241
public struct GStruct120
{
	// Token: 0x060064B0 RID: 25776 RVA: 0x001BB196 File Offset: 0x001B9396
	public GStruct120(byte x, byte y)
	{
		this.x = x;
		this.y = y;
	}

	// Token: 0x060064B1 RID: 25777 RVA: 0x001BB1A6 File Offset: 0x001B93A6
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte(this.x);
		writer.WriteByte(this.y);
	}

	// Token: 0x060064B2 RID: 25778 RVA: 0x001BB1C0 File Offset: 0x001B93C0
	public void Deserialize(EFTReaderClass reader)
	{
		this.x = reader.ReadByte();
		this.y = reader.ReadByte();
	}

	// Token: 0x04005913 RID: 22803
	public byte x;

	// Token: 0x04005914 RID: 22804
	public byte y;
}
