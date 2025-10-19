using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F40 RID: 3904
public class GClass1692 : GInterface382
{
	// Token: 0x170011A4 RID: 4516
	// (get) Token: 0x06007A40 RID: 31296 RVA: 0x001C9C92 File Offset: 0x001C7E92
	// (set) Token: 0x06007A41 RID: 31297 RVA: 0x001C9C9A File Offset: 0x001C7E9A
	public long Time { get; set; }

	// Token: 0x06007A42 RID: 31298 RVA: 0x001C9CA3 File Offset: 0x001C7EA3
	public GClass1692()
	{
	}

	// Token: 0x06007A43 RID: 31299 RVA: 0x001C9CAB File Offset: 0x001C7EAB
	public GClass1692(long time)
	{
		this.Time = time;
	}

	// Token: 0x06007A44 RID: 31300 RVA: 0x001C9CBA File Offset: 0x001C7EBA
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteLong(this.Time);
	}

	// Token: 0x06007A45 RID: 31301 RVA: 0x001C9CC8 File Offset: 0x001C7EC8
	public void Deserialize(EFTReaderClass reader)
	{
		this.Time = reader.ReadLong();
	}

	// Token: 0x040066E9 RID: 26345
	[CompilerGenerated]
	[NonSerialized]
	public long Long_0;
}
