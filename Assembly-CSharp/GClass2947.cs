using System;
using EFT;

// Token: 0x020017DD RID: 6109
public class GClass2947 : GClass2905<GClass2884, GInterface320>
{
	// Token: 0x0600C177 RID: 49527 RVA: 0x001F84B3 File Offset: 0x001F66B3
	public static GClass2947 CreateInstance()
	{
		return new GClass2947();
	}

	// Token: 0x0600C178 RID: 49528 RVA: 0x0053F278 File Offset: 0x0053D478
	public override GInterface320 Start(GClass2884 input)
	{
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(input.CanReload);
		this.BaseAnimationHandsController_0.HandsAnimator.SetActiveParam(input.Active, true);
		if (input.ResetLeftHand)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		}
		this.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(input.ShellsInWeapon);
		this.BaseAnimationHandsController_0.HandsAnimator.SetInventory(input.InInventory);
		this.BaseAnimationHandsController_0.HandsAnimator.SetMagInWeapon(input.MagInWeapon);
		return GStruct333.CompletedInstance();
	}

	// Token: 0x0600C179 RID: 49529 RVA: 0x001F84BA File Offset: 0x001F66BA
	public override void FastForward()
	{
	}
}
