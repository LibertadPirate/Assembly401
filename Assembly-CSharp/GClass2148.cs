using System;

// Token: 0x020016EC RID: 5868
public class GClass2148 : GClass2146
{
	// Token: 0x0600B914 RID: 47380 RVA: 0x001F1AF1 File Offset: 0x001EFCF1
	public GClass2148(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600B915 RID: 47381 RVA: 0x001F1AFA File Offset: 0x001EFCFA
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
	}

	// Token: 0x0600B916 RID: 47382 RVA: 0x001F1B03 File Offset: 0x001EFD03
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		this.Ginterface319_0.PlayerAnimator.SetDoVault(false);
		this.Ginterface319_0.PlayerAnimator.SetIsVaulting(false);
	}
}
