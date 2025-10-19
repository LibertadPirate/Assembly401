using System;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000F85 RID: 3973
public interface GInterface169
{
	// Token: 0x06007C5E RID: 31838
	ISharedBallisticsCalculator CreateBallisticCalculator(int seed);

	// Token: 0x06007C5F RID: 31839
	void RemoveBallisticCalculator(Item weapon);

	// Token: 0x06007C60 RID: 31840
	void RegisterGrenade(Throwable grenade);

	// Token: 0x06007C61 RID: 31841
	void UnregisterGrenade(string id);

	// Token: 0x1700123F RID: 4671
	// (get) Token: 0x06007C62 RID: 31842
	GrenadeFactoryClass GrenadeFactory { get; }

	// Token: 0x06007C63 RID: 31843
	LootItem ThrowItem(Item item, IPlayer player, Vector3? fwd);

	// Token: 0x06007C64 RID: 31844
	LootItem SetupItem(Item item, IPlayer player, Vector3 position, Quaternion rotation);

	// Token: 0x06007C65 RID: 31845
	void PlantTripwire(Item grenade, string profileId, Vector3 fromPosition, Vector3 toPosition);

	// Token: 0x06007C66 RID: 31846
	void DestroyLoot(string id);

	// Token: 0x140001A8 RID: 424
	// (add) Token: 0x06007C67 RID: 31847
	// (remove) Token: 0x06007C68 RID: 31848
	event Action<IKillableLootItem> OnLootItemDestroyed;
}
