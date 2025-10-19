using System;

// Token: 0x02000CAB RID: 3243
public struct GStruct122
{
	// Token: 0x060064B6 RID: 25782 RVA: 0x001BB21E File Offset: 0x001B941E
	public GStruct122(byte x, byte y, byte z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	// Token: 0x060064B7 RID: 25783 RVA: 0x001BB235 File Offset: 0x001B9435
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte(this.x);
		writer.WriteByte(this.y);
		writer.WriteByte(this.z);
	}

	// Token: 0x060064B8 RID: 25784 RVA: 0x001BB25B File Offset: 0x001B945B
	public void Deserialize(EFTReaderClass reader)
	{
		this.x = reader.ReadByte();
		this.y = reader.ReadByte();
		this.z = reader.ReadByte();
	}

	// Token: 0x04005917 RID: 22807
	public byte x;

	// Token: 0x04005918 RID: 22808
	public byte y;

	// Token: 0x04005919 RID: 22809
	public byte z;
}
