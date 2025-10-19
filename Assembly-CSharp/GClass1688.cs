using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F3C RID: 3900
public class GClass1688 : GInterface382
{
	// Token: 0x1700119B RID: 4507
	// (get) Token: 0x06007A1E RID: 31262 RVA: 0x001C9A91 File Offset: 0x001C7C91
	// (set) Token: 0x06007A1F RID: 31263 RVA: 0x001C9A99 File Offset: 0x001C7C99
	public int Seconds { get; set; }

	// Token: 0x06007A20 RID: 31264 RVA: 0x001C9AA2 File Offset: 0x001C7CA2
	public GClass1688()
	{
	}

	// Token: 0x06007A21 RID: 31265 RVA: 0x001C9AAA File Offset: 0x001C7CAA
	public GClass1688(int seconds)
	{
		this.Seconds = seconds;
	}

	// Token: 0x06007A22 RID: 31266 RVA: 0x001C9AB9 File Offset: 0x001C7CB9
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.Seconds);
	}

	// Token: 0x06007A23 RID: 31267 RVA: 0x001C9AC7 File Offset: 0x001C7CC7
	public void Deserialize(EFTReaderClass reader)
	{
		this.Seconds = reader.ReadInt();
	}

	// Token: 0x040066E0 RID: 26336
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;
}
