using System;
using System.Runtime.CompilerServices;
using EFT.Interactive;

// Token: 0x02000F69 RID: 3945
public struct GStruct167 : GInterface217<GStruct167>
{
	// Token: 0x17001232 RID: 4658
	// (get) Token: 0x06007C00 RID: 31744 RVA: 0x001CAE90 File Offset: 0x001C9090
	// (set) Token: 0x06007C01 RID: 31745 RVA: 0x001CAE98 File Offset: 0x001C9098
	public GInterface217<GStruct167> Nested { readonly get; set; }

	// Token: 0x04006842 RID: 26690
	public int NetId;

	// Token: 0x04006843 RID: 26691
	public Turnable.EState State;

	// Token: 0x04006844 RID: 26692
	[CompilerGenerated]
	[NonSerialized]
	public GInterface217<GStruct167> Ginterface217_0;
}
