using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x020011AA RID: 4522
[GAttribute29]
public class TraderInfoClass
{
	// Token: 0x06008E39 RID: 36409 RVA: 0x001D76EF File Offset: 0x001D58EF
	public TraderInfoClass()
	{
	}

	// Token: 0x06008E3A RID: 36410 RVA: 0x004A4794 File Offset: 0x004A2994
	public TraderInfoClass(Profile.TraderInfo traderInfo)
	{
		this.LoyaltyLevel = traderInfo.LoyaltyLevel;
		this.SalesSum = traderInfo.SalesSum;
		this.Standing = traderInfo.Standing;
		this.NextResupply = traderInfo.NextResupply;
		this.Unlocked = traderInfo.Unlocked;
		this.Disabled = traderInfo.Disabled;
	}

	// Token: 0x0400761D RID: 30237
	[JsonProperty("unlocked")]
	public bool Unlocked;

	// Token: 0x0400761E RID: 30238
	[JsonProperty("loyaltyLevel")]
	public int LoyaltyLevel;

	// Token: 0x0400761F RID: 30239
	[JsonProperty("salesSum")]
	public long SalesSum;

	// Token: 0x04007620 RID: 30240
	[JsonProperty("standing")]
	public double Standing;

	// Token: 0x04007621 RID: 30241
	[JsonProperty("nextResupply")]
	public int NextResupply;

	// Token: 0x04007622 RID: 30242
	[JsonProperty("disabled")]
	public bool Disabled;
}
