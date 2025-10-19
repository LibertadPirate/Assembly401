using System;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020018C3 RID: 6339
public interface GInterface386 : IItemTemplate
{
	// Token: 0x17001FAF RID: 8111
	// (get) Token: 0x0600C619 RID: 50713
	float FuzeArmTimeSec { get; }

	// Token: 0x17001FB0 RID: 8112
	// (get) Token: 0x0600C61A RID: 50714
	float MinExplosionDistance { get; }

	// Token: 0x17001FB1 RID: 8113
	// (get) Token: 0x0600C61B RID: 50715
	float MaxExplosionDistance { get; }

	// Token: 0x17001FB2 RID: 8114
	// (get) Token: 0x0600C61C RID: 50716
	int FragmentsCount { get; }

	// Token: 0x17001FB3 RID: 8115
	// (get) Token: 0x0600C61D RID: 50717
	string FragmentType { get; }

	// Token: 0x17001FB4 RID: 8116
	// (get) Token: 0x0600C61E RID: 50718
	string ExplosionType { get; }

	// Token: 0x17001FB5 RID: 8117
	// (get) Token: 0x0600C61F RID: 50719
	float ExplosionStrength { get; }

	// Token: 0x17001FB6 RID: 8118
	// (get) Token: 0x0600C620 RID: 50720
	bool ShowHitEffectOnExplode { get; }

	// Token: 0x17001FB7 RID: 8119
	// (get) Token: 0x0600C621 RID: 50721
	Vector3 ArmorDistanceDistanceDamage { get; }

	// Token: 0x17001FB8 RID: 8120
	// (get) Token: 0x0600C622 RID: 50722
	Vector3 Contusion { get; }

	// Token: 0x17001FB9 RID: 8121
	// (get) Token: 0x0600C623 RID: 50723
	Vector3 Blindness { get; }

	// Token: 0x17001FBA RID: 8122
	// (get) Token: 0x0600C624 RID: 50724
	bool GrenadeComponentIsDummy { get; }
}
