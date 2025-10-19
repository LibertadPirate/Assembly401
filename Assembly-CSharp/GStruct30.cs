using System;
using UnityEngine;

// Token: 0x020005E3 RID: 1507
public struct GStruct30
{
	// Token: 0x0600311F RID: 12575 RVA: 0x001975DC File Offset: 0x001957DC
	public GStruct30(int mask, QueryTriggerInteraction queryTriggerInteraction, Vector3 center, Vector3 size, Quaternion orientation)
	{
		this.Mask = mask;
		this.QueryTriggerInteraction = queryTriggerInteraction;
		this.Center = center;
		this.Size = size;
		this.Orientation = orientation;
	}

	// Token: 0x040026C9 RID: 9929
	public int Mask;

	// Token: 0x040026CA RID: 9930
	public QueryTriggerInteraction QueryTriggerInteraction;

	// Token: 0x040026CB RID: 9931
	public Vector3 Center;

	// Token: 0x040026CC RID: 9932
	public Vector3 Size;

	// Token: 0x040026CD RID: 9933
	public Quaternion Orientation;
}
