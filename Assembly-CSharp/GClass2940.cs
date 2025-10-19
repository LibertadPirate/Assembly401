using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x020017D5 RID: 6101
public class GClass2940 : GClass2905<GClass2877, GInterface320>
{
	// Token: 0x0600C152 RID: 49490 RVA: 0x001F83A4 File Offset: 0x001F65A4
	public static GClass2940 CreateInstance()
	{
		return new GClass2940();
	}

	// Token: 0x0600C153 RID: 49491 RVA: 0x0053E610 File Offset: 0x0053C810
	public override GInterface320 Start(GClass2877 input)
	{
		GClass2940.Class2214 @class = new GClass2940.Class2214();
		@class.input = input;
		@class.gclass2940_0 = this;
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.BaseAnimationHandsController_0.HandsAnimator.Reload(true);
		this.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(true);
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber((float)@class.input.AmmoInChamber);
		this.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(@class.input.ShellsInWeapon);
		this.BaseAnimationHandsController_0.HandsAnimator.SetWeaponLevel((float)@class.input.WeaponLevel);
		this.BaseAnimationHandsController_0.HandsAnimator.SetInventory(@class.input.InInventory);
		this.BaseAnimationHandsController_0.HandsAnimator.Malfunction((int)@class.input.MalfunctionState);
		GClass2904 callbacks = base.Callbacks;
		callbacks.AddAmmoInChamber = (Action)Delegate.Combine(callbacks.AddAmmoInChamber, new Action(@class.method_0));
		return GStruct333.CompletedInstance();
	}

	// Token: 0x0600C154 RID: 49492 RVA: 0x001F83AB File Offset: 0x001F65AB
	public override void FastForward()
	{
	}

	// Token: 0x02002FD4 RID: 12244
	[CompilerGenerated]
	public class Class2214
	{
		// Token: 0x06013A37 RID: 80439 RVA: 0x0024D1E7 File Offset: 0x0024B3E7
		public void method_0()
		{
			if (this.input.AmmoInStack == 1)
			{
				this.gclass2940_0.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(false);
				this.gclass2940_0.BaseAnimationHandsController_0.HandsAnimator.SetInventory(false);
			}
		}

		// Token: 0x04010708 RID: 67336
		public GClass2877 input;

		// Token: 0x04010709 RID: 67337
		public GClass2940 gclass2940_0;
	}
}
