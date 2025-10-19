using System;
using EFT.InventoryLogic;

// Token: 0x020017C1 RID: 6081
public class GClass2920 : GClass2905<GClass2862, GInterface320>
{
	// Token: 0x0600C0F4 RID: 49396 RVA: 0x001F7F96 File Offset: 0x001F6196
	public static GClass2920 CreateInstance()
	{
		return new GClass2920();
	}

	// Token: 0x0600C0F5 RID: 49397 RVA: 0x0053CEDC File Offset: 0x0053B0DC
	public override GInterface320 Start(GClass2862 input)
	{
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoOnMag(input.AmmoInMag);
		if (input.CheckAmmo)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.CheckAmmo();
		}
		if (input.CheckChamber)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.CheckChamber();
		}
		if (input.Look)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.LookTrigger();
			this.BaseAnimationHandsController_0.HandsAnimator.Malfunction((int)input.MalfunctionState);
			this.BaseAnimationHandsController_0.HandsAnimator.MisfireSlideUnknown(input.MalfunctionState == Weapon.EMalfunctionState.None);
			if (input.MalfunctionState != Weapon.EMalfunctionState.None)
			{
				this.BaseAnimationHandsController_0.HandsAnimator.Malfunction(-1);
			}
		}
		if (input.CheckFireMode)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.TriggerFiremodeCheck();
		}
		this.BaseAnimationHandsController_0.HandsAnimator.SetInventory(input.InInventory);
		return GStruct333.CompletedInstance();
	}

	// Token: 0x0600C0F6 RID: 49398 RVA: 0x001F7F9D File Offset: 0x001F619D
	public void method_0(bool misfireUnknown)
	{
		this.BaseAnimationHandsController_0.HandsAnimator.MisfireSlideUnknown(misfireUnknown);
		if (!misfireUnknown)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.Malfunction(-1);
		}
	}

	// Token: 0x0600C0F7 RID: 49399 RVA: 0x001F7FC4 File Offset: 0x001F61C4
	public override void FastForward()
	{
	}
}
