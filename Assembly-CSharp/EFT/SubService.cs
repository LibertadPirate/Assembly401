using System;

namespace EFT
{
	// Token: 0x02000F81 RID: 3969
	[Serializable]
	public class SubService
	{
		// Token: 0x06007C52 RID: 31826 RVA: 0x001CB03A File Offset: 0x001C923A
		public SubService(string id, int price)
		{
			this.Id = id;
			this.Price = price;
		}

		// Token: 0x0400691C RID: 26908
		public string Id;

		// Token: 0x0400691D RID: 26909
		public int Price;
	}
}
