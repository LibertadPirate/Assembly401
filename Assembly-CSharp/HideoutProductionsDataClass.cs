using System;
using Newtonsoft.Json;

// Token: 0x020013E1 RID: 5089
public class HideoutProductionsDataClass
{
	// Token: 0x040084D1 RID: 34001
	[JsonProperty("Progress")]
	public float Progress;

	// Token: 0x040084D2 RID: 34002
	[JsonProperty("StartTimestamp", NullValueHandling = NullValueHandling.Ignore)]
	public int StartTimestamp;

	// Token: 0x040084D3 RID: 34003
	[JsonProperty("ProductionTime")]
	public int ProductionTime;

	// Token: 0x040084D4 RID: 34004
	[JsonProperty("inProgress")]
	public bool InProgress;

	// Token: 0x040084D5 RID: 34005
	[JsonProperty("RecipeId")]
	public string RecipeId;

	// Token: 0x040084D6 RID: 34006
	[JsonProperty("Products")]
	public FlatItemsDataClass[] Products;

	// Token: 0x040084D7 RID: 34007
	[JsonProperty("Interrupted")]
	public bool Interrupted;

	// Token: 0x040084D8 RID: 34008
	[JsonProperty("Code")]
	public string Code;

	// Token: 0x040084D9 RID: 34009
	[JsonProperty("Decoded")]
	public bool Decoded;

	// Token: 0x040084DA RID: 34010
	[JsonProperty("AvailableForFinish")]
	public bool AvailableForFinish;
}
