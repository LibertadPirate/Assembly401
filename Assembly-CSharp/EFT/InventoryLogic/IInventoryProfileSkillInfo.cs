using System;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A34 RID: 6708
	public interface IInventoryProfileSkillInfo
	{
		// Token: 0x170022E0 RID: 8928
		// (get) Token: 0x0600CCF6 RID: 52470
		bool IsSearchDouble { get; }

		// Token: 0x170022E1 RID: 8929
		// (get) Token: 0x0600CCF7 RID: 52471
		float AttentionExamineValue { get; }

		// Token: 0x170022E2 RID: 8930
		// (get) Token: 0x0600CCF8 RID: 52472
		float AttentionEliteLuckySearchValue { get; }

		// Token: 0x170022E3 RID: 8931
		// (get) Token: 0x0600CCF9 RID: 52473
		float AttentionLootSpeedValue { get; }

		// Token: 0x170022E4 RID: 8932
		// (get) Token: 0x0600CCFA RID: 52474
		float SearchBuffSpeedValue { get; }

		// Token: 0x170022E5 RID: 8933
		// (get) Token: 0x0600CCFB RID: 52475
		bool IsTroubleFixingExamineMalfElite { get; }

		// Token: 0x170022E6 RID: 8934
		// (get) Token: 0x0600CCFC RID: 52476
		bool IsMagDrillsInstantCheck { get; }

		// Token: 0x170022E7 RID: 8935
		// (get) Token: 0x0600CCFD RID: 52477
		int MagDrillsLevel { get; }
	}
}
