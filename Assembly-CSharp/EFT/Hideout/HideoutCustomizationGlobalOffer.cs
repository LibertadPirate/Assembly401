using System;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x020013B2 RID: 5042
	[Serializable]
	public class HideoutCustomizationGlobalOffer : HideoutCustomizationOffer
	{
		// Token: 0x04008395 RID: 33685
		[JsonProperty("itemId")]
		public MongoID ItemId;
	}
}
