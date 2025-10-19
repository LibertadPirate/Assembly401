using System;
using Newtonsoft.Json;

// Token: 0x02000D50 RID: 3408
public class GClass1414
{
	// Token: 0x04005C71 RID: 23665
	[JsonProperty("players")]
	public GroupPlayerDataClass[] Players;

	// Token: 0x04005C72 RID: 23666
	[JsonProperty("maxPveCountExceeded")]
	public bool LimitedServersAvailability;
}
