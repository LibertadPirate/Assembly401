using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D6B RID: 3435
public abstract class GClass1445
{
	// Token: 0x0600692F RID: 26927 RVA: 0x001BE0DC File Offset: 0x001BC2DC
	public static IAnimator CreateAnimator(Animator animator)
	{
		return GClass1446.Create(animator);
	}

	// Token: 0x06006930 RID: 26928 RVA: 0x001BE0E4 File Offset: 0x001BC2E4
	public static IAnimator CreateAnimator(FastAnimatorControllerClass fastAnimatorController, Dictionary<int, GClass1448> computedNodes = null, Transform rootBone = null, GInterface123 playableAnimator = null)
	{
		return new FastAnimatorProcessorClass(fastAnimatorController, computedNodes, rootBone, playableAnimator);
	}
}
