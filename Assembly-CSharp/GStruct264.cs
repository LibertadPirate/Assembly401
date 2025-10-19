using System;
using System.Runtime.CompilerServices;

// Token: 0x020011C4 RID: 4548
public struct GStruct264 : GInterface217<GStruct264>
{
	// Token: 0x170015B5 RID: 5557
	// (get) Token: 0x06008EFC RID: 36604 RVA: 0x001D7C72 File Offset: 0x001D5E72
	// (set) Token: 0x06008EFD RID: 36605 RVA: 0x001D7C7A File Offset: 0x001D5E7A
	public GInterface217<GStruct264> Nested { readonly get; set; }

	// Token: 0x040076A5 RID: 30373
	public string TraderId;

	// Token: 0x040076A6 RID: 30374
	public double Standing;

	// Token: 0x040076A7 RID: 30375
	[CompilerGenerated]
	[NonSerialized]
	public GInterface217<GStruct264> Ginterface217_0;
}
