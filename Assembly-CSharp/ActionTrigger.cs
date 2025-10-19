using System;
using UnityEngine;

// Token: 0x020000C1 RID: 193
public class ActionTrigger : MonoBehaviour
{
	// Token: 0x0600051D RID: 1309 RVA: 0x0027C218 File Offset: 0x0027A418
	public void Use()
	{
		this.State = !this.State;
		float normalizedTime = 1f - Mathf.Clamp01(this.Target.GetCurrentAnimatorStateInfo(this.Layer).normalizedTime);
		if (this.State)
		{
			this.Target.Play(this.StateTrueAnim, this.Layer, normalizedTime);
			return;
		}
		this.Target.Play(this.StateFalseAnim, this.Layer, normalizedTime);
	}

	// Token: 0x04000483 RID: 1155
	public bool State;

	// Token: 0x04000484 RID: 1156
	public Animator Target;

	// Token: 0x04000485 RID: 1157
	public string StateFalseAnim = "DoorClose";

	// Token: 0x04000486 RID: 1158
	public string StateTrueAnim = "DoorOpenDelegate";

	// Token: 0x04000487 RID: 1159
	public int Layer;
}
