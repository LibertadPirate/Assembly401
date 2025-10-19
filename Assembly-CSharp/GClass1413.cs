using System;
using Newtonsoft.Json;

// Token: 0x02000D4F RID: 3407
public class GClass1413
{
	// Token: 0x04005C6B RID: 23659
	[JsonProperty("_id")]
	public string Id;

	// Token: 0x04005C6C RID: 23660
	[JsonProperty("requestId")]
	public string RequestId;

	// Token: 0x04005C6D RID: 23661
	[JsonProperty("from")]
	public string From;

	// Token: 0x04005C6E RID: 23662
	[JsonProperty("to")]
	public string To;

	// Token: 0x04005C6F RID: 23663
	[JsonProperty("profile")]
	public GroupPlayerDataClass FromProfile;

	// Token: 0x04005C70 RID: 23664
	[JsonProperty("members")]
	public GroupPlayerDataClass[] Members;
}
