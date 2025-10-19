using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x02001278 RID: 4728
	[Serializable]
	public class TraderAssortment : ExchangeRateDTO
	{
		// Token: 0x04007C0D RID: 31757
		[JsonProperty("items")]
		public FlatItemsDataClass[] Items;

		// Token: 0x04007C0E RID: 31758
		[JsonProperty("barter_scheme")]
		public Dictionary<string, BarterScheme> BarterScheme;

		// Token: 0x04007C0F RID: 31759
		[JsonProperty("loyal_level_items")]
		public Dictionary<string, int> LoyaltyLevelItems;

		// Token: 0x04007C10 RID: 31760
		[JsonProperty("nextResupply")]
		public int NextResupply;
	}
}
