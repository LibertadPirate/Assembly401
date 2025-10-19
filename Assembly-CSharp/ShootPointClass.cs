using System;
using UnityEngine;

// Token: 0x02000112 RID: 274
public class ShootPointClass
{
	// Token: 0x06000750 RID: 1872 RVA: 0x0017A49C File Offset: 0x0017869C
	public ShootPointClass(Vector3 point, float distCoef = 1f)
	{
		this.Point = point;
		this.DistCoef = distCoef;
	}

	// Token: 0x0400068B RID: 1675
	public float DistCoef;

	// Token: 0x0400068C RID: 1676
	public Vector3 Point;
}
