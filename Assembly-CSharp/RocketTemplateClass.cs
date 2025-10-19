using System;
using EFT.InventoryLogic;
using EFT.RocketLauncher.Explosion;
using UnityEngine;

// Token: 0x020019FD RID: 6653
public class RocketTemplateClass : AmmoTemplate
{
	// Token: 0x04009EC3 RID: 40643
	public float ComputableUnitSize;

	// Token: 0x04009EC4 RID: 40644
	public ComputableUnitType ComputableUnitType;

	// Token: 0x04009EC5 RID: 40645
	public float ExplosionRadius;

	// Token: 0x04009EC6 RID: 40646
	public float PropagationSpeed;

	// Token: 0x04009EC7 RID: 40647
	public float ParticleDuration;

	// Token: 0x04009EC8 RID: 40648
	public float ParticleSize;

	// Token: 0x04009EC9 RID: 40649
	public int ParticleCapacity;

	// Token: 0x04009ECA RID: 40650
	public Vector2 ComputableUnitDamage;

	// Token: 0x04009ECB RID: 40651
	public float BackblastDistance;

	// Token: 0x04009ECC RID: 40652
	public Vector2 BackblastDamage;

	// Token: 0x04009ECD RID: 40653
	public float BackBlastConeAngle;

	// Token: 0x04009ECE RID: 40654
	public float ArmingTime;

	// Token: 0x04009ECF RID: 40655
	public WeightMultipliers WeightMultipliers;
}
