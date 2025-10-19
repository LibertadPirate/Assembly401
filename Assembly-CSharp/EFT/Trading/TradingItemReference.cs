using System;
using EFT.InventoryLogic;
using Newtonsoft.Json;

namespace EFT.Trading
{
	// Token: 0x0200150D RID: 5389
	[Serializable]
	public struct TradingItemReference
	{
		// Token: 0x040089D1 RID: 35281
		[JsonProperty("Item")]
		public Item Item;

		// Token: 0x040089D2 RID: 35282
		[JsonProperty("Count")]
		public int Count;

		// Token: 0x040089D3 RID: 35283
		[JsonProperty("SchemeId")]
		public int SchemeId;
	}
}
