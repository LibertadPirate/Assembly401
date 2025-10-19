using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C29 RID: 7209
[JsonConverter(typeof(GClass3602))]
public abstract class GClass3606
{
	// Token: 0x170025A8 RID: 9640
	// (get) Token: 0x0600DA99 RID: 55961 RVA: 0x00208AD9 File Offset: 0x00206CD9
	// (set) Token: 0x0600DA9A RID: 55962 RVA: 0x00208AE1 File Offset: 0x00206CE1
	[JsonProperty("id")]
	public MongoID Id { get; set; }

	// Token: 0x170025A9 RID: 9641
	// (get) Token: 0x0600DA9B RID: 55963
	public abstract GClass3606.EConditionType Type { get; }

	// Token: 0x0600DA9C RID: 55964
	public abstract GClass3651 ToDialogCondition();

	// Token: 0x0600DA9D RID: 55965 RVA: 0x00208AEA File Offset: 0x00206CEA
	public GClass3606()
	{
	}

	// Token: 0x0400A734 RID: 42804
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x020032ED RID: 13037
	[JsonConverter(typeof(GClass1866<GClass3606.EConditionType>))]
	public enum EConditionType
	{
		// Token: 0x040110B1 RID: 69809
		[GAttribute24("VariableValue")]
		VariableValue,
		// Token: 0x040110B2 RID: 69810
		[GAttribute24("QuestStatus")]
		QuestStatus,
		// Token: 0x040110B3 RID: 69811
		[GAttribute24("QuestConditionStatus")]
		QuestConditionStatus,
		// Token: 0x040110B4 RID: 69812
		[GAttribute24("TraderReputation")]
		TraderReputation,
		// Token: 0x040110B5 RID: 69813
		[GAttribute24("HasNewQuests")]
		HasNewQuests,
		// Token: 0x040110B6 RID: 69814
		[GAttribute24("ServiceAvailable")]
		ServiceAvailable,
		// Token: 0x040110B7 RID: 69815
		[GAttribute24("CurrentTrader")]
		CurrentTrader
	}
}
