using System;
using System.Runtime.CompilerServices;

// Token: 0x020011CB RID: 4555
public struct GStruct270 : GInterface217<GStruct270>
{
	// Token: 0x170015BA RID: 5562
	// (get) Token: 0x06008F0F RID: 36623 RVA: 0x001D7D45 File Offset: 0x001D5F45
	// (set) Token: 0x06008F10 RID: 36624 RVA: 0x001D7D4D File Offset: 0x001D5F4D
	public GInterface217<GStruct270> Nested { readonly get; set; }

	// Token: 0x06008F11 RID: 36625 RVA: 0x004A6970 File Offset: 0x004A4B70
	public override string ToString()
	{
		string text = (this.Nested == null) ? "" : "\n";
		return string.Format("{0}, {1}-->{2}: {3}", new object[]
		{
			this.ProgressData,
			text,
			"Nested",
			this.Nested
		});
	}

	// Token: 0x040076B7 RID: 30391
	public GStruct273 ProgressData;

	// Token: 0x040076B8 RID: 30392
	[CompilerGenerated]
	[NonSerialized]
	public GInterface217<GStruct270> Ginterface217_0;
}
