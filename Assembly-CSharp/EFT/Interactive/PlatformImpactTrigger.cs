using System;
using System.Runtime.CompilerServices;
using EFT.MovingPlatforms;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CEC RID: 7404
	public class PlatformImpactTrigger : DamageTrigger
	{
		// Token: 0x170026FD RID: 9981
		// (get) Token: 0x0600E274 RID: 57972 RVA: 0x0020EA0F File Offset: 0x0020CC0F
		public override string Description { get; } = "PlatformImpactTrigger";

		// Token: 0x170026FE RID: 9982
		// (get) Token: 0x0600E275 RID: 57973 RVA: 0x0020EA17 File Offset: 0x0020CC17
		public override bool IsStatic
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600E276 RID: 57974 RVA: 0x0059E4CC File Offset: 0x0059C6CC
		public override void ProceedDamage(IPlayerOwner player, BodyPartCollider bodyPart)
		{
			float num = this.DamagePerSpeed.Evaluate(this.Locomotive.TravelSpeed);
			if (num >= 1f)
			{
				bodyPart.ProceedPlatformImpact(num);
			}
		}

		// Token: 0x0600E277 RID: 57975 RVA: 0x0020EA1A File Offset: 0x0020CC1A
		public override void AddPenalty(IPlayerOwner player)
		{
		}

		// Token: 0x0600E278 RID: 57976 RVA: 0x0020EA1C File Offset: 0x0020CC1C
		public override void RemovePenalty(IPlayerOwner player)
		{
		}

		// Token: 0x0600E279 RID: 57977 RVA: 0x0020EA1E File Offset: 0x0020CC1E
		public override void PlaySound(bool useOcclusion = false)
		{
		}

		// Token: 0x0400AB21 RID: 43809
		[SerializeField]
		private Locomotive Locomotive;

		// Token: 0x0400AB22 RID: 43810
		[SerializeField]
		private AnimationCurve DamagePerSpeed;

		// Token: 0x0400AB23 RID: 43811
		[CompilerGenerated]
		private readonly string string_1;
	}
}
