using System;

namespace EFT.HealthSystem
{
	// Token: 0x0200182D RID: 6189
	public enum EHealthFactorType
	{
		// Token: 0x04009A82 RID: 39554
		[GAttribute24("None")]
		None,
		// Token: 0x04009A83 RID: 39555
		[GAttribute24("Health")]
		Health,
		// Token: 0x04009A84 RID: 39556
		[GAttribute24("Hydration")]
		Hydration,
		// Token: 0x04009A85 RID: 39557
		[GAttribute24("Energy")]
		Energy,
		// Token: 0x04009A86 RID: 39558
		[GAttribute24("Radiation")]
		Radiation,
		// Token: 0x04009A87 RID: 39559
		[GAttribute24("Temperature")]
		Temperature,
		// Token: 0x04009A88 RID: 39560
		[GAttribute24("Poisoning")]
		Poisoning,
		// Token: 0x04009A89 RID: 39561
		[GAttribute24("Effect")]
		Effect = 100
	}
}
