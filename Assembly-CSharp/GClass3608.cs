using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Newtonsoft.Json;

// Token: 0x02001C23 RID: 7203
public class GClass3608 : GClass3606
{
	// Token: 0x17002596 RID: 9622
	// (get) Token: 0x0600DA6F RID: 55919 RVA: 0x00208958 File Offset: 0x00206B58
	// (set) Token: 0x0600DA70 RID: 55920 RVA: 0x00208960 File Offset: 0x00206B60
	[JsonProperty("questId")]
	public string QuestId { get; set; }

	// Token: 0x17002597 RID: 9623
	// (get) Token: 0x0600DA71 RID: 55921 RVA: 0x00208969 File Offset: 0x00206B69
	// (set) Token: 0x0600DA72 RID: 55922 RVA: 0x00208971 File Offset: 0x00206B71
	[JsonProperty("status")]
	public IReadOnlyList<EQuestStatus> Status { get; set; }

	// Token: 0x17002598 RID: 9624
	// (get) Token: 0x0600DA73 RID: 55923 RVA: 0x0020897A File Offset: 0x00206B7A
	public override GClass3606.EConditionType Type
	{
		get
		{
			return GClass3606.EConditionType.QuestStatus;
		}
	}

	// Token: 0x0600DA74 RID: 55924 RVA: 0x0020897D File Offset: 0x00206B7D
	public override GClass3651 ToDialogCondition()
	{
		return new GClass3659(this.QuestId, this.Status);
	}

	// Token: 0x0400A728 RID: 42792
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A729 RID: 42793
	[CompilerGenerated]
	[NonSerialized]
	public IReadOnlyList<EQuestStatus> IreadOnlyList_0;
}
