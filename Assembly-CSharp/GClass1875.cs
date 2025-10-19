using System;
using UnityEngine;

// Token: 0x02000FE8 RID: 4072
public class GClass1875
{
	// Token: 0x06007E51 RID: 32337 RVA: 0x001CC4F3 File Offset: 0x001CA6F3
	public GClass1875(Vector3 position, float radius, float radiusSqr, float startTime = -1f, float duration = -1f)
	{
		this.Position = position;
		this.Radius = radius;
		this.RadiusSqr = radiusSqr;
		this.StartTime = startTime;
		this.Duration = duration;
	}

	// Token: 0x04006AF4 RID: 27380
	public Vector3 Position;

	// Token: 0x04006AF5 RID: 27381
	public float Radius;

	// Token: 0x04006AF6 RID: 27382
	public float RadiusSqr;

	// Token: 0x04006AF7 RID: 27383
	public float StartTime;

	// Token: 0x04006AF8 RID: 27384
	public float Duration;
}
