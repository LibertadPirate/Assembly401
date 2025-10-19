using System;
using EFT.InventoryLogic;

namespace EFT
{
	// Token: 0x020012D4 RID: 4820
	public interface IExchangeRequirement
	{
		// Token: 0x1700171F RID: 5919
		// (get) Token: 0x06009BCD RID: 39885
		Item Item { get; }

		// Token: 0x17001720 RID: 5920
		// (get) Token: 0x06009BCE RID: 39886
		string TemplateId { get; }

		// Token: 0x17001721 RID: 5921
		// (get) Token: 0x06009BCF RID: 39887
		string ItemName { get; }

		// Token: 0x17001722 RID: 5922
		// (get) Token: 0x06009BD0 RID: 39888
		int IntCount { get; }

		// Token: 0x17001723 RID: 5923
		// (get) Token: 0x06009BD1 RID: 39889
		double PreciseCount { get; }

		// Token: 0x17001724 RID: 5924
		// (get) Token: 0x06009BD2 RID: 39890
		bool OnlyFunctional { get; }

		// Token: 0x17001725 RID: 5925
		// (get) Token: 0x06009BD3 RID: 39891
		bool IsEncoded { get; }

		// Token: 0x17001726 RID: 5926
		// (get) Token: 0x06009BD4 RID: 39892
		bool IsSpawnedInSession { get; }
	}
}
