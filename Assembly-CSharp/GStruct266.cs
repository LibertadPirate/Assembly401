using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x020011C6 RID: 4550
public struct GStruct266 : GInterface217<GStruct266>
{
	// Token: 0x170015B7 RID: 5559
	// (get) Token: 0x06008F00 RID: 36608 RVA: 0x001D7C94 File Offset: 0x001D5E94
	// (set) Token: 0x06008F01 RID: 36609 RVA: 0x001D7C9C File Offset: 0x001D5E9C
	public GInterface217<GStruct266> Nested { readonly get; set; }

	// Token: 0x040076AA RID: 30378
	public bool IsEncoded;

	// Token: 0x040076AB RID: 30379
	public RadioTransmitterStatus Status;

	// Token: 0x040076AC RID: 30380
	public bool IsAggressor;

	// Token: 0x040076AD RID: 30381
	[CompilerGenerated]
	[NonSerialized]
	public GInterface217<GStruct266> Ginterface217_0;
}
