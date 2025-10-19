using System;
using Newtonsoft.Json;

namespace EFT.Customization
{
	// Token: 0x02001C79 RID: 7289
	[Serializable]
	public class CustomizationOffer
	{
		// Token: 0x0400A810 RID: 43024
		[JsonProperty("_id")]
		public string Id;

		// Token: 0x0400A811 RID: 43025
		[JsonProperty("suiteId")]
		public string SuiteId;

		// Token: 0x0400A812 RID: 43026
		[JsonProperty("externalObtain")]
		public bool ExternalObtain;

		// Token: 0x0400A813 RID: 43027
		[JsonProperty("internalObtain")]
		public bool InternalObtain = true;

		// Token: 0x0400A814 RID: 43028
		[JsonProperty("isActive")]
		public bool IsActive;

		// Token: 0x0400A815 RID: 43029
		[JsonProperty("requirements")]
		public OfferRequirements Requirements;

		// Token: 0x0400A816 RID: 43030
		[JsonProperty("relatedBattlePassSeason")]
		public int? RelatedBattlePassSeason;
	}
}
