using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F3A RID: 3898
public class GClass1686 : GInterface382
{
	// Token: 0x17001197 RID: 4503
	// (get) Token: 0x06007A0E RID: 31246 RVA: 0x001C99A9 File Offset: 0x001C7BA9
	// (set) Token: 0x06007A0F RID: 31247 RVA: 0x001C99B1 File Offset: 0x001C7BB1
	public string Id { get; set; }

	// Token: 0x06007A10 RID: 31248 RVA: 0x001C99BA File Offset: 0x001C7BBA
	public GClass1686()
	{
	}

	// Token: 0x06007A11 RID: 31249 RVA: 0x001C99C2 File Offset: 0x001C7BC2
	public GClass1686(string id)
	{
		this.Id = id;
	}

	// Token: 0x06007A12 RID: 31250 RVA: 0x001C99D1 File Offset: 0x001C7BD1
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.Id);
	}

	// Token: 0x06007A13 RID: 31251 RVA: 0x001C99DF File Offset: 0x001C7BDF
	public void Deserialize(EFTReaderClass reader)
	{
		this.Id = reader.ReadString();
	}

	// Token: 0x040066DC RID: 26332
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
