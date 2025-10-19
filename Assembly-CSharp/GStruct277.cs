using System;
using System.Runtime.CompilerServices;

// Token: 0x020011D2 RID: 4562
public struct GStruct277 : GInterface217<GStruct277>
{
	// Token: 0x170015BC RID: 5564
	// (get) Token: 0x06008F17 RID: 36631 RVA: 0x001D7D8E File Offset: 0x001D5F8E
	// (set) Token: 0x06008F18 RID: 36632 RVA: 0x001D7D96 File Offset: 0x001D5F96
	public GInterface217<GStruct277> Nested { readonly get; set; }

	// Token: 0x040076D2 RID: 30418
	public uint CallbackId;

	// Token: 0x040076D3 RID: 30419
	public string Error;

	// Token: 0x040076D4 RID: 30420
	[CompilerGenerated]
	[NonSerialized]
	public GInterface217<GStruct277> Ginterface217_0;
}
