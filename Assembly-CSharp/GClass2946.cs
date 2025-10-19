using System;

// Token: 0x020017DC RID: 6108
public class GClass2946 : GClass2905<GClass2883, GInterface320>
{
	// Token: 0x0600C173 RID: 49523 RVA: 0x001F84A2 File Offset: 0x001F66A2
	public static GClass2946 CreateInstance()
	{
		return new GClass2946();
	}

	// Token: 0x0600C174 RID: 49524 RVA: 0x0053F1D8 File Offset: 0x0053D3D8
	public override GInterface320 Start(GClass2883 input)
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(input.CanReload);
		this.BaseAnimationHandsController_0.HandsAnimator.SetActiveParam(input.Active, true);
		if (input.ResetLeftHand)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		}
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber((float)input.AmmoInChamber);
		this.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(input.ShellsInWeapon);
		this.BaseAnimationHandsController_0.HandsAnimator.SetInventory(input.InInventory);
		return GStruct333.CompletedInstance();
	}

	// Token: 0x0600C175 RID: 49525 RVA: 0x001F84A9 File Offset: 0x001F66A9
	public override void FastForward()
	{
	}
}
