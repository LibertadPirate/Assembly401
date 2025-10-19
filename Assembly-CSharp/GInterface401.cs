using System;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020018E9 RID: 6377
public interface GInterface401
{
	// Token: 0x1700200C RID: 8204
	// (get) Token: 0x0600C6B1 RID: 50865
	float Intensity { get; }

	// Token: 0x1700200D RID: 8205
	// (get) Token: 0x0600C6B2 RID: 50866
	NightVisionComponent.EMask Mask { get; }

	// Token: 0x1700200E RID: 8206
	// (get) Token: 0x0600C6B3 RID: 50867
	float MaskSize { get; }

	// Token: 0x1700200F RID: 8207
	// (get) Token: 0x0600C6B4 RID: 50868
	float NoiseIntensity { get; }

	// Token: 0x17002010 RID: 8208
	// (get) Token: 0x0600C6B5 RID: 50869
	float NoiseScale { get; }

	// Token: 0x17002011 RID: 8209
	// (get) Token: 0x0600C6B6 RID: 50870
	Color32 Color { get; }

	// Token: 0x17002012 RID: 8210
	// (get) Token: 0x0600C6B7 RID: 50871
	float DiffuseIntensity { get; }
}
