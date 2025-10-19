using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C3E RID: 7230
[JsonObject(MemberSerialization.OptIn)]
[JsonConverter(typeof(GClass3648))]
public abstract class GClass3629
{
	// Token: 0x170025E2 RID: 9698
	// (get) Token: 0x0600DB4C RID: 56140 RVA: 0x00209148 File Offset: 0x00207348
	// (set) Token: 0x0600DB4D RID: 56141 RVA: 0x00209150 File Offset: 0x00207350
	[JsonProperty("id")]
	public MongoID Id { get; set; } = MongoID.Generate(false);

	// Token: 0x170025E3 RID: 9699
	// (get) Token: 0x0600DB4E RID: 56142 RVA: 0x00209159 File Offset: 0x00207359
	public virtual bool Queued { get; } = 1;

	// Token: 0x170025E4 RID: 9700
	// (get) Token: 0x0600DB4F RID: 56143
	[JsonProperty("type")]
	public abstract GClass3629.EActionType Type { get; }

	// Token: 0x0600DB50 RID: 56144 RVA: 0x00209161 File Offset: 0x00207361
	public GClass3629()
	{
	}

	// Token: 0x0400A781 RID: 42881
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x0400A782 RID: 42882
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02003305 RID: 13061
	[JsonConverter(typeof(GClass1866<GClass3629.EActionType>))]
	public enum EActionType
	{
		// Token: 0x04011112 RID: 69906
		[GAttribute24("SetVariable")]
		SetVariable,
		// Token: 0x04011113 RID: 69907
		[GAttribute24("DiaryNote")]
		DiaryNote,
		// Token: 0x04011114 RID: 69908
		[GAttribute24("SwitchDialog")]
		SwitchDialog,
		// Token: 0x04011115 RID: 69909
		[GAttribute24("QuitAction")]
		QuitAction,
		// Token: 0x04011116 RID: 69910
		[GAttribute24("TradingScreenAction")]
		TradingScreenAction,
		// Token: 0x04011117 RID: 69911
		[GAttribute24("QuestsScreenAction")]
		QuestsScreenAction,
		// Token: 0x04011118 RID: 69912
		[GAttribute24("SwitchQuestDialog")]
		EmbedQuestDialog,
		// Token: 0x04011119 RID: 69913
		[GAttribute24("SelectQuest")]
		SelectQuest,
		// Token: 0x0401111A RID: 69914
		[GAttribute24("AcceptQuest")]
		AcceptQuest,
		// Token: 0x0401111B RID: 69915
		[GAttribute24("HandoverItem")]
		HandoverItem,
		// Token: 0x0401111C RID: 69916
		[GAttribute24("FinishQuest")]
		FinishQuest,
		// Token: 0x0401111D RID: 69917
		[GAttribute24("PlayerReward")]
		PlayerReward,
		// Token: 0x0401111E RID: 69918
		[GAttribute24("SelectSubService")]
		SelectSubService,
		// Token: 0x0401111F RID: 69919
		[GAttribute24("PurchaseService")]
		PurchaseService
	}
}
