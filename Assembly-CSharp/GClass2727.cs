using System;
using UnityEngine;

// Token: 0x0200167D RID: 5757
public class GClass2727 : GInterface306
{
	// Token: 0x0600B68A RID: 46730 RVA: 0x001F03C7 File Offset: 0x001EE5C7
	public GClass2727(IAnimator animator)
	{
		this.Ianimator_0 = animator;
	}

	// Token: 0x0600B68B RID: 46731 RVA: 0x001F03F6 File Offset: 0x001EE5F6
	public void ShowInteraction(byte interactionIndex)
	{
		this.Ianimator_0.SetBool(this.Int_1, true);
		this.Ianimator_0.SetInteger(this.Int_2, (int)interactionIndex);
	}

	// Token: 0x0600B68C RID: 46732 RVA: 0x001F041C File Offset: 0x001EE61C
	public void StopInteraction()
	{
		this.Ianimator_0.SetBool(this.Int_1, false);
	}

	// Token: 0x0600B68D RID: 46733 RVA: 0x001F0430 File Offset: 0x001EE630
	public void ResetInteraction()
	{
		this.Ianimator_0.SetBool(this.Int_1, false);
		this.Ianimator_0.Play("Idle", 20, 0f);
	}

	// Token: 0x0600B68E RID: 46734 RVA: 0x001F045B File Offset: 0x001EE65B
	public void Dispose()
	{
	}

	// Token: 0x04009297 RID: 37527
	[NonSerialized]
	public const int Int_0 = 20;

	// Token: 0x04009298 RID: 37528
	[NonSerialized]
	public const string String_0 = "Idle";

	// Token: 0x04009299 RID: 37529
	[NonSerialized]
	public int Int_1 = Animator.StringToHash("IsInteraction");

	// Token: 0x0400929A RID: 37530
	[NonSerialized]
	public int Int_2 = Animator.StringToHash("InteractionIndex");

	// Token: 0x0400929B RID: 37531
	[NonSerialized]
	public IAnimator Ianimator_0;
}
