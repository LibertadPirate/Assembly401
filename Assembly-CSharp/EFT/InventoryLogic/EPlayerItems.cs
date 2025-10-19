using System;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A3D RID: 6717
	[Flags]
	public enum EPlayerItems
	{
		// Token: 0x04009FF0 RID: 40944
		Stash = 1,
		// Token: 0x04009FF1 RID: 40945
		Equipment = 2,
		// Token: 0x04009FF2 RID: 40946
		QuestItems = 4,
		// Token: 0x04009FF3 RID: 40947
		SortingTable = 8,
		// Token: 0x04009FF4 RID: 40948
		HideoutStashes = 16,
		// Token: 0x04009FF5 RID: 40949
		HideoutCustomizationStash = 32,
		// Token: 0x04009FF6 RID: 40950
		All = 63,
		// Token: 0x04009FF7 RID: 40951
		AllExceptHideoutStashes = 15,
		// Token: 0x04009FF8 RID: 40952
		InRaidItems = 6,
		// Token: 0x04009FF9 RID: 40953
		NonQuestItems = 59,
		// Token: 0x04009FFA RID: 40954
		NonQuestItemsExceptHideoutStashes = 11
	}
}
