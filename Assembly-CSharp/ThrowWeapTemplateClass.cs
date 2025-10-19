using System;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001A2B RID: 6699
public class ThrowWeapTemplateClass : ItemTemplate
{
	// Token: 0x04009F17 RID: 40727
	public ThrowWeapType ThrowType;

	// Token: 0x04009F18 RID: 40728
	public float ExplDelay;

	// Token: 0x04009F19 RID: 40729
	public float MinExplosionDistance;

	// Token: 0x04009F1A RID: 40730
	public float MaxExplosionDistance;

	// Token: 0x04009F1B RID: 40731
	public int FragmentsCount;

	// Token: 0x04009F1C RID: 40732
	public float MinFragmentDamage;

	// Token: 0x04009F1D RID: 40733
	public float MaxFragmentDamage;

	// Token: 0x04009F1E RID: 40734
	public float Strength;

	// Token: 0x04009F1F RID: 40735
	public string FragmentType;

	// Token: 0x04009F20 RID: 40736
	public Vector3 Blindness;

	// Token: 0x04009F21 RID: 40737
	public Vector3 Contusion;

	// Token: 0x04009F22 RID: 40738
	public int EmitTime;

	// Token: 0x04009F23 RID: 40739
	public bool CanBeHiddenDuringThrow;

	// Token: 0x04009F24 RID: 40740
	public Vector3 ArmorDistanceDistanceDamage;

	// Token: 0x04009F25 RID: 40741
	public float MinTimeToContactExplode = -1f;

	// Token: 0x04009F26 RID: 40742
	public string ExplosionEffectType;

	// Token: 0x04009F27 RID: 40743
	public bool CanPlantOnGround;

	// Token: 0x04009F28 RID: 40744
	public bool PlayFuzeSound;
}
