using System;
using UnityEngine;

// Token: 0x02000753 RID: 1875
public class FirstPersonAuthority : StateMachineBehaviour
{
	// Token: 0x06003E43 RID: 15939 RVA: 0x001A0F24 File Offset: 0x0019F124
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		animator.SetLayerWeight(layerIndex, this.WeightCurve.Evaluate(stateInfo.normalizedTime));
	}

	// Token: 0x06003E44 RID: 15940 RVA: 0x001A0F3F File Offset: 0x0019F13F
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		animator.SetLayerWeight(layerIndex, this.WeightCurve.Evaluate(1f));
	}

	// Token: 0x040032A3 RID: 12963
	public AnimationCurve WeightCurve;
}
