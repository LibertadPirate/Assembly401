using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F38 RID: 3896
public class GClass1684 : GInterface382
{
	// Token: 0x17001194 RID: 4500
	// (get) Token: 0x06007A00 RID: 31232 RVA: 0x001C98F1 File Offset: 0x001C7AF1
	// (set) Token: 0x06007A01 RID: 31233 RVA: 0x001C98F9 File Offset: 0x001C7AF9
	public string PlayerProfileID { get; set; }

	// Token: 0x06007A02 RID: 31234 RVA: 0x001C9902 File Offset: 0x001C7B02
	public GClass1684()
	{
	}

	// Token: 0x06007A03 RID: 31235 RVA: 0x001C990A File Offset: 0x001C7B0A
	public GClass1684(string playerProfileID)
	{
		this.PlayerProfileID = playerProfileID;
	}

	// Token: 0x06007A04 RID: 31236 RVA: 0x001C9919 File Offset: 0x001C7B19
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.PlayerProfileID);
	}

	// Token: 0x06007A05 RID: 31237 RVA: 0x001C9927 File Offset: 0x001C7B27
	public void Deserialize(EFTReaderClass reader)
	{
		this.PlayerProfileID = reader.ReadString();
	}

	// Token: 0x040066D9 RID: 26329
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
