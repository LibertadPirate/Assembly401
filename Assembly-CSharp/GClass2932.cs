using System;

// Token: 0x020017CD RID: 6093
public class GClass2932 : GClass2905<GClass2869, GInterface320>
{
	// Token: 0x0600C12A RID: 49450 RVA: 0x001F8183 File Offset: 0x001F6383
	public static GClass2932 CreateInstance()
	{
		return new GClass2932();
	}

	// Token: 0x0600C12B RID: 49451 RVA: 0x0053D9EC File Offset: 0x0053BBEC
	public override GInterface320 Start(GClass2869 input)
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoOnMag(input.AmmoInMag + input.AmmoInChamber);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber((float)input.AmmoInChamber);
		this.BaseAnimationHandsController_0.HandsAnimator.SetMagInWeapon(input.MagInWeapon);
		this.BaseAnimationHandsController_0.HandsAnimator.SetHammerArmed(input.Armed);
		return GStruct333.CompletedInstance();
	}

	// Token: 0x0600C12C RID: 49452 RVA: 0x001F818A File Offset: 0x001F638A
	public override void FastForward()
	{
	}
}
