using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F36 RID: 3894
public class GClass1682 : GInterface382
{
	// Token: 0x1700118F RID: 4495
	// (get) Token: 0x060079EE RID: 31214 RVA: 0x001C97D9 File Offset: 0x001C79D9
	// (set) Token: 0x060079EF RID: 31215 RVA: 0x001C97E1 File Offset: 0x001C79E1
	public string PlayerProfileID { get; set; }

	// Token: 0x17001190 RID: 4496
	// (get) Token: 0x060079F0 RID: 31216 RVA: 0x001C97EA File Offset: 0x001C79EA
	// (set) Token: 0x060079F1 RID: 31217 RVA: 0x001C97F2 File Offset: 0x001C79F2
	public bool IsPaused { get; set; }

	// Token: 0x060079F2 RID: 31218 RVA: 0x001C97FB File Offset: 0x001C79FB
	public GClass1682()
	{
	}

	// Token: 0x060079F3 RID: 31219 RVA: 0x001C9803 File Offset: 0x001C7A03
	public GClass1682(string playerProfileID, bool isPaused)
	{
		this.PlayerProfileID = playerProfileID;
		this.IsPaused = isPaused;
	}

	// Token: 0x060079F4 RID: 31220 RVA: 0x001C9819 File Offset: 0x001C7A19
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.PlayerProfileID);
		writer.WriteBool(this.IsPaused);
	}

	// Token: 0x060079F5 RID: 31221 RVA: 0x001C9833 File Offset: 0x001C7A33
	public void Deserialize(EFTReaderClass reader)
	{
		this.PlayerProfileID = reader.ReadString();
		this.IsPaused = reader.ReadBool();
	}

	// Token: 0x040066D4 RID: 26324
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x040066D5 RID: 26325
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
