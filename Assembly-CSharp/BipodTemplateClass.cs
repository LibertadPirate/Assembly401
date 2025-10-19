using System;
using UnityEngine;

// Token: 0x0200196F RID: 6511
public class BipodTemplateClass : FunctionalModTemplateClass
{
	// Token: 0x04009D90 RID: 40336
	public float BipodRecoilMultiplier = 0.2f;

	// Token: 0x04009D91 RID: 40337
	public float BipodReturnHandSpeedMultiplier = 1f;

	// Token: 0x04009D92 RID: 40338
	public float BipodCameraSnapMultiplier = 1f;

	// Token: 0x04009D93 RID: 40339
	public float BipodOutOfStaminaBreathMultiplier = 0.1f;

	// Token: 0x04009D94 RID: 40340
	public Vector2 PitchLimitProneBipod = new Vector2(-10f, 10f);

	// Token: 0x04009D95 RID: 40341
	public Vector2 YawLimitProneBipod = new Vector2(-10f, 10f);
}
