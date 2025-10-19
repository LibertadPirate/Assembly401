using System;

namespace EFT.Hideout
{
	// Token: 0x020013A0 RID: 5024
	public enum ELightingLevel
	{
		// Token: 0x040082FF RID: 33535
		[GAttribute24("Off")]
		Off,
		// Token: 0x04008300 RID: 33536
		[GAttribute24("Candles")]
		Candles,
		// Token: 0x04008301 RID: 33537
		[GAttribute24("LightBulbs")]
		LightBulbs,
		// Token: 0x04008302 RID: 33538
		[GAttribute24("FluorescentLamps")]
		FluorescentLamps,
		// Token: 0x04008303 RID: 33539
		[GAttribute24("ChristmasLights")]
		ChristmasLights = 10,
		// Token: 0x04008304 RID: 33540
		[GAttribute24("HalloweenLights")]
		HalloweenLights = 20
	}
}
