using System;
using UnityEngine;

// Token: 0x0200062B RID: 1579
public class GClass1329 : GClass1328
{
	// Token: 0x06003547 RID: 13639 RVA: 0x0019A350 File Offset: 0x00198550
	public override void OnStateEnter(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
		base.OnStateEnter(fastAnimatorProcessor, layerInfo, layerIndex);
		Debug.LogFormat("[frame:{0}] [name:{1}]-OnStateEnter [nt {2}]", new object[]
		{
			Time.frameCount,
			this.Name,
			layerInfo.normalizedTime
		});
	}

	// Token: 0x06003548 RID: 13640 RVA: 0x0019A38F File Offset: 0x0019858F
	public override void OnStateExit(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
		base.OnStateExit(fastAnimatorProcessor, layerInfo, layerIndex);
		Debug.LogFormat("[frame:{0}] [name:{1}]-OnStateExit [nt {2}]", new object[]
		{
			Time.frameCount,
			this.Name,
			layerInfo.normalizedTime
		});
	}

	// Token: 0x04002951 RID: 10577
	public string Name;
}
