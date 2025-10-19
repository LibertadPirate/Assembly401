using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x0200218E RID: 8590
public class GClass4054 : RawQuestClass
{
	// Token: 0x17002C5D RID: 11357
	// (get) Token: 0x06010B18 RID: 68376 RVA: 0x0022D90B File Offset: 0x0022BB0B
	public override string NameLocaleKey
	{
		get
		{
			return "DailyQuestName/" + GClass866<RawQuestClass.EQuestType>.GetName(base.QuestType);
		}
	}

	// Token: 0x17002C5E RID: 11358
	// (get) Token: 0x06010B19 RID: 68377 RVA: 0x0022D922 File Offset: 0x0022BB22
	// (set) Token: 0x06010B1A RID: 68378 RVA: 0x0022D92A File Offset: 0x0022BB2A
	public int ExpirationTime { get; set; }

	// Token: 0x06010B1B RID: 68379 RVA: 0x0022D933 File Offset: 0x0022BB33
	public override QuestClass CreateNewQuest(QuestDataClass statusData, Dictionary<MongoID, TaskConditionCounterClass> conditionCounters, bool fromServer)
	{
		return new GClass3996(this, statusData, conditionCounters, fromServer);
	}

	// Token: 0x0400CCF6 RID: 52470
	[NonSerialized]
	public const string String_8 = "DailyQuestName/";

	// Token: 0x0400CCF7 RID: 52471
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;
}
