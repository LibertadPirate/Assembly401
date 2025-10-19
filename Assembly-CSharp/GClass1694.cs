using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F42 RID: 3906
public class GClass1694 : GInterface382
{
	// Token: 0x170011A6 RID: 4518
	// (get) Token: 0x06007A4C RID: 31308 RVA: 0x001C9D23 File Offset: 0x001C7F23
	// (set) Token: 0x06007A4D RID: 31309 RVA: 0x001C9D2B File Offset: 0x001C7F2B
	public int SessionSeconds { get; set; }

	// Token: 0x06007A4E RID: 31310 RVA: 0x001C9D34 File Offset: 0x001C7F34
	public GClass1694()
	{
	}

	// Token: 0x06007A4F RID: 31311 RVA: 0x001C9D3C File Offset: 0x001C7F3C
	public GClass1694(int sessionSeconds)
	{
		this.SessionSeconds = sessionSeconds;
	}

	// Token: 0x06007A50 RID: 31312 RVA: 0x001C9D4B File Offset: 0x001C7F4B
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.SessionSeconds);
	}

	// Token: 0x06007A51 RID: 31313 RVA: 0x001C9D59 File Offset: 0x001C7F59
	public void Deserialize(EFTReaderClass reader)
	{
		this.SessionSeconds = reader.ReadInt();
	}

	// Token: 0x040066EB RID: 26347
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;
}
