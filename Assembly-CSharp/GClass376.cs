using System;
using UnityEngine;

// Token: 0x020000FC RID: 252
public class GClass376
{
	// Token: 0x060006CD RID: 1741 RVA: 0x00179F84 File Offset: 0x00178184
	public GClass376(NavPoint key, GClass374 aIPointsCounterSegment)
	{
		this.Point = key;
		this.Segment = aIPointsCounterSegment;
	}

	// Token: 0x060006CE RID: 1742 RVA: 0x00179F9A File Offset: 0x0017819A
	public Vector3 GetDirection()
	{
		return this.Segment.GetOther(this.Point).Pos - this.Point.Pos;
	}

	// Token: 0x060006CF RID: 1743 RVA: 0x00281470 File Offset: 0x0027F670
	public float GetSDist()
	{
		return (this.Segment.P1.Pos - this.Segment.P2.Pos).sqrMagnitude;
	}

	// Token: 0x060006D0 RID: 1744 RVA: 0x00179FC2 File Offset: 0x001781C2
	public bool CreatedPoint(GClass392 np1)
	{
		return this.Segment.CreatedPoint(np1);
	}

	// Token: 0x04000616 RID: 1558
	public NavPoint Point;

	// Token: 0x04000617 RID: 1559
	public GClass374 Segment;
}
