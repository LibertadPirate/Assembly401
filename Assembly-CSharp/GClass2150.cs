using System;
using Comfort.Common;

// Token: 0x020016EA RID: 5866
public class GClass2150 : GClass2149
{
	// Token: 0x0600B90F RID: 47375 RVA: 0x001F1A4C File Offset: 0x001EFC4C
	public GClass2150(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600B910 RID: 47376 RVA: 0x001F1A55 File Offset: 0x001EFC55
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		if (this.Ginterface319_0.PlayerAnimator.GetVaultingHeight() > Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.VaultSettings.MaxWithoutHandHeight)
		{
			this.Ginterface319_0.ObservedDisableLeftStanceAnim();
		}
	}

	// Token: 0x0600B911 RID: 47377 RVA: 0x001F1A94 File Offset: 0x001EFC94
	public override void Exit(bool toSameState)
	{
		this.Ginterface319_0.PlayerAnimator.SetDoClimb(false);
		this.Ginterface319_0.PlayerAnimator.SetIsVaulting(false);
		this.Ginterface319_0.ObservedSetAnimatorLeftStanceToCacheValue();
		base.Exit(toSameState);
	}
}
