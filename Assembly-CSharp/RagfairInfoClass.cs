using System;
using EFT.UI.Ragfair;
using Newtonsoft.Json;

// Token: 0x020012D7 RID: 4823
public class RagfairInfoClass
{
	// Token: 0x04007E42 RID: 32322
	[JsonProperty("offers")]
	public Offer[] Offers = Array.Empty<Offer>();

	// Token: 0x04007E43 RID: 32323
	[JsonProperty("rating")]
	public float Rating;

	// Token: 0x04007E44 RID: 32324
	[JsonProperty("isRatingGrowing")]
	public bool IsRatingGrowing;
}
