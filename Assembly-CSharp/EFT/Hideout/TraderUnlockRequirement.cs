using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x02001455 RID: 5205
	[Serializable]
	public class TraderUnlockRequirement : GClass2455
	{
		// Token: 0x17001911 RID: 6417
		// (get) Token: 0x0600A6D2 RID: 42706 RVA: 0x001E6BE3 File Offset: 0x001E4DE3
		public override ERequirementType Type
		{
			get
			{
				return ERequirementType.TraderUnlock;
			}
		}

		// Token: 0x0600A6D3 RID: 42707 RVA: 0x001E6BE6 File Offset: 0x001E4DE6
		public override void Test(IEnumerable<Profile.TraderInfo> value)
		{
			base.Trader = value.First(new Func<Profile.TraderInfo, bool>(this.method_0));
			Profile.TraderInfo trader = base.Trader;
			base.SetFulfillment(trader != null && trader.Available);
		}

		// Token: 0x0600A6D5 RID: 42709 RVA: 0x001E6C20 File Offset: 0x001E4E20
		[CompilerGenerated]
		public bool method_0(Profile.TraderInfo traderInfo)
		{
			return traderInfo.Id == this.TraderId;
		}

		// Token: 0x040086F8 RID: 34552
		[JsonProperty("traderId")]
		public string TraderId;
	}
}
