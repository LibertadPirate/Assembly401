using System;
using EFT;
using UnityEngine;

// Token: 0x02000751 RID: 1873
public class AuthorityBlendValue : StateMachineBehaviour
{
	// Token: 0x06003E3D RID: 15933 RVA: 0x00365F28 File Offset: 0x00364128
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (this.Blender == null)
		{
			return;
		}
		this.Blender.Speed = this.Speed;
		this.Blender.Target = this.Target;
		this.Temporary_Right_Hand_Copy.Speed = this.Speed;
		this.Temporary_Right_Hand_Copy.Target = (float)(this.RightHand ? 1 : 0);
	}

	// Token: 0x04003299 RID: 12953
	[HideInInspector]
	public Player.ValueBlender Blender;

	// Token: 0x0400329A RID: 12954
	[HideInInspector]
	public Player.ValueBlender Temporary_Right_Hand_Copy;

	// Token: 0x0400329B RID: 12955
	public float Speed = 4f;

	// Token: 0x0400329C RID: 12956
	public float Target = 1f;

	// Token: 0x0400329D RID: 12957
	public bool RightHand;
}
