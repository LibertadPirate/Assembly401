using System;
using UnityEngine;

// Token: 0x02000471 RID: 1137
public class GClass585
{
	// Token: 0x0600252C RID: 9516 RVA: 0x0018F9FB File Offset: 0x0018DBFB
	public GClass585(Vector3 p, float lifeTime)
	{
		this.Point = p;
		this.Float_0 = Time.time + lifeTime;
	}

	// Token: 0x0600252D RID: 9517 RVA: 0x0018FA17 File Offset: 0x0018DC17
	public bool IsAlive()
	{
		return Time.time < this.Float_0;
	}

	// Token: 0x04001A52 RID: 6738
	public Vector3 Point;

	// Token: 0x04001A53 RID: 6739
	[NonSerialized]
	public float Float_0;
}
