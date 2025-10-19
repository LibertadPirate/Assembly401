using System;
using System.Runtime.CompilerServices;

// Token: 0x020011D3 RID: 4563
public struct GStruct278 : GInterface217<GStruct278>
{
	// Token: 0x170015BD RID: 5565
	// (get) Token: 0x06008F19 RID: 36633 RVA: 0x001D7D9F File Offset: 0x001D5F9F
	// (set) Token: 0x06008F1A RID: 36634 RVA: 0x001D7DA7 File Offset: 0x001D5FA7
	public GInterface217<GStruct278> Nested { readonly get; set; }

	// Token: 0x040076D5 RID: 30421
	public string WeaponId;

	// Token: 0x040076D6 RID: 30422
	public float LastShotTime;

	// Token: 0x040076D7 RID: 30423
	public float LastOverheat;

	// Token: 0x040076D8 RID: 30424
	public bool SlideOnOverheatReached;

	// Token: 0x040076D9 RID: 30425
	[CompilerGenerated]
	[NonSerialized]
	public GInterface217<GStruct278> Ginterface217_0;
}
