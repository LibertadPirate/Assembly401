using System;
using EFT.InventoryLogic;

// Token: 0x020019DA RID: 6618
public class MuzzleTemplateClass : FunctionalModTemplateClass, GInterface400
{
	// Token: 0x170021DD RID: 8669
	// (get) Token: 0x0600CB1C RID: 51996 RVA: 0x001FE138 File Offset: 0x001FC338
	public EMuzzleType MuzzleModType
	{
		get
		{
			return this.muzzleModType;
		}
	}

	// Token: 0x04009EA8 RID: 40616
	public EMuzzleType muzzleModType;

	// Token: 0x04009EA9 RID: 40617
	public float DurabilityBurnModificator = 1f;

	// Token: 0x04009EAA RID: 40618
	public float HeatFactor = 1f;

	// Token: 0x04009EAB RID: 40619
	public float CoolFactor = 1f;
}
