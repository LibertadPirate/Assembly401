using System;
using System.Collections.Generic;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A33 RID: 6707
	public interface IInventoryProfileInfo
	{
		// Token: 0x170022D8 RID: 8920
		// (get) Token: 0x0600CCE2 RID: 52450
		Inventory InventoryInfo { get; }

		// Token: 0x170022D9 RID: 8921
		// (get) Token: 0x0600CCE3 RID: 52451
		string ProfileId { get; }

		// Token: 0x170022DA RID: 8922
		// (get) Token: 0x0600CCE4 RID: 52452
		EPlayerSide Side { get; }

		// Token: 0x170022DB RID: 8923
		// (get) Token: 0x0600CCE5 RID: 52453
		string Nickname { get; }

		// Token: 0x170022DC RID: 8924
		// (get) Token: 0x0600CCE6 RID: 52454
		IInventoryProfileSkillInfo SkillsInfo { get; }

		// Token: 0x170022DD RID: 8925
		// (get) Token: 0x0600CCE7 RID: 52455
		// (set) Token: 0x0600CCE8 RID: 52456
		int Experience { get; set; }

		// Token: 0x170022DE RID: 8926
		// (get) Token: 0x0600CCE9 RID: 52457
		int MagDrillsMastering { get; }

		// Token: 0x170022DF RID: 8927
		// (get) Token: 0x0600CCEA RID: 52458
		Dictionary<MongoID, Profile.TraderInfo> TradersInfo { get; }

		// Token: 0x0600CCEB RID: 52459
		bool ForgetInEncyclopedia(MongoID itemId);

		// Token: 0x0600CCEC RID: 52460
		void LearnInEncyclopedia(MongoID itemId);

		// Token: 0x0600CCED RID: 52461
		bool IsCheckedChambers(MongoID weaponId);

		// Token: 0x0600CCEE RID: 52462
		void CheckChamber(MongoID weaponId);

		// Token: 0x0600CCEF RID: 52463
		void UnCheckChamber(MongoID weaponId);

		// Token: 0x0600CCF0 RID: 52464
		bool IsCheckedMagazines(MongoID magazineId);

		// Token: 0x0600CCF1 RID: 52465
		void CheckMagazines(MongoID magazineId, int value);

		// Token: 0x0600CCF2 RID: 52466
		void UnCheckMagazines(MongoID magazineId);

		// Token: 0x0600CCF3 RID: 52467
		int CheckMagazinesValue(MongoID magazineId);

		// Token: 0x0600CCF4 RID: 52468
		void AddToCarriedQuestItems(string itemTemplateId);

		// Token: 0x0600CCF5 RID: 52469
		bool Examined(MongoID templateId);
	}
}
