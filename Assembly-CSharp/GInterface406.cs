using System;
using EFT.InventoryLogic;

// Token: 0x020018FC RID: 6396
public interface GInterface406
{
	// Token: 0x1700203C RID: 8252
	// (get) Token: 0x0600C715 RID: 50965
	ThermalVisionComponent.SelectablePalette RampPalette { get; }

	// Token: 0x1700203D RID: 8253
	// (get) Token: 0x0600C716 RID: 50966
	float DepthFade { get; }

	// Token: 0x1700203E RID: 8254
	// (get) Token: 0x0600C717 RID: 50967
	float MainTexColorCoef { get; }

	// Token: 0x1700203F RID: 8255
	// (get) Token: 0x0600C718 RID: 50968
	float MinimumTemperatureValue { get; }

	// Token: 0x17002040 RID: 8256
	// (get) Token: 0x0600C719 RID: 50969
	float RampShift { get; }

	// Token: 0x17002041 RID: 8257
	// (get) Token: 0x0600C71A RID: 50970
	float HeatMin { get; }

	// Token: 0x17002042 RID: 8258
	// (get) Token: 0x0600C71B RID: 50971
	float ColdMax { get; }

	// Token: 0x17002043 RID: 8259
	// (get) Token: 0x0600C71C RID: 50972
	bool IsNoisy { get; }

	// Token: 0x17002044 RID: 8260
	// (get) Token: 0x0600C71D RID: 50973
	float NoiseInstensity { get; }

	// Token: 0x17002045 RID: 8261
	// (get) Token: 0x0600C71E RID: 50974
	bool IsFpsStuck { get; }

	// Token: 0x17002046 RID: 8262
	// (get) Token: 0x0600C71F RID: 50975
	bool IsGlitch { get; }

	// Token: 0x17002047 RID: 8263
	// (get) Token: 0x0600C720 RID: 50976
	bool IsMotionBlurred { get; }

	// Token: 0x17002048 RID: 8264
	// (get) Token: 0x0600C721 RID: 50977
	NightVisionComponent.EMask Mask { get; }

	// Token: 0x17002049 RID: 8265
	// (get) Token: 0x0600C722 RID: 50978
	float MaskSize { get; }

	// Token: 0x1700204A RID: 8266
	// (get) Token: 0x0600C723 RID: 50979
	bool IsPixelated { get; }

	// Token: 0x1700204B RID: 8267
	// (get) Token: 0x0600C724 RID: 50980
	int PixelationBlockCount { get; }
}
