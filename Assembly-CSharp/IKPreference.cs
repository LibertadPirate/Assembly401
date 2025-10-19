using System;
using RootMotion.FinalIK;
using UnityEngine;

// Token: 0x02000786 RID: 1926
public class IKPreference : StateMachineBehaviour
{
	// Token: 0x06003FEE RID: 16366 RVA: 0x0036BB14 File Offset: 0x00369D14
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (this.footIKs.Length == 0)
		{
			this.method_0(animator);
		}
		LimbIK[] array = this.footIKs;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = this.IKEnabledEnter;
		}
	}

	// Token: 0x06003FEF RID: 16367 RVA: 0x0036BB54 File Offset: 0x00369D54
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (this.footIKs.Length == 0)
		{
			this.method_0(animator);
		}
		LimbIK[] array = this.footIKs;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = this.IKEnabledExit;
		}
	}

	// Token: 0x06003FF0 RID: 16368 RVA: 0x001A22F7 File Offset: 0x001A04F7
	public void method_0(Animator animator)
	{
		this.footIKs = animator.gameObject.GetComponentsInChildren<LimbIK>();
	}

	// Token: 0x04003416 RID: 13334
	public LimbIK[] footIKs = new LimbIK[0];

	// Token: 0x04003417 RID: 13335
	public bool IKEnabledEnter;

	// Token: 0x04003418 RID: 13336
	public bool IKEnabledExit;
}
