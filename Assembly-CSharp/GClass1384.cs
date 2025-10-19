using System;
using Newtonsoft.Json;

// Token: 0x02000D2E RID: 3374
public class GClass1384
{
	// Token: 0x04005BCE RID: 23502
	[JsonProperty("summoned")]
	public GClass1382[] Summoned;

	// Token: 0x04005BCF RID: 23503
	[JsonProperty("leaved")]
	public string[] Leaved;

	// Token: 0x04005BD0 RID: 23504
	[JsonProperty("gameDate")]
	public string Date;

	// Token: 0x04005BD1 RID: 23505
	[JsonProperty("gameTime")]
	public string Time;

	// Token: 0x04005BD2 RID: 23506
	[JsonProperty("gameTimeAcceleration")]
	public float Acceleration;

	// Token: 0x04005BD3 RID: 23507
	[JsonProperty("halloweenEvent")]
	public GClass1387 HalloweenEvent;

	// Token: 0x04005BD4 RID: 23508
	[JsonProperty("season")]
	public ESeason Season;

	// Token: 0x04005BD5 RID: 23509
	[JsonProperty("event")]
	public GClass1389 AirdropEvent;

	// Token: 0x04005BD6 RID: 23510
	[JsonProperty("excludedBosses")]
	public string[] excludedBosses;
}
