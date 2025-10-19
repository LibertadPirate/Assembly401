using System;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x02001174 RID: 4468
	[JsonConverter(typeof(GClass1866<ETraderServiceType>))]
	public enum ETraderServiceType
	{
		// Token: 0x040074A9 RID: 29865
		[JsonProperty("None")]
		None = -1,
		// Token: 0x040074AA RID: 29866
		[JsonProperty("ExUsecLoyalty")]
		ExUsecLoyalty,
		// Token: 0x040074AB RID: 29867
		[JsonProperty("ZryachiyAid")]
		ZryachiyAid,
		// Token: 0x040074AC RID: 29868
		[JsonProperty("CultistsAid")]
		CultistsAid,
		// Token: 0x040074AD RID: 29869
		[JsonProperty("BtrItemsDelivery")]
		BtrItemsDelivery,
		// Token: 0x040074AE RID: 29870
		[JsonProperty("PlayerTaxi")]
		PlayerTaxi,
		// Token: 0x040074AF RID: 29871
		[JsonProperty("BtrBotCover")]
		BtrBotCover,
		// Token: 0x040074B0 RID: 29872
		[JsonProperty("TransitItemsDelivery")]
		TransitItemsDelivery
	}
}
