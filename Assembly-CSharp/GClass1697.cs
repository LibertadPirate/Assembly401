using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F45 RID: 3909
public class GClass1697 : GInterface382
{
	// Token: 0x170011AB RID: 4523
	// (get) Token: 0x06007A62 RID: 31330 RVA: 0x001C9E4F File Offset: 0x001C804F
	// (set) Token: 0x06007A63 RID: 31331 RVA: 0x001C9E57 File Offset: 0x001C8057
	public bool CanSendAirdrop { get; set; }

	// Token: 0x06007A64 RID: 31332 RVA: 0x001C9E60 File Offset: 0x001C8060
	public GClass1697()
	{
	}

	// Token: 0x06007A65 RID: 31333 RVA: 0x001C9E68 File Offset: 0x001C8068
	public GClass1697(bool canSendAirdrop)
	{
		this.CanSendAirdrop = canSendAirdrop;
	}

	// Token: 0x06007A66 RID: 31334 RVA: 0x001C9E77 File Offset: 0x001C8077
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.CanSendAirdrop);
	}

	// Token: 0x06007A67 RID: 31335 RVA: 0x001C9E85 File Offset: 0x001C8085
	public void Deserialize(EFTReaderClass reader)
	{
		this.CanSendAirdrop = reader.ReadBool();
	}

	// Token: 0x040066F0 RID: 26352
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
