using System;
using UnityEngine;

// Token: 0x02000789 RID: 1929
[Serializable]
public class FastLActionStateBehaviour : GClass1328
{
	// Token: 0x170009FB RID: 2555
	// (get) Token: 0x06004002 RID: 16386 RVA: 0x001A246A File Offset: 0x001A066A
	public LActionState.GClass915 GClass915_0
	{
		get
		{
			if (this.Context == null)
			{
				this.Context = new LActionState.GClass915(this.LayerWeight, this.StartTreshold);
			}
			return this.Context;
		}
	}

	// Token: 0x06004003 RID: 16387 RVA: 0x0036C148 File Offset: 0x0036A348
	public override GClass1328 Clone()
	{
		return new FastLActionStateBehaviour
		{
			StartTreshold = this.StartTreshold,
			LayerWeight = new AnimationCurve(this.LayerWeight.keys),
			LayerWeight = 
			{
				postWrapMode = this.LayerWeight.postWrapMode,
				preWrapMode = this.LayerWeight.preWrapMode
			}
		};
	}

	// Token: 0x06004004 RID: 16388 RVA: 0x001A2491 File Offset: 0x001A0691
	public override void OnStateEnter(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
		this.GClass915_0.OnStateEnter(fastAnimatorProcessor, layerInfo, layerIndex);
	}

	// Token: 0x06004005 RID: 16389 RVA: 0x001A24A6 File Offset: 0x001A06A6
	public override void OnStateUpdate(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
		this.GClass915_0.OnStateUpdate(fastAnimatorProcessor, layerInfo, layerIndex);
	}

	// Token: 0x06004006 RID: 16390 RVA: 0x001A24BB File Offset: 0x001A06BB
	public override void OnStateExit(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
		this.GClass915_0.OnStateExit(fastAnimatorProcessor, layerInfo, layerIndex);
	}

	// Token: 0x04003422 RID: 13346
	public float StartTreshold;

	// Token: 0x04003423 RID: 13347
	public AnimationCurve LayerWeight;

	// Token: 0x04003424 RID: 13348
	[NonSerialized]
	public LActionState.GClass915 Context;
}
