using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000136 RID: 310
public class GClass27 : GClass26
{
	// Token: 0x0600085B RID: 2139 RVA: 0x0017AE73 File Offset: 0x00179073
	public GClass27(Vector3? p)
	{
		this.PointToShoot = p;
	}

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x0600085C RID: 2140 RVA: 0x0017AE82 File Offset: 0x00179082
	// (set) Token: 0x0600085D RID: 2141 RVA: 0x0017AE8A File Offset: 0x0017908A
	public Vector3? PointToShoot { get; set; }

	// Token: 0x04000770 RID: 1904
	[CompilerGenerated]
	[NonSerialized]
	public Vector3? Nullable_0;
}
