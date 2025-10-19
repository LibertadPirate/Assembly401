using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x02001456 RID: 5206
	[Serializable]
	public class TraderLoyaltyRequirement : GClass2455
	{
		// Token: 0x17001912 RID: 6418
		// (get) Token: 0x0600A6D6 RID: 42710 RVA: 0x001E6C33 File Offset: 0x001E4E33
		public override ERequirementType Type
		{
			get
			{
				return ERequirementType.TraderLoyalty;
			}
		}

		// Token: 0x0600A6D7 RID: 42711 RVA: 0x001E6C36 File Offset: 0x001E4E36
		public override void Test(IEnumerable<Profile.TraderInfo> value)
		{
			base.Trader = value.First(new Func<Profile.TraderInfo, bool>(this.method_0));
			if (base.Trader == null)
			{
				return;
			}
			base.TestRequirement(base.Trader.LoyaltyLevel, this.LoyaltyLevel);
		}

		// Token: 0x0600A6D9 RID: 42713 RVA: 0x001E6C78 File Offset: 0x001E4E78
		[CompilerGenerated]
		public bool method_0(Profile.TraderInfo traderInfo)
		{
			return traderInfo.Id == this.TraderId;
		}

		// Token: 0x040086F9 RID: 34553
		[JsonProperty("loyaltyLevel")]
		public int LoyaltyLevel;

		// Token: 0x040086FA RID: 34554
		[JsonProperty("traderId")]
		public string TraderId;
	}
}
