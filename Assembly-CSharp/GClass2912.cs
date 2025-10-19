using System;
using EFT.InventoryLogic;

// Token: 0x020017B9 RID: 6073
public class GClass2912 : GClass2905<Weapon.EFireMode, GInterface320>
{
	// Token: 0x0600C0CF RID: 49359 RVA: 0x001F7E10 File Offset: 0x001F6010
	public static GClass2912 CreateInstance()
	{
		return new GClass2912();
	}

	// Token: 0x0600C0D0 RID: 49360 RVA: 0x001F7E17 File Offset: 0x001F6017
	public override GInterface320 Start(Weapon.EFireMode fireMode)
	{
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.SetFireMode(fireMode, false);
		return GStruct333.CompletedInstance();
	}

	// Token: 0x0600C0D1 RID: 49361 RVA: 0x001F7E45 File Offset: 0x001F6045
	public override void FastForward()
	{
	}
}
