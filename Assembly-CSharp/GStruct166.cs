using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Interactive;

// Token: 0x02000F68 RID: 3944
public struct GStruct166 : GInterface217<GStruct166>
{
	// Token: 0x17001231 RID: 4657
	// (get) Token: 0x06007BFE RID: 31742 RVA: 0x001CAE7F File Offset: 0x001C907F
	// (set) Token: 0x06007BFF RID: 31743 RVA: 0x001CAE87 File Offset: 0x001C9087
	public GInterface217<GStruct166> Nested { readonly get; set; }

	// Token: 0x0400683D RID: 26685
	public string PointName;

	// Token: 0x0400683E RID: 26686
	public EExfiltrationStatus Command;

	// Token: 0x0400683F RID: 26687
	public List<string> QueuedPlayers;

	// Token: 0x04006840 RID: 26688
	public bool ItemTransferred;

	// Token: 0x04006841 RID: 26689
	[CompilerGenerated]
	[NonSerialized]
	public GInterface217<GStruct166> Ginterface217_0;
}
