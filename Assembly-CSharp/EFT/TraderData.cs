using System;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x0200127B RID: 4731
	[Serializable]
	public class TraderData
	{
		// Token: 0x06009688 RID: 38536 RVA: 0x004BF67C File Offset: 0x004BD87C
		public void Apply(Profile.TraderInfo traderInfo)
		{
			if (this.SalesSum != null)
			{
				traderInfo.SetSalesSum(this.SalesSum.Value);
			}
			if (this.Standing != null)
			{
				traderInfo.SetStanding(this.Standing.Value);
			}
			if (this.Unlocked != null)
			{
				traderInfo.SetUnlocked(this.Unlocked.Value);
			}
			if (this.Disabled != null)
			{
				traderInfo.SetDisabled(this.Disabled.Value);
			}
		}

		// Token: 0x04007C14 RID: 31764
		[JsonProperty("salesSum")]
		public long? SalesSum;

		// Token: 0x04007C15 RID: 31765
		[JsonProperty("standing")]
		public double? Standing;

		// Token: 0x04007C16 RID: 31766
		[JsonProperty("loyalty")]
		public float? LoyaltyLevel;

		// Token: 0x04007C17 RID: 31767
		[JsonProperty("unlocked")]
		public bool? Unlocked;

		// Token: 0x04007C18 RID: 31768
		[JsonProperty("disabled")]
		public bool? Disabled;
	}
}
