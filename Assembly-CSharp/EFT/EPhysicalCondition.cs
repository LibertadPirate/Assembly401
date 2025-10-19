using System;

namespace EFT
{
	// Token: 0x0200114B RID: 4427
	[Flags]
	public enum EPhysicalCondition
	{
		// Token: 0x040072D0 RID: 29392
		None = 0,
		// Token: 0x040072D1 RID: 29393
		OnPainkillers = 1,
		// Token: 0x040072D2 RID: 29394
		LeftLegDamaged = 2,
		// Token: 0x040072D3 RID: 29395
		RightLegDamaged = 4,
		// Token: 0x040072D4 RID: 29396
		ProneDisabled = 8,
		// Token: 0x040072D5 RID: 29397
		LeftArmDamaged = 16,
		// Token: 0x040072D6 RID: 29398
		RightArmDamaged = 32,
		// Token: 0x040072D7 RID: 29399
		Tremor = 64,
		// Token: 0x040072D8 RID: 29400
		UsingMeds = 128,
		// Token: 0x040072D9 RID: 29401
		HealingLegs = 256,
		// Token: 0x040072DA RID: 29402
		JumpDisabled = 512,
		// Token: 0x040072DB RID: 29403
		SprintDisabled = 1024,
		// Token: 0x040072DC RID: 29404
		ProneMovementDisabled = 2048,
		// Token: 0x040072DD RID: 29405
		Panic = 4096
	}
}
