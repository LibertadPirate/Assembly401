using System;
using System.Collections.Generic;
using EFT;
using EFT.Quests;
using JetBrains.Annotations;
using Newtonsoft.Json;

// Token: 0x02002184 RID: 8580
[GAttribute29]
public class QuestDataClass
{
	// Token: 0x0400CCA9 RID: 52393
	[JsonProperty("qid")]
	public string Id;

	// Token: 0x0400CCAA RID: 52394
	[JsonProperty("startTime")]
	public int StartTime;

	// Token: 0x0400CCAB RID: 52395
	[JsonProperty("status")]
	public EQuestStatus Status;

	// Token: 0x0400CCAC RID: 52396
	[JsonProperty("statusTimers")]
	public Dictionary<EQuestStatus, double> StatusStartTimestamps = new Dictionary<EQuestStatus, double>();

	// Token: 0x0400CCAD RID: 52397
	[JsonProperty("completedConditions")]
	public HashSet<MongoID> CompletedConditions = new HashSet<MongoID>();

	// Token: 0x0400CCAE RID: 52398
	[JsonProperty("availableAfter")]
	public int AvailableAfter;

	// Token: 0x0400CCAF RID: 52399
	[JsonIgnore]
	[CanBeNull]
	[GAttribute31]
	public RawQuestClass Template;
}
