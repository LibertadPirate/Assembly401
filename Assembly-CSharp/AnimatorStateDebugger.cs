using System;
using UnityEngine;

// Token: 0x0200062C RID: 1580
[GAttribute19(typeof(GClass1333))]
public class AnimatorStateDebugger : StateMachineBehaviour
{
	// Token: 0x0600354A RID: 13642 RVA: 0x0019A3D6 File Offset: 0x001985D6
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		base.OnStateEnter(animator, stateInfo, layerIndex);
		Debug.LogFormat("[frame:{0}] [name:{1}]-OnStateEnter [nt {2}]", new object[]
		{
			Time.frameCount,
			this.Name,
			stateInfo.normalizedTime
		});
	}

	// Token: 0x0600354B RID: 13643 RVA: 0x0019A416 File Offset: 0x00198616
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		base.OnStateExit(animator, stateInfo, layerIndex);
		Debug.LogFormat("[frame:{0}] [name:{1}]-OnStateExit [nt {2}]", new object[]
		{
			Time.frameCount,
			this.Name,
			stateInfo.normalizedTime
		});
	}

	// Token: 0x0600354C RID: 13644 RVA: 0x0019A456 File Offset: 0x00198656
	public override void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
	{
		base.OnStateMachineEnter(animator, stateMachinePathHash);
		Debug.LogFormat("[frame:{0}] [name:{1}]-OnStateMachineEnter", new object[]
		{
			Time.frameCount,
			this.Name
		});
	}

	// Token: 0x0600354D RID: 13645 RVA: 0x0019A486 File Offset: 0x00198686
	public override void OnStateMachineExit(Animator animator, int stateMachinePathHash)
	{
		base.OnStateMachineExit(animator, stateMachinePathHash);
		Debug.LogFormat("[frame:{0}] [name:{1}]-OnStateMachineExit", new object[]
		{
			Time.frameCount,
			this.Name
		});
	}

	// Token: 0x04002952 RID: 10578
	public string Name;
}
