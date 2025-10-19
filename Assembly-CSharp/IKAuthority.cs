using System;
using UnityEngine;

// Token: 0x02000755 RID: 1877
public class IKAuthority : Authority
{
	// Token: 0x06003E5A RID: 15962 RVA: 0x001A10FB File Offset: 0x0019F2FB
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		base.OnStateEnter(animator, stateInfo, layerIndex);
		this.PlayerBones.IKTransit(PlayerBones.ETransitionType.In, this.Speed);
		this.bool_0 = false;
	}

	// Token: 0x06003E5B RID: 15963 RVA: 0x00366258 File Offset: 0x00364458
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (!this.bool_0 && this.Exit)
		{
			int shortNameHash = animator.GetNextAnimatorStateInfo(0).shortNameHash;
			if (shortNameHash != 0 && shortNameHash != stateInfo.shortNameHash)
			{
				this.PlayerBones.IKTransit(PlayerBones.ETransitionType.Out, this.Speed);
				this.bool_0 = true;
			}
			return;
		}
	}

	// Token: 0x06003E5C RID: 15964 RVA: 0x001A111F File Offset: 0x0019F31F
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (!this.bool_0 && this.Exit)
		{
			this.PlayerBones.IKTransit(PlayerBones.ETransitionType.Out, this.Speed);
			this.bool_0 = true;
			return;
		}
	}

	// Token: 0x040032AC RID: 12972
	public bool Exit = true;

	// Token: 0x040032AD RID: 12973
	public float Speed = 4f;

	// Token: 0x040032AE RID: 12974
	private bool bool_0;
}
