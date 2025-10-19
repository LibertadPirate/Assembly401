using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

// Token: 0x0200218D RID: 8589
public class DailyQuestClass
{
	// Token: 0x17002C5C RID: 11356
	// (get) Token: 0x06010B15 RID: 68373 RVA: 0x0022D8F4 File Offset: 0x0022BAF4
	public int UpdateTime
	{
		get
		{
			return this.ExpirationTime + this.UnavailableTime;
		}
	}

	// Token: 0x06010B16 RID: 68374 RVA: 0x006389C0 File Offset: 0x00636BC0
	[OnDeserialized]
	public void method_0(StreamingContext context)
	{
		GClass4054[] quests = this.Quests;
		for (int i = 0; i < quests.Length; i++)
		{
			quests[i].ExpirationTime = this.ExpirationTime;
		}
	}

	// Token: 0x0400CCED RID: 52461
	[JsonProperty("id")]
	public readonly string Id;

	// Token: 0x0400CCEE RID: 52462
	[JsonProperty("name")]
	public readonly string Name;

	// Token: 0x0400CCEF RID: 52463
	[JsonProperty("unavailableTime", DefaultValueHandling = DefaultValueHandling.Ignore)]
	public readonly int UnavailableTime;

	// Token: 0x0400CCF0 RID: 52464
	[JsonProperty("endTime")]
	public readonly int ExpirationTime;

	// Token: 0x0400CCF1 RID: 52465
	[JsonProperty("activeQuests")]
	public GClass4054[] Quests;

	// Token: 0x0400CCF2 RID: 52466
	[JsonProperty("changeRequirement")]
	public Dictionary<string, GStruct459> QuestChangeRequirement;

	// Token: 0x0400CCF3 RID: 52467
	[JsonProperty("inactiveQuests", DefaultValueHandling = DefaultValueHandling.Ignore)]
	public GClass4054[] InactiveQuests;

	// Token: 0x0400CCF4 RID: 52468
	[JsonProperty("freeChanges")]
	public int MaxFreeChanges;

	// Token: 0x0400CCF5 RID: 52469
	[JsonProperty("freeChangesAvailable")]
	public int CurrentFreeChanges;
}
