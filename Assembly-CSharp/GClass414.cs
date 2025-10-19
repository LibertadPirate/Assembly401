using System;
using UnityEngine;

// Token: 0x02000228 RID: 552
public class GClass414
{
	// Token: 0x17000361 RID: 865
	// (get) Token: 0x06000D4B RID: 3403 RVA: 0x0017E666 File Offset: 0x0017C866
	public Vector3 Position
	{
		get
		{
			return this.Point.Position;
		}
	}

	// Token: 0x06000D4C RID: 3404 RVA: 0x0017E673 File Offset: 0x0017C873
	public GClass414(GroupPoint point, NavTriangle triangle)
	{
		this.Point = point;
		this.Triangle = triangle;
	}

	// Token: 0x04000B81 RID: 2945
	public GroupPoint Point;

	// Token: 0x04000B82 RID: 2946
	public NavTriangle Triangle;
}
