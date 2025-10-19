using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C42 RID: 7234
public class GClass3638 : GClass3637
{
	// Token: 0x0600DB5D RID: 56157 RVA: 0x002091FE File Offset: 0x002073FE
	public GClass3638()
	{
	}

	// Token: 0x0600DB5E RID: 56158 RVA: 0x00209206 File Offset: 0x00207406
	public GClass3638(string questId, MongoID? conditionId, bool partialHandover)
	{
		base.Notify = false;
		base.QuestId = questId;
		base.ConditionId = conditionId;
		this.PartialHandover = partialHandover;
	}

	// Token: 0x170025EA RID: 9706
	// (get) Token: 0x0600DB5F RID: 56159 RVA: 0x0020922A File Offset: 0x0020742A
	public override GClass3629.EActionType Type
	{
		get
		{
			return GClass3629.EActionType.HandoverItem;
		}
	}

	// Token: 0x170025EB RID: 9707
	// (get) Token: 0x0600DB60 RID: 56160 RVA: 0x0020922E File Offset: 0x0020742E
	// (set) Token: 0x0600DB61 RID: 56161 RVA: 0x00209236 File Offset: 0x00207436
	[JsonProperty("partialHandover")]
	public bool PartialHandover { get; set; }

	// Token: 0x0600DB62 RID: 56162 RVA: 0x00582FC8 File Offset: 0x005811C8
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"QuestId: ",
			base.QuestId,
			", ",
			string.Format("{0}: {1}, ", "ConditionId", base.ConditionId),
			string.Format("{0}: {1}, ", "Notify", base.Notify),
			string.Format("{0}: {1}", "PartialHandover", this.PartialHandover)
		});
	}

	// Token: 0x0400A784 RID: 42884
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;
}
