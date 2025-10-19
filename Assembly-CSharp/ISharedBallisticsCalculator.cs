using System;
using System.Collections.Generic;
using EFT.Ballistics;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001D3C RID: 7484
public interface ISharedBallisticsCalculator
{
	// Token: 0x0600E502 RID: 58626
	EftBulletClass Shoot(AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotDirection, string playerProfileID, Item item, float speedFactor, int fragmentIndex);

	// Token: 0x0600E503 RID: 58627
	void ShotMultiProjectileShot(AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotDirection, float speedFactor, List<EftBulletClass> preAllocatedShots, string playerProfileID, Item item);

	// Token: 0x0600E504 RID: 58628
	EftBulletClass Shoot(AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotDirection, int fireIndex, string playerProfileID, Item item, float speedFactor, int fragmentIndex);

	// Token: 0x0600E505 RID: 58629
	EftBulletClass Shoot(AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotDirection, string playerProfileID, Item item, float speedFactor, int fragmentIndex, Transform ammoPrefab, bool needReturnToPool);

	// Token: 0x0600E506 RID: 58630
	void ManualUpdate(float deltaTime);

	// Token: 0x17002785 RID: 10117
	// (get) Token: 0x0600E507 RID: 58631
	int ActiveShotsCount { get; }

	// Token: 0x0600E508 RID: 58632
	EftBulletClass GetActiveShot(int shotsIndex);

	// Token: 0x0600E509 RID: 58633
	void ClearShots();

	// Token: 0x17002786 RID: 10118
	// (get) Token: 0x0600E50A RID: 58634
	BallisticCollider DefaultHitBody { get; }
}
