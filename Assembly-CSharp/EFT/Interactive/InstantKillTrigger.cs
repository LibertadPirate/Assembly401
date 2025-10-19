using System;
using System.Runtime.CompilerServices;

namespace EFT.Interactive
{
	// Token: 0x02001CD2 RID: 7378
	public class InstantKillTrigger : DamageTrigger
	{
		// Token: 0x170026E2 RID: 9954
		// (get) Token: 0x0600E1AE RID: 57774 RVA: 0x0020E1F5 File Offset: 0x0020C3F5
		public override string Description { get; } = "InstantKillTrigger";

		// Token: 0x170026E3 RID: 9955
		// (get) Token: 0x0600E1AF RID: 57775 RVA: 0x0020E1FD File Offset: 0x0020C3FD
		public override bool IsStatic
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600E1B0 RID: 57776 RVA: 0x0020E200 File Offset: 0x0020C400
		public override void ProceedDamage(IPlayerOwner player, BodyPartCollider bodyPart)
		{
			bodyPart.ProceedInstantKill();
		}

		// Token: 0x0600E1B1 RID: 57777 RVA: 0x0020E208 File Offset: 0x0020C408
		public override void AddPenalty(IPlayerOwner player)
		{
		}

		// Token: 0x0600E1B2 RID: 57778 RVA: 0x0020E20A File Offset: 0x0020C40A
		public override void RemovePenalty(IPlayerOwner player)
		{
		}

		// Token: 0x0600E1B3 RID: 57779 RVA: 0x0020E20C File Offset: 0x0020C40C
		public override void PlaySound(bool useOcclusion = false)
		{
		}

		// Token: 0x0400AA55 RID: 43605
		[CompilerGenerated]
		private readonly string string_1;
	}
}
