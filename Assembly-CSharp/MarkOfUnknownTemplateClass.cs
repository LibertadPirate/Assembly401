using System;
using Newtonsoft.Json;

// Token: 0x020019C2 RID: 6594
public class MarkOfUnknownTemplateClass : SpecItemTemplateClass
{
	// Token: 0x04009E7B RID: 40571
	[JsonProperty("TradersDiscount")]
	public float TradersDiscount;

	// Token: 0x04009E7C RID: 40572
	[JsonProperty("ScavKillExpPenalty")]
	public float ScavKillExpPenalty;

	// Token: 0x04009E7D RID: 40573
	[JsonProperty("ScavKillStandingPenalty")]
	public float ScavKillStandingPenalty;
}
