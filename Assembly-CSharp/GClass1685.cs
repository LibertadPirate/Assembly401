using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F39 RID: 3897
public class GClass1685 : GInterface382
{
	// Token: 0x17001195 RID: 4501
	// (get) Token: 0x06007A06 RID: 31238 RVA: 0x001C9935 File Offset: 0x001C7B35
	// (set) Token: 0x06007A07 RID: 31239 RVA: 0x001C993D File Offset: 0x001C7B3D
	public string PlayerProfileID { get; set; }

	// Token: 0x17001196 RID: 4502
	// (get) Token: 0x06007A08 RID: 31240 RVA: 0x001C9946 File Offset: 0x001C7B46
	// (set) Token: 0x06007A09 RID: 31241 RVA: 0x001C994E File Offset: 0x001C7B4E
	public string TraderId { get; set; }

	// Token: 0x06007A0A RID: 31242 RVA: 0x001C9957 File Offset: 0x001C7B57
	public GClass1685()
	{
	}

	// Token: 0x06007A0B RID: 31243 RVA: 0x001C995F File Offset: 0x001C7B5F
	public GClass1685(string playerProfileID, string traderId)
	{
		this.PlayerProfileID = playerProfileID;
		this.TraderId = traderId;
	}

	// Token: 0x06007A0C RID: 31244 RVA: 0x001C9975 File Offset: 0x001C7B75
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.PlayerProfileID);
		writer.WriteString(this.TraderId);
	}

	// Token: 0x06007A0D RID: 31245 RVA: 0x001C998F File Offset: 0x001C7B8F
	public void Deserialize(EFTReaderClass reader)
	{
		this.PlayerProfileID = reader.ReadString();
		this.TraderId = reader.ReadString();
	}

	// Token: 0x040066DA RID: 26330
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x040066DB RID: 26331
	[CompilerGenerated]
	[NonSerialized]
	public string String_1;
}
