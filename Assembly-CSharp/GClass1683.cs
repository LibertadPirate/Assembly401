using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F37 RID: 3895
public class GClass1683 : GInterface382
{
	// Token: 0x17001191 RID: 4497
	// (get) Token: 0x060079F6 RID: 31222 RVA: 0x001C984D File Offset: 0x001C7A4D
	// (set) Token: 0x060079F7 RID: 31223 RVA: 0x001C9855 File Offset: 0x001C7A55
	public string PlayerProfileID { get; set; }

	// Token: 0x17001192 RID: 4498
	// (get) Token: 0x060079F8 RID: 31224 RVA: 0x001C985E File Offset: 0x001C7A5E
	// (set) Token: 0x060079F9 RID: 31225 RVA: 0x001C9866 File Offset: 0x001C7A66
	public string StatisticsType { get; set; }

	// Token: 0x17001193 RID: 4499
	// (get) Token: 0x060079FA RID: 31226 RVA: 0x001C986F File Offset: 0x001C7A6F
	// (set) Token: 0x060079FB RID: 31227 RVA: 0x001C9877 File Offset: 0x001C7A77
	public int ValueToSet { get; set; }

	// Token: 0x060079FC RID: 31228 RVA: 0x001C9880 File Offset: 0x001C7A80
	public GClass1683()
	{
	}

	// Token: 0x060079FD RID: 31229 RVA: 0x001C9888 File Offset: 0x001C7A88
	public GClass1683(string playerProfileID, string statisticsType, int valueToSet)
	{
		this.PlayerProfileID = playerProfileID;
		this.StatisticsType = statisticsType;
		this.ValueToSet = valueToSet;
	}

	// Token: 0x060079FE RID: 31230 RVA: 0x001C98A5 File Offset: 0x001C7AA5
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.PlayerProfileID);
		writer.WriteString(this.StatisticsType);
		writer.WriteInt(this.ValueToSet);
	}

	// Token: 0x060079FF RID: 31231 RVA: 0x001C98CB File Offset: 0x001C7ACB
	public void Deserialize(EFTReaderClass reader)
	{
		this.PlayerProfileID = reader.ReadString();
		this.StatisticsType = reader.ReadString();
		this.ValueToSet = reader.ReadInt();
	}

	// Token: 0x040066D6 RID: 26326
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x040066D7 RID: 26327
	[CompilerGenerated]
	[NonSerialized]
	public string String_1;

	// Token: 0x040066D8 RID: 26328
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;
}
