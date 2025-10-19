using System;
using EFT;
using UnityEngine;

// Token: 0x02000759 RID: 1881
public class SpecialAnimationBehaviour : StateMachineBehaviour
{
	// Token: 0x06003E6F RID: 15983 RVA: 0x001A125A File Offset: 0x0019F45A
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		this.bool_0 = false;
	}

	// Token: 0x06003E70 RID: 15984 RVA: 0x001A1263 File Offset: 0x0019F463
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (this.bool_0)
		{
			return;
		}
		this.bool_0 = true;
	}

	// Token: 0x06003E71 RID: 15985 RVA: 0x001A1275 File Offset: 0x0019F475
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (this.TresholdTime >= 1f)
		{
			return;
		}
		if (stateInfo.normalizedTime > this.TresholdTime)
		{
			this.OnStateExit(animator, stateInfo, layerIndex);
		}
	}

	// Token: 0x040032C9 RID: 13001
	public IKSettings IKDisable;

	// Token: 0x040032CA RID: 13002
	public bool EnableSpecialAnimation = true;

	// Token: 0x040032CB RID: 13003
	public float TresholdTime = 1f;

	// Token: 0x040032CC RID: 13004
	public bool LeftArmReverseSnatching;

	// Token: 0x040032CD RID: 13005
	private bool bool_0;

	// Token: 0x040032CE RID: 13006
	public Player Player;
}
