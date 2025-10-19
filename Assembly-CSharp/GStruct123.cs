using System;

// Token: 0x02000CAC RID: 3244
public struct GStruct123
{
	// Token: 0x060064B9 RID: 25785 RVA: 0x001BB281 File Offset: 0x001B9481
	public GStruct123(short x, short y, short z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	// Token: 0x060064BA RID: 25786 RVA: 0x001BB298 File Offset: 0x001B9498
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteShort(this.x);
		writer.WriteShort(this.y);
		writer.WriteShort(this.z);
	}

	// Token: 0x060064BB RID: 25787 RVA: 0x001BB2BE File Offset: 0x001B94BE
	public void Deserialize(EFTReaderClass reader)
	{
		this.x = reader.ReadShort();
		this.y = reader.ReadShort();
		this.z = reader.ReadShort();
	}

	// Token: 0x0400591A RID: 22810
	public short x;

	// Token: 0x0400591B RID: 22811
	public short y;

	// Token: 0x0400591C RID: 22812
	public short z;
}
