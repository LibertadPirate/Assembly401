using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Dialogs;
using Newtonsoft.Json;

// Token: 0x02001C58 RID: 7256
public class GClass3655 : GClass3651
{
	// Token: 0x0600DBC3 RID: 56259 RVA: 0x00209640 File Offset: 0x00207840
	public GClass3655()
	{
	}

	// Token: 0x0600DBC4 RID: 56260 RVA: 0x00209648 File Offset: 0x00207848
	public GClass3655(string questId, MongoID? conditionId, bool partialHandover)
	{
		this.QuestId = questId;
		this.ConditionId = conditionId;
		this.PartialHandover = partialHandover;
	}

	// Token: 0x17002614 RID: 9748
	// (get) Token: 0x0600DBC5 RID: 56261 RVA: 0x00209665 File Offset: 0x00207865
	// (set) Token: 0x0600DBC6 RID: 56262 RVA: 0x0020966D File Offset: 0x0020786D
	[JsonProperty("questId")]
	public string QuestId { get; set; }

	// Token: 0x17002615 RID: 9749
	// (get) Token: 0x0600DBC7 RID: 56263 RVA: 0x00209676 File Offset: 0x00207876
	// (set) Token: 0x0600DBC8 RID: 56264 RVA: 0x0020967E File Offset: 0x0020787E
	[JsonProperty("conditionId")]
	public MongoID? ConditionId { get; set; }

	// Token: 0x17002616 RID: 9750
	// (get) Token: 0x0600DBC9 RID: 56265 RVA: 0x00209687 File Offset: 0x00207887
	// (set) Token: 0x0600DBCA RID: 56266 RVA: 0x0020968F File Offset: 0x0020788F
	[JsonProperty("partial")]
	public bool PartialHandover { get; set; }

	// Token: 0x17002617 RID: 9751
	// (get) Token: 0x0600DBCB RID: 56267 RVA: 0x00209698 File Offset: 0x00207898
	public override EDialogConditionType Type
	{
		get
		{
			return EDialogConditionType.HasItemForHandover;
		}
	}

	// Token: 0x0600DBCC RID: 56268 RVA: 0x00583220 File Offset: 0x00581420
	public override bool Test(GInterface460 context)
	{
		AbstractQuestControllerClass questController = context.QuestController;
		return questController != null && ((this.QuestId.IsNullOrEmpty() && this.ConditionId == null) || questController.CanHandoverItems(this.QuestId, this.ConditionId.Value, this.PartialHandover));
	}

	// Token: 0x0400A7A3 RID: 42915
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A7A4 RID: 42916
	[CompilerGenerated]
	[NonSerialized]
	public MongoID? Nullable_0;

	// Token: 0x0400A7A5 RID: 42917
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
