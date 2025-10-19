using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000F6A RID: 3946
public struct GStruct168 : GInterface217<GStruct168>
{
	// Token: 0x17001233 RID: 4659
	// (get) Token: 0x06007C02 RID: 31746 RVA: 0x001CAEA1 File Offset: 0x001C90A1
	// (set) Token: 0x06007C03 RID: 31747 RVA: 0x001CAEA9 File Offset: 0x001C90A9
	public GInterface217<GStruct168> Nested { readonly get; set; }

	// Token: 0x04006845 RID: 26693
	public int NetId;

	// Token: 0x04006846 RID: 26694
	public Vector3 HitPosition;

	// Token: 0x04006847 RID: 26695
	[CompilerGenerated]
	[NonSerialized]
	public GInterface217<GStruct168> Ginterface217_0;
}
