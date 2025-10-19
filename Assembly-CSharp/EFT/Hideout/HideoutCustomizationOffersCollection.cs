using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x020013B4 RID: 5044
	[Serializable]
	public class HideoutCustomizationOffersCollection
	{
		// Token: 0x170017D1 RID: 6097
		// (get) Token: 0x0600A149 RID: 41289 RVA: 0x001E3468 File Offset: 0x001E1668
		// (set) Token: 0x0600A14A RID: 41290 RVA: 0x001E3470 File Offset: 0x001E1670
		public List<HideoutCustomizationOffer> AllOffers { get; set; }

		// Token: 0x0600A14B RID: 41291 RVA: 0x001E3479 File Offset: 0x001E1679
		[OnDeserialized]
		public void method_0(StreamingContext context)
		{
			this.AllOffers = new List<HideoutCustomizationOffer>();
			this.AllOffers.AddRange(this.GlobalOffers);
			this.AllOffers.AddRange(this.SlotsOffers);
		}

		// Token: 0x04008398 RID: 33688
		[JsonProperty("globals")]
		public HideoutCustomizationGlobalOffer[] GlobalOffers;

		// Token: 0x04008399 RID: 33689
		[JsonProperty("slots")]
		public HideoutCustomizationSlotOffer[] SlotsOffers;
	}
}
