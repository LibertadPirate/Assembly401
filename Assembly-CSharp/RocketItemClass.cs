using System;
using EFT.InventoryLogic;
using EFT.RocketLauncher.Explosion;
using UnityEngine;

// Token: 0x020019FC RID: 6652
public class RocketItemClass : AmmoItemClass
{
	// Token: 0x0600CB6D RID: 52077 RVA: 0x001FE416 File Offset: 0x001FC616
	public RocketItemClass(string id, RocketTemplateClass template) : base(id, template)
	{
	}

	// Token: 0x170021FC RID: 8700
	// (get) Token: 0x0600CB6E RID: 52078 RVA: 0x001FE420 File Offset: 0x001FC620
	public float ComputableUnitSize
	{
		get
		{
			return base.GetTemplate<RocketTemplateClass>().ComputableUnitSize;
		}
	}

	// Token: 0x170021FD RID: 8701
	// (get) Token: 0x0600CB6F RID: 52079 RVA: 0x001FE42D File Offset: 0x001FC62D
	public ComputableUnitType ComputableUnitType
	{
		get
		{
			return base.GetTemplate<RocketTemplateClass>().ComputableUnitType;
		}
	}

	// Token: 0x170021FE RID: 8702
	// (get) Token: 0x0600CB70 RID: 52080 RVA: 0x001FE43A File Offset: 0x001FC63A
	public float ExplosionRadius
	{
		get
		{
			return base.GetTemplate<RocketTemplateClass>().ExplosionRadius;
		}
	}

	// Token: 0x170021FF RID: 8703
	// (get) Token: 0x0600CB71 RID: 52081 RVA: 0x001FE447 File Offset: 0x001FC647
	public Vector2 UnitDamage
	{
		get
		{
			return base.GetTemplate<RocketTemplateClass>().ComputableUnitDamage;
		}
	}

	// Token: 0x17002200 RID: 8704
	// (get) Token: 0x0600CB72 RID: 52082 RVA: 0x001FE454 File Offset: 0x001FC654
	public float PropagationSpeed
	{
		get
		{
			return base.GetTemplate<RocketTemplateClass>().PropagationSpeed;
		}
	}

	// Token: 0x17002201 RID: 8705
	// (get) Token: 0x0600CB73 RID: 52083 RVA: 0x001FE461 File Offset: 0x001FC661
	public float ArmingTime
	{
		get
		{
			return base.GetTemplate<RocketTemplateClass>().ArmingTime;
		}
	}

	// Token: 0x17002202 RID: 8706
	// (get) Token: 0x0600CB74 RID: 52084 RVA: 0x001FE46E File Offset: 0x001FC66E
	public float Duration
	{
		get
		{
			return base.GetTemplate<RocketTemplateClass>().ParticleDuration;
		}
	}

	// Token: 0x17002203 RID: 8707
	// (get) Token: 0x0600CB75 RID: 52085 RVA: 0x001FE47B File Offset: 0x001FC67B
	public float ParticleSize
	{
		get
		{
			return base.GetTemplate<RocketTemplateClass>().ParticleSize;
		}
	}

	// Token: 0x17002204 RID: 8708
	// (get) Token: 0x0600CB76 RID: 52086 RVA: 0x001FE488 File Offset: 0x001FC688
	public int Capacity
	{
		get
		{
			return base.GetTemplate<RocketTemplateClass>().ParticleCapacity;
		}
	}

	// Token: 0x17002205 RID: 8709
	// (get) Token: 0x0600CB77 RID: 52087 RVA: 0x001FE495 File Offset: 0x001FC695
	public float BackBlastDistance
	{
		get
		{
			return base.GetTemplate<RocketTemplateClass>().BackblastDistance;
		}
	}

	// Token: 0x17002206 RID: 8710
	// (get) Token: 0x0600CB78 RID: 52088 RVA: 0x001FE4A2 File Offset: 0x001FC6A2
	public Vector2 BackBlastDamage
	{
		get
		{
			return base.GetTemplate<RocketTemplateClass>().BackblastDamage;
		}
	}

	// Token: 0x17002207 RID: 8711
	// (get) Token: 0x0600CB79 RID: 52089 RVA: 0x001FE4AF File Offset: 0x001FC6AF
	public float BackBlastConeAngle
	{
		get
		{
			return base.GetTemplate<RocketTemplateClass>().BackBlastConeAngle;
		}
	}

	// Token: 0x17002208 RID: 8712
	// (get) Token: 0x0600CB7A RID: 52090 RVA: 0x001FE4BC File Offset: 0x001FC6BC
	public WeightMultipliers WeightMultipliers
	{
		get
		{
			return base.GetTemplate<RocketTemplateClass>().WeightMultipliers;
		}
	}

	// Token: 0x17002209 RID: 8713
	// (get) Token: 0x0600CB7B RID: 52091 RVA: 0x00559FC4 File Offset: 0x005581C4
	public GInterface510 ExplosionSettings
	{
		get
		{
			if (this.Ginterface510_0 == null)
			{
				this.Ginterface510_0 = new GClass3369
				{
					ComputableUnitSettings = new GClass3370
					{
						Size = this.ComputableUnitSize,
						Type = this.ComputableUnitType,
						UnitDamage = this.UnitDamage
					},
					PhysicalSettings = new GClass3371
					{
						ExplosionRadius = this.ExplosionRadius,
						PropagationSpeed = this.PropagationSpeed,
						ArmingTime = this.ArmingTime,
						WeightMultipliers = this.WeightMultipliers
					},
					VisualSettings = new GClass3989
					{
						Duration = this.Duration,
						ParticleSize = this.ParticleSize,
						Capacity = this.Capacity
					},
					BackBlastSettings = new GClass3985
					{
						BackBlastDistance = this.BackBlastDistance,
						BackBlastDamage = this.BackBlastDamage,
						BackBlastConeAngle = this.BackBlastConeAngle
					}
				};
			}
			return this.Ginterface510_0;
		}
	}

	// Token: 0x04009EC2 RID: 40642
	[NonSerialized]
	public GInterface510 Ginterface510_0;
}
