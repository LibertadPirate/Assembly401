using System;
using EFT.HealthSystem;

// Token: 0x0200186D RID: 6253
public interface GInterface381
{
	// Token: 0x17001F2D RID: 7981
	// (get) Token: 0x0600C3A9 RID: 50089
	ValueStruct Hydration { get; }

	// Token: 0x17001F2E RID: 7982
	// (get) Token: 0x0600C3AA RID: 50090
	ValueStruct Energy { get; }

	// Token: 0x17001F2F RID: 7983
	// (get) Token: 0x0600C3AB RID: 50091
	ValueStruct Temperature { get; }

	// Token: 0x17001F30 RID: 7984
	// (get) Token: 0x0600C3AC RID: 50092
	ValueStruct Poison { get; }

	// Token: 0x0600C3AD RID: 50093
	ValueStruct GetBodyPartHealth(EBodyPart bodyPart, bool rounded = false);
}
