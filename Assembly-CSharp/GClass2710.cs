using System;
using EFT.Vaulting.Models;
using UnityEngine;

// Token: 0x0200164D RID: 5709
public class GClass2710 : GInterface298, IGridRootMoverModelDebug
{
	// Token: 0x17001C9D RID: 7325
	// (get) Token: 0x0600B55B RID: 46427 RVA: 0x001EFA29 File Offset: 0x001EDC29
	public float AbsoluteForwardVelocity
	{
		get
		{
			return this.Vector3_0.magnitude;
		}
	}

	// Token: 0x0600B55C RID: 46428 RVA: 0x001EFA36 File Offset: 0x001EDC36
	public GClass2710(Transform gridRoot)
	{
		this.Transform_0 = gridRoot;
	}

	// Token: 0x0600B55D RID: 46429 RVA: 0x0051EC4C File Offset: 0x0051CE4C
	public void RecalculateGridOffset(GStruct319 data)
	{
		this.Vector3_0 = this.method_0(data.PlayerRealForward, data.ForwardProjection);
		Vector3 localPosition = new Vector3(data.GridOffsetX, data.GridOffsetY, data.GridOffsetZ + this.Vector3_0.magnitude * data.OffsetFactor);
		this.Transform_0.localPosition = localPosition;
	}

	// Token: 0x0600B55E RID: 46430 RVA: 0x001EFA45 File Offset: 0x001EDC45
	public Vector3 method_0(Vector3 playerRealForward, Vector3 projection)
	{
		if (Vector3.Angle(playerRealForward, projection) > 0.1f)
		{
			return Vector3.zero;
		}
		return projection;
	}

	// Token: 0x04009137 RID: 37175
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04009138 RID: 37176
	[NonSerialized]
	public Vector3 Vector3_0;
}
