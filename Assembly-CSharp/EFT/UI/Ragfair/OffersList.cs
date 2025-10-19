using System;
using System.Collections.Generic;

namespace EFT.UI.Ragfair
{
	// Token: 0x0200207B RID: 8315
	[Serializable]
	public class OffersList
	{
		// Token: 0x0400C702 RID: 50946
		public Offer[] offers = new Offer[0];

		// Token: 0x0400C703 RID: 50947
		public int offersCount;

		// Token: 0x0400C704 RID: 50948
		public Dictionary<string, int> categories = new Dictionary<string, int>();

		// Token: 0x0400C705 RID: 50949
		public string selectedCategory = string.Empty;
	}
}
