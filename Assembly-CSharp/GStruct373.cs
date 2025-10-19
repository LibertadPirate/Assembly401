using System;
using UnityEngine;

// Token: 0x020017F3 RID: 6131
public struct GStruct373
{
	// Token: 0x0600C1AD RID: 49581 RVA: 0x0053FA68 File Offset: 0x0053DC68
	public override string ToString()
	{
		return string.Format("StartOneShotFire: {0}, WasShot: {1}, ShotPosition: {2}, ShotForward: {3}", new object[]
		{
			this.StartOneShotFire,
			this.WasShot,
			this.ShotPosition,
			this.ShotForward
		});
	}

	// Token: 0x0400995E RID: 39262
	public bool StartOneShotFire;

	// Token: 0x0400995F RID: 39263
	public bool WasShot;

	// Token: 0x04009960 RID: 39264
	public Vector3 ShotPosition;

	// Token: 0x04009961 RID: 39265
	public Vector3 ShotForward;
}
