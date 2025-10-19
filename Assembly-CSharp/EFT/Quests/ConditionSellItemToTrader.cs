using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EFT.Quests
{
	// Token: 0x02002159 RID: 8537
	public class ConditionSellItemToTrader : ConditionMultipleTargets
	{
		// Token: 0x17002C1A RID: 11290
		// (get) Token: 0x060109F4 RID: 68084 RVA: 0x0022CF72 File Offset: 0x0022B172
		public override string FormattedDescription
		{
			get
			{
				return string.Format(base.FormattedDescription, this.trader);
			}
		}

		// Token: 0x060109F5 RID: 68085 RVA: 0x0022CF85 File Offset: 0x0022B185
		public override List<object> IdentityFields()
		{
			List<object> list = base.IdentityFields();
			list.Add(this.trader);
			return list;
		}

		// Token: 0x0400CC3D RID: 52285
		[JsonProperty("traderId")]
		public string trader;
	}
}
