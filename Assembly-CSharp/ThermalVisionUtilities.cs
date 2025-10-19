using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x020008F6 RID: 2294
[Serializable]
public class ThermalVisionUtilities
{
	// Token: 0x04004072 RID: 16498
	public ThermalVisionComponent.SelectablePalette CurrentRampPalette;

	// Token: 0x04004073 RID: 16499
	public float DepthFade = 0.03f;

	// Token: 0x04004074 RID: 16500
	public List<RampTexPalletteConnector> RampTexPalletteConnectors;

	// Token: 0x04004075 RID: 16501
	public ValuesCoefs ValuesCoefs;

	// Token: 0x04004076 RID: 16502
	public Noise NoiseParameters;

	// Token: 0x04004077 RID: 16503
	public MaskDescription MaskDescription;
}
