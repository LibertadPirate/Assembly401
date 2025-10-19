using System;
using System.Runtime.CompilerServices;

namespace EFT.Interactive
{
	// Token: 0x02001CCF RID: 7375
	public class FlameDamageTrigger : DamageTrigger
	{
		// Token: 0x170026DF RID: 9951
		// (get) Token: 0x0600E19C RID: 57756 RVA: 0x0020E188 File Offset: 0x0020C388
		public override string Description { get; } = "FlameDamageTrigger";

		// Token: 0x170026E0 RID: 9952
		// (get) Token: 0x0600E19D RID: 57757 RVA: 0x0020E190 File Offset: 0x0020C390
		public override bool IsStatic
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600E19E RID: 57758 RVA: 0x0020E193 File Offset: 0x0020C393
		public override void ProceedDamage(IPlayerOwner player, BodyPartCollider bodyPart)
		{
			bodyPart.ProceedFlame();
		}

		// Token: 0x0600E19F RID: 57759 RVA: 0x0020E19B File Offset: 0x0020C39B
		public override void AddPenalty(IPlayerOwner player)
		{
		}

		// Token: 0x0600E1A0 RID: 57760 RVA: 0x0020E19D File Offset: 0x0020C39D
		public override void RemovePenalty(IPlayerOwner player)
		{
		}

		// Token: 0x0600E1A1 RID: 57761 RVA: 0x0020E19F File Offset: 0x0020C39F
		public override void PlaySound(bool useOcclusion = false)
		{
		}

		// Token: 0x0400AA4F RID: 43599
		[CompilerGenerated]
		private readonly string string_1;
	}
}
