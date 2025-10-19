using System;
using System.Collections.Generic;
using EFT.HealthSystem;
using EFT.InventoryLogic;

namespace EFT
{
	// Token: 0x020011E3 RID: 4579
	public interface IStatisticsManager
	{
		// Token: 0x06008FD7 RID: 36823
		void Init(Player player);

		// Token: 0x06008FD8 RID: 36824
		void BeginStatisticsSession();

		// Token: 0x06008FD9 RID: 36825
		void EndStatisticsSession(ExitStatus exitStatus, float pastTime);

		// Token: 0x06008FDA RID: 36826
		void OnGrabLoot(Item item);

		// Token: 0x06008FDB RID: 36827
		void AddDoorExperience(bool breached);

		// Token: 0x06008FDC RID: 36828
		void OnEnemyKill(DamageInfoStruct damage, EDamageType lethalDamageType, EBodyPart bodyPart, EPlayerSide playerSide, WildSpawnType role, string playerAccountId, string playerProfileId, string playerName, string groupId, int level, int killExp, float distance, int hour, List<string> targetEquipment, HealthEffects enemyEffects, List<string> zoneIds, bool isFriendly, bool isAI);

		// Token: 0x06008FDD RID: 36829
		void OnEnemyDamage(DamageInfoStruct damage, EBodyPart bodyPart, string playerProfileId, EPlayerSide playerSide, WildSpawnType role, string groupId, float fullHealth, bool isHeavyDamage, float distance, int hour, List<string> targetEquipment, HealthEffects enemyEffects, List<string> zoneIds);

		// Token: 0x06008FDE RID: 36830
		void OnInteractWithLootContainer(Item item);

		// Token: 0x06008FDF RID: 36831
		void OnShot(Weapon weapon, AmmoItemClass ammo);

		// Token: 0x06008FE0 RID: 36832
		void OnGroupMemberConnected(Inventory inventory);

		// Token: 0x170015E2 RID: 5602
		// (get) Token: 0x06008FE1 RID: 36833
		TimeSpan CurrentSessionLength { get; }

		// Token: 0x14000221 RID: 545
		// (add) Token: 0x06008FE2 RID: 36834
		// (remove) Token: 0x06008FE3 RID: 36835
		event Action OnUniqueLoot;
	}
}
