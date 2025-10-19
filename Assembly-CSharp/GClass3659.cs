using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Dialogs;
using EFT.Quests;
using Newtonsoft.Json;

// Token: 0x02001C5C RID: 7260
public class GClass3659 : GClass3651
{
	// Token: 0x0600DBE7 RID: 56295 RVA: 0x002097A2 File Offset: 0x002079A2
	public GClass3659(string questId, IReadOnlyList<EQuestStatus> statuses)
	{
		this.QuestId = questId;
		this.Statuses = statuses;
	}

	// Token: 0x0600DBE8 RID: 56296 RVA: 0x002097B8 File Offset: 0x002079B8
	public GClass3659()
	{
	}

	// Token: 0x17002621 RID: 9761
	// (get) Token: 0x0600DBE9 RID: 56297 RVA: 0x002097C0 File Offset: 0x002079C0
	// (set) Token: 0x0600DBEA RID: 56298 RVA: 0x002097C8 File Offset: 0x002079C8
	[JsonProperty("QuestId")]
	public string QuestId { get; set; }

	// Token: 0x17002622 RID: 9762
	// (get) Token: 0x0600DBEB RID: 56299 RVA: 0x002097D1 File Offset: 0x002079D1
	// (set) Token: 0x0600DBEC RID: 56300 RVA: 0x002097D9 File Offset: 0x002079D9
	[JsonProperty("Status")]
	public IReadOnlyList<EQuestStatus> Statuses { get; set; }

	// Token: 0x17002623 RID: 9763
	// (get) Token: 0x0600DBED RID: 56301 RVA: 0x002097E2 File Offset: 0x002079E2
	public override EDialogConditionType Type
	{
		get
		{
			return EDialogConditionType.QuestStatus;
		}
	}

	// Token: 0x0600DBEE RID: 56302 RVA: 0x00583440 File Offset: 0x00581640
	public override bool Test(GInterface460 context)
	{
		if (((context != null) ? context.QuestsData : null) == null)
		{
			return false;
		}
		QuestDataClass questDataClass = context.QuestsData.FirstOrDefault(new Func<QuestDataClass, bool>(this.method_0));
		return questDataClass != null && this.Statuses.Contains(questDataClass.Status);
	}

	// Token: 0x0600DBEF RID: 56303 RVA: 0x002097E5 File Offset: 0x002079E5
	public override string ToString()
	{
		return "QuestId: " + this.QuestId + ", \nStatuses: " + string.Join<EQuestStatus>(",", this.Statuses);
	}

	// Token: 0x0600DBF0 RID: 56304 RVA: 0x0020980C File Offset: 0x00207A0C
	[CompilerGenerated]
	public bool method_0(QuestDataClass q)
	{
		return q.Id == this.QuestId;
	}

	// Token: 0x0400A7AC RID: 42924
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A7AD RID: 42925
	[CompilerGenerated]
	[NonSerialized]
	public IReadOnlyList<EQuestStatus> IreadOnlyList_0;
}
