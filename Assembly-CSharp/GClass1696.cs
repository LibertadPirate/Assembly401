using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F44 RID: 3908
public class GClass1696 : GInterface382
{
	// Token: 0x170011AA RID: 4522
	// (get) Token: 0x06007A5C RID: 31324 RVA: 0x001C9E0B File Offset: 0x001C800B
	// (set) Token: 0x06007A5D RID: 31325 RVA: 0x001C9E13 File Offset: 0x001C8013
	public string Reporter { get; set; }

	// Token: 0x06007A5E RID: 31326 RVA: 0x001C9E1C File Offset: 0x001C801C
	public GClass1696()
	{
	}

	// Token: 0x06007A5F RID: 31327 RVA: 0x001C9E24 File Offset: 0x001C8024
	public GClass1696(string reporter)
	{
		this.Reporter = reporter;
	}

	// Token: 0x06007A60 RID: 31328 RVA: 0x001C9E33 File Offset: 0x001C8033
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.Reporter);
	}

	// Token: 0x06007A61 RID: 31329 RVA: 0x001C9E41 File Offset: 0x001C8041
	public void Deserialize(EFTReaderClass reader)
	{
		this.Reporter = reader.ReadString();
	}

	// Token: 0x040066EF RID: 26351
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
