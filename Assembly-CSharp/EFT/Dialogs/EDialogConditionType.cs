using System;
using Newtonsoft.Json;

namespace EFT.Dialogs
{
	// Token: 0x02001C52 RID: 7250
	[JsonConverter(typeof(GClass1866<EDialogConditionType>))]
	public enum EDialogConditionType
	{
		// Token: 0x0400A797 RID: 42903
		[GAttribute24("VariableValue")]
		VariableValue,
		// Token: 0x0400A798 RID: 42904
		[GAttribute24("QuestStatus")]
		QuestStatus,
		// Token: 0x0400A799 RID: 42905
		[GAttribute24("TraderReputation")]
		TraderReputation,
		// Token: 0x0400A79A RID: 42906
		[GAttribute24("QuestConditionStatus")]
		QuestConditionStatus,
		// Token: 0x0400A79B RID: 42907
		[GAttribute24("HasNewQuests")]
		HasNewQuests,
		// Token: 0x0400A79C RID: 42908
		[GAttribute24("MainLogicalGroup")]
		MainLogicalGroup,
		// Token: 0x0400A79D RID: 42909
		[GAttribute24("LogicalSubGroup")]
		LogicalSubGroup,
		// Token: 0x0400A79E RID: 42910
		[GAttribute24("HasItemForHandover")]
		HasItemForHandover,
		// Token: 0x0400A79F RID: 42911
		[GAttribute24("ServiceAvailable")]
		ServiceAvailable,
		// Token: 0x0400A7A0 RID: 42912
		[GAttribute24("CurrentTrader")]
		CurrentTrader
	}
}
