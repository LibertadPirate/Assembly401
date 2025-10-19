using System;
using UnityEngine;

// Token: 0x02000750 RID: 1872
public class Authority : StateMachineBehaviour, IStateBehaviour
{
	// Token: 0x06003E3B RID: 15931 RVA: 0x001A0E80 File Offset: 0x0019F080
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (this.PlayerBones == null)
		{
			this.PlayerBones = animator.gameObject.GetComponent<PlayerBones>();
		}
	}

	// Token: 0x04003298 RID: 12952
	public PlayerBones PlayerBones;
}
