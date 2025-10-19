using System;
using UnityEngine;

// Token: 0x020017FF RID: 6143
public struct GStruct384
{
	// Token: 0x0600C1C2 RID: 49602 RVA: 0x001F8852 File Offset: 0x001F6A52
	public override string ToString()
	{
		return string.Format("ShotPosition: {0}, ShotForward: {1}", this.ShotPosition, this.ShotForward);
	}

	// Token: 0x0400999D RID: 39325
	public bool HasCriticalData;

	// Token: 0x0400999E RID: 39326
	public Vector3 ShotPosition;

	// Token: 0x0400999F RID: 39327
	public Vector3 ShotForward;
}
