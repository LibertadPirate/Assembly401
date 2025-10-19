using System;
using UnityEngine;

// Token: 0x0200077F RID: 1919
public class HideoutGameWorld : ClientLocalGameWorld
{
	// Token: 0x06003FC5 RID: 16325 RVA: 0x001A20BE File Offset: 0x001A02BE
	public override void BallisticsTick(float dt)
	{
		if (base.SharedBallisticsCalculator != null && base.SharedBallisticsCalculator.ActiveShotsCount > 0)
		{
			Physics.SyncTransforms();
		}
		base.BallisticsTick(dt);
	}

	// Token: 0x06003FC6 RID: 16326 RVA: 0x001A20E2 File Offset: 0x001A02E2
	public override void vmethod_1(float dt)
	{
	}
}
