using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020001D0 RID: 464
public class GClass401
{
	// Token: 0x17000281 RID: 641
	// (get) Token: 0x06000A96 RID: 2710 RVA: 0x0017CA4E File Offset: 0x0017AC4E
	// (set) Token: 0x06000A97 RID: 2711 RVA: 0x0017CA56 File Offset: 0x0017AC56
	public HashSet<GClass367> _searchBeforeHide { get; set; }

	// Token: 0x06000A98 RID: 2712 RVA: 0x0017CA5F File Offset: 0x0017AC5F
	public GClass401(GClass367 MaxPoint, List<GClass367> AllSavePoints, Vector3 CenterSearch, HashSet<GClass367> SearchBeforeHide)
	{
		this.MaxPoint = MaxPoint;
		this.AllSavePoints = AllSavePoints;
		this.CenterSearch = CenterSearch;
		this._searchBeforeHide = SearchBeforeHide;
	}

	// Token: 0x040008C2 RID: 2242
	public GClass367 MaxPoint;

	// Token: 0x040008C3 RID: 2243
	public List<GClass367> AllSavePoints;

	// Token: 0x040008C4 RID: 2244
	public Vector3 CenterSearch;

	// Token: 0x040008C5 RID: 2245
	[CompilerGenerated]
	[NonSerialized]
	public HashSet<GClass367> HashSet_0;
}
