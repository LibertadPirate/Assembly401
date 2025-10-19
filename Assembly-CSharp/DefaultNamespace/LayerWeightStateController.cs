using System;
using UnityEngine;

namespace DefaultNamespace
{
	// Token: 0x020009E8 RID: 2536
	[GAttribute18]
	public class LayerWeightStateController : StateMachineBehaviour, IStateBehaviour
	{
		// Token: 0x060052CE RID: 21198 RVA: 0x001AF3E8 File Offset: 0x001AD5E8
		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			this.method_0(animator);
			animator.SetLayerWeight(2, this.StartValue);
		}

		// Token: 0x060052CF RID: 21199 RVA: 0x003D60FC File Offset: 0x003D42FC
		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			this.method_0(animator);
			float weight = this.LayerWeight.Evaluate(stateInfo.normalizedTime);
			animator.SetLayerWeight(2, weight);
		}

		// Token: 0x060052D0 RID: 21200 RVA: 0x001AF3FE File Offset: 0x001AD5FE
		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			this.method_0(animator);
			animator.SetLayerWeight(2, this.EndValue);
		}

		// Token: 0x060052D1 RID: 21201 RVA: 0x001AF414 File Offset: 0x001AD614
		public void method_0(Animator animator)
		{
			if (this.gclass1446_0 == null)
			{
				this.gclass1446_0 = GClass1446.Create();
			}
			this.gclass1446_0.SetAnimator(animator);
		}

		// Token: 0x0400495E RID: 18782
		public float StartValue;

		// Token: 0x0400495F RID: 18783
		public float EndValue;

		// Token: 0x04004960 RID: 18784
		public AnimationCurve LayerWeight;

		// Token: 0x04004961 RID: 18785
		private GClass1446 gclass1446_0;
	}
}
