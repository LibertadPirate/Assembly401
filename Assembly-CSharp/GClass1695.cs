using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F43 RID: 3907
public class GClass1695 : GInterface382
{
	// Token: 0x170011A7 RID: 4519
	// (get) Token: 0x06007A52 RID: 31314 RVA: 0x001C9D67 File Offset: 0x001C7F67
	// (set) Token: 0x06007A53 RID: 31315 RVA: 0x001C9D6F File Offset: 0x001C7F6F
	public int DisconnectionCode { get; set; }

	// Token: 0x170011A8 RID: 4520
	// (get) Token: 0x06007A54 RID: 31316 RVA: 0x001C9D78 File Offset: 0x001C7F78
	// (set) Token: 0x06007A55 RID: 31317 RVA: 0x001C9D80 File Offset: 0x001C7F80
	public string AdditionalInfo { get; set; }

	// Token: 0x170011A9 RID: 4521
	// (get) Token: 0x06007A56 RID: 31318 RVA: 0x001C9D89 File Offset: 0x001C7F89
	// (set) Token: 0x06007A57 RID: 31319 RVA: 0x001C9D91 File Offset: 0x001C7F91
	public string TechnicalMessage { get; set; }

	// Token: 0x06007A58 RID: 31320 RVA: 0x001C9D9A File Offset: 0x001C7F9A
	public GClass1695()
	{
	}

	// Token: 0x06007A59 RID: 31321 RVA: 0x001C9DA2 File Offset: 0x001C7FA2
	public GClass1695(int disconnectionCode, string additionalInfo, string technicalMessage)
	{
		this.DisconnectionCode = disconnectionCode;
		this.AdditionalInfo = additionalInfo;
		this.TechnicalMessage = technicalMessage;
	}

	// Token: 0x06007A5A RID: 31322 RVA: 0x001C9DBF File Offset: 0x001C7FBF
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.DisconnectionCode);
		writer.WriteString(this.AdditionalInfo);
		writer.WriteString(this.TechnicalMessage);
	}

	// Token: 0x06007A5B RID: 31323 RVA: 0x001C9DE5 File Offset: 0x001C7FE5
	public void Deserialize(EFTReaderClass reader)
	{
		this.DisconnectionCode = reader.ReadInt();
		this.AdditionalInfo = reader.ReadString();
		this.TechnicalMessage = reader.ReadString();
	}

	// Token: 0x040066EC RID: 26348
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x040066ED RID: 26349
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x040066EE RID: 26350
	[CompilerGenerated]
	[NonSerialized]
	public string String_1;
}
