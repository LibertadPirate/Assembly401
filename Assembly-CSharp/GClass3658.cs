using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Dialogs;
using EFT.Quests;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001C5B RID: 7259
public class GClass3658 : GClass3651
{
	// Token: 0x0600DBDC RID: 56284 RVA: 0x00209747 File Offset: 0x00207947
	public GClass3658(string questId, MongoID conditionId, bool isDone)
	{
		this.QuestId = questId;
		this.ConditionId = conditionId;
		this.IsDone = isDone;
	}

	// Token: 0x0600DBDD RID: 56285 RVA: 0x00209764 File Offset: 0x00207964
	public GClass3658()
	{
	}

	// Token: 0x1700261D RID: 9757
	// (get) Token: 0x0600DBDE RID: 56286 RVA: 0x0020976C File Offset: 0x0020796C
	// (set) Token: 0x0600DBDF RID: 56287 RVA: 0x00209774 File Offset: 0x00207974
	[JsonProperty("QuestId")]
	public string QuestId { get; set; }

	// Token: 0x1700261E RID: 9758
	// (get) Token: 0x0600DBE0 RID: 56288 RVA: 0x0020977D File Offset: 0x0020797D
	// (set) Token: 0x0600DBE1 RID: 56289 RVA: 0x00209785 File Offset: 0x00207985
	[JsonProperty("ConditionId")]
	public MongoID ConditionId { get; set; }

	// Token: 0x1700261F RID: 9759
	// (get) Token: 0x0600DBE2 RID: 56290 RVA: 0x0020978E File Offset: 0x0020798E
	// (set) Token: 0x0600DBE3 RID: 56291 RVA: 0x00209796 File Offset: 0x00207996
	[JsonProperty("Status")]
	public bool IsDone { get; set; }

	// Token: 0x17002620 RID: 9760
	// (get) Token: 0x0600DBE4 RID: 56292 RVA: 0x0020979F File Offset: 0x0020799F
	public override EDialogConditionType Type
	{
		get
		{
			return EDialogConditionType.QuestConditionStatus;
		}
	}

	// Token: 0x0600DBE5 RID: 56293 RVA: 0x00583334 File Offset: 0x00581534
	public override bool Test(GInterface460 context)
	{
		if (context.TaskConditionCounters == null)
		{
			Debug.LogError(string.Format("QuestConditionStatus: TaskConditionCounters is null. QuestId: {0}, ConditionId: {1}.", this.QuestId, this.ConditionId));
			return false;
		}
		QuestClass conditional = context.QuestController.Quests.GetConditional(this.QuestId);
		if (conditional == null)
		{
			return false;
		}
		if (conditional.CompletedConditions.Contains(this.ConditionId))
		{
			return this.IsDone;
		}
		Condition condition = conditional.GetCondition(this.ConditionId);
		return conditional.ProgressCheckers[condition].Test() == this.IsDone;
	}

	// Token: 0x0600DBE6 RID: 56294 RVA: 0x005833C8 File Offset: 0x005815C8
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"QuestId: ",
			this.QuestId,
			", ",
			string.Format("{0}: {1}, \n", "ConditionId", this.ConditionId),
			"IsDone: ",
			string.Join(",", new object[]
			{
				this.IsDone
			})
		});
	}

	// Token: 0x0400A7A9 RID: 42921
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A7AA RID: 42922
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x0400A7AB RID: 42923
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
