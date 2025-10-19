using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000109 RID: 265
[Serializable]
public class NavPoint
{
	// Token: 0x06000720 RID: 1824 RVA: 0x0017A29A File Offset: 0x0017849A
	public NavPoint(int id, Vector3 pos)
	{
		this.Id = id;
		this.Pos = pos;
	}

	// Token: 0x06000721 RID: 1825 RVA: 0x0017A2C2 File Offset: 0x001784C2
	public void AddEdge(NavEdge navEdge)
	{
		this.Edges.Add(navEdge);
	}

	// Token: 0x04000652 RID: 1618
	public int Id;

	// Token: 0x04000653 RID: 1619
	public int AreaId;

	// Token: 0x04000654 RID: 1620
	public bool IsValid = true;

	// Token: 0x04000655 RID: 1621
	public Vector3 Pos;

	// Token: 0x04000656 RID: 1622
	[NonSerialized]
	public HashSet<NavEdge> Edges = new HashSet<NavEdge>();
}
