using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C24 RID: 7204
public class GClass3609 : GClass3606
{
	// Token: 0x17002599 RID: 9625
	// (get) Token: 0x0600DA76 RID: 55926 RVA: 0x00208998 File Offset: 0x00206B98
	// (set) Token: 0x0600DA77 RID: 55927 RVA: 0x002089A0 File Offset: 0x00206BA0
	[JsonProperty("questId")]
	public string QuestId { get; set; }

	// Token: 0x1700259A RID: 9626
	// (get) Token: 0x0600DA78 RID: 55928 RVA: 0x002089A9 File Offset: 0x00206BA9
	// (set) Token: 0x0600DA79 RID: 55929 RVA: 0x002089B1 File Offset: 0x00206BB1
	[JsonProperty("conditionId")]
	public MongoID ConditionId { get; set; }

	// Token: 0x1700259B RID: 9627
	// (get) Token: 0x0600DA7A RID: 55930 RVA: 0x002089BA File Offset: 0x00206BBA
	// (set) Token: 0x0600DA7B RID: 55931 RVA: 0x002089C2 File Offset: 0x00206BC2
	[JsonProperty("status")]
	public bool IsDone { get; set; }

	// Token: 0x1700259C RID: 9628
	// (get) Token: 0x0600DA7C RID: 55932 RVA: 0x002089CB File Offset: 0x00206BCB
	public override GClass3606.EConditionType Type
	{
		get
		{
			return GClass3606.EConditionType.QuestConditionStatus;
		}
	}

	// Token: 0x0600DA7D RID: 55933 RVA: 0x002089CE File Offset: 0x00206BCE
	public override GClass3651 ToDialogCondition()
	{
		return new GClass3658(this.QuestId, this.ConditionId, this.IsDone);
	}

	// Token: 0x0400A72A RID: 42794
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A72B RID: 42795
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_1;

	// Token: 0x0400A72C RID: 42796
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
