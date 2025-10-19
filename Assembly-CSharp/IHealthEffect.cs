using System;
using System.Collections.Generic;
using EFT.HealthSystem;
using EFT.InventoryLogic;

// Token: 0x020018D1 RID: 6353
public interface IHealthEffect : GInterface392
{
	// Token: 0x17001FD5 RID: 8149
	// (get) Token: 0x0600C64F RID: 50767
	float UseTime { get; }

	// Token: 0x17001FD6 RID: 8150
	// (get) Token: 0x0600C650 RID: 50768
	KeyValuePair<EBodyPart, float>[] BodyPartTimeMults { get; }

	// Token: 0x17001FD7 RID: 8151
	// (get) Token: 0x0600C651 RID: 50769
	Dictionary<EHealthFactorType, GClass1444> HealthEffects { get; }

	// Token: 0x17001FD8 RID: 8152
	// (get) Token: 0x0600C652 RID: 50770
	Dictionary<EDamageEffectType, GClass1443> DamageEffects { get; }
}
