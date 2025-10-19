using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001279 RID: 4729
	[Serializable]
	public class SupplyData : IBasePriceSource
	{
		// Token: 0x06009685 RID: 38533 RVA: 0x004BF638 File Offset: 0x004BD838
		public double GetBasePrice(MongoID itemId)
		{
			double num;
			if (!this.MarketPrices.TryGetValue(itemId, out num))
			{
				Debug.Log(string.Format("Not find item for id {0} name: {1} with price: {2}", itemId, itemId.LocalizedName(), num));
			}
			return num;
		}

		// Token: 0x04007C11 RID: 31761
		[JsonProperty("supplyNextTime")]
		public int SupplyNextTime;

		// Token: 0x04007C12 RID: 31762
		[JsonProperty("prices")]
		public Dictionary<string, double> MarketPrices;

		// Token: 0x04007C13 RID: 31763
		[JsonProperty("currencyCourses")]
		public Dictionary<string, double> CurrencyCourses;
	}
}
