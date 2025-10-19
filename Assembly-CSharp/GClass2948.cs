using System;

// Token: 0x020017DE RID: 6110
public class GClass2948 : GClass2905<GClass2885, GInterface320>
{
	// Token: 0x0600C17B RID: 49531 RVA: 0x001F84C4 File Offset: 0x001F66C4
	public static GClass2948 CreateInstance()
	{
		return new GClass2948();
	}

	// Token: 0x0600C17C RID: 49532 RVA: 0x0053F330 File Offset: 0x0053D530
	public override GInterface320 Start(GClass2885 input)
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(false);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoOnMag(input.MagazineCount);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber((float)input.ChamberAmmoCount);
		this.BaseAnimationHandsController_0.HandsAnimator.SetInventory(input.InInventory);
		return GStruct333.CompletedInstance();
	}

	// Token: 0x0600C17D RID: 49533 RVA: 0x001F84CB File Offset: 0x001F66CB
	public override void FastForward()
	{
	}
}
