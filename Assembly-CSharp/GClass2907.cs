using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x02001784 RID: 6020
public class GClass2907 : GClass2905<ValueTuple<GClass2875, WeaponManagerClass, HandsControllerClass>, GInterface320>
{
	// Token: 0x0600BD20 RID: 48416 RVA: 0x001F5546 File Offset: 0x001F3746
	public static GClass2907 CreateInstance()
	{
		return new GClass2907();
	}

	// Token: 0x17001E17 RID: 7703
	// (get) Token: 0x0600BD21 RID: 48417 RVA: 0x001F554D File Offset: 0x001F374D
	public override bool CanFastForward
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600BD22 RID: 48418 RVA: 0x00530094 File Offset: 0x0052E294
	public override GInterface320 Start(ValueTuple<GClass2875, WeaponManagerClass, HandsControllerClass> input)
	{
		GClass2907.Class2162 @class = new GClass2907.Class2162();
		@class.gclass2907_0 = this;
		@class.commandMessage = input.Item1;
		@class.firearms = input.Item2;
		@class.handsController = input.Item3;
		@class.complete = new TaskCompletionClass();
		@class.ammoForLoad = HandsControllerClass.CreateAmmo(new MongoID?(@class.commandMessage.AmmoForLoad));
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		if (@class.commandMessage.ReloadFast)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.ReloadFast(true);
		}
		else
		{
			this.BaseAnimationHandsController_0.HandsAnimator.Reload(true);
		}
		this.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(true);
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.SetCamoraIndex(@class.commandMessage.CurrentCamoraIndex);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoOnMag(@class.commandMessage.AmmoInMag);
		this.BaseAnimationHandsController_0.HandsAnimator.SetWeaponLevel((float)@class.commandMessage.WeaponLevel);
		this.BaseAnimationHandsController_0.HandsAnimator.SetInventory(false);
		this.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(@class.commandMessage.ShellsCount);
		if (@class.commandMessage.Shells.Count != 0)
		{
			this.Int_0 = @class.commandMessage.Shells.First<int>();
			@class.commandMessage.Shells.RemoveAt(0);
		}
		if (@class.commandMessage.ShellsCount > 0)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.SetCamoraIndexWithShellForRemove(this.Int_0);
		}
		this.Int_1 = 0;
		this.BaseAnimationHandsController_0.HandsAnimator.SetCamoraIndexForLoadAmmo(@class.commandMessage.FreeCamoras[this.Int_1]);
		this.Int_1++;
		GClass2904 callbacks = base.Callbacks;
		callbacks.AddAmmoInChamber = (Action)Delegate.Combine(callbacks.AddAmmoInChamber, new Action(@class.method_0));
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.AddAmmoInMag = (Action)Delegate.Combine(callbacks2.AddAmmoInMag, new Action(@class.method_1));
		GClass2904 callbacks3 = base.Callbacks;
		callbacks3.ShellEject = (Action)Delegate.Combine(callbacks3.ShellEject, new Action(@class.method_2));
		GClass2904 callbacks4 = base.Callbacks;
		callbacks4.RemoveShell = (Action)Delegate.Combine(callbacks4.RemoveShell, new Action(@class.method_3));
		GClass2904 callbacks5 = base.Callbacks;
		callbacks5.OnMagHide = (Action)Delegate.Combine(callbacks5.OnMagHide, new Action(@class.method_4));
		return new GStruct333(@class.complete.Task);
	}

	// Token: 0x0600BD23 RID: 48419 RVA: 0x001F5550 File Offset: 0x001F3750
	public override void CheckAbort(CommandMessageType messageType)
	{
		if (messageType == CommandMessageType.AbortReloadCylinderMagazine)
		{
			this.Bool_0 = true;
		}
	}

	// Token: 0x0600BD24 RID: 48420 RVA: 0x001F555E File Offset: 0x001F375E
	public void method_0(WeaponManagerClass firearms)
	{
		firearms.StartSpawnAllShells(Vector3.down);
		this.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(0);
	}

	// Token: 0x0600BD25 RID: 48421 RVA: 0x001F557C File Offset: 0x001F377C
	public void method_1(WeaponManagerClass firearms)
	{
		firearms.DestroyAllPatronsInWeapon();
	}

	// Token: 0x0600BD26 RID: 48422 RVA: 0x001F5584 File Offset: 0x001F3784
	public override void FastForward()
	{
	}

	// Token: 0x040096E5 RID: 38629
	[NonSerialized]
	public int Int_0 = -1;

	// Token: 0x040096E6 RID: 38630
	[NonSerialized]
	public int Int_1;

	// Token: 0x040096E7 RID: 38631
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002F4F RID: 12111
	[CompilerGenerated]
	public class Class2162
	{
		// Token: 0x060138B2 RID: 80050 RVA: 0x006CE928 File Offset: 0x006CCB28
		public void method_0()
		{
			if (this.gclass2907_0.Int_1 >= this.commandMessage.FreeCamoras.Count)
			{
				return;
			}
			int num = this.commandMessage.FreeCamoras[this.gclass2907_0.Int_1];
			this.firearms.SetRoundIntoWeapon(this.ammoForLoad, num);
			this.gclass2907_0.BaseAnimationHandsController_0.HandsAnimator.SetCamoraIndexForLoadAmmo(num);
		}

		// Token: 0x060138B3 RID: 80051 RVA: 0x006CE998 File Offset: 0x006CCB98
		public void method_1()
		{
			if (this.gclass2907_0.Int_1 < this.commandMessage.FreeCamoras.Count && !this.gclass2907_0.Bool_0)
			{
				int camoraIndexForLoadAmmo = this.commandMessage.FreeCamoras[this.gclass2907_0.Int_1];
				this.gclass2907_0.BaseAnimationHandsController_0.HandsAnimator.SetCamoraIndexForLoadAmmo(camoraIndexForLoadAmmo);
				this.gclass2907_0.Int_1 = this.gclass2907_0.Int_1 + 1;
				return;
			}
			this.gclass2907_0.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(false);
		}

		// Token: 0x060138B4 RID: 80052 RVA: 0x0024C3F7 File Offset: 0x0024A5F7
		public void method_2()
		{
			if (this.gclass2907_0.Int_0 >= this.commandMessage.Shells.Count)
			{
				return;
			}
			this.gclass2907_0.BaseAnimationHandsController_0.HandsAnimator.SetCamoraIndexWithShellForRemove(this.gclass2907_0.Int_0);
		}

		// Token: 0x060138B5 RID: 80053 RVA: 0x006CEA30 File Offset: 0x006CCC30
		public void method_3()
		{
			if (this.commandMessage.AmmoInMag == 0)
			{
				this.gclass2907_0.method_0(this.firearms);
			}
			else if (this.commandMessage.ReloadFast)
			{
				this.gclass2907_0.method_0(this.firearms);
				this.gclass2907_0.method_1(this.firearms);
			}
			else
			{
				this.firearms.StartSpawnShell(this.handsController.PlayerView.Velocity * 0.66f, this.gclass2907_0.Int_0);
				this.gclass2907_0.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(this.commandMessage.Shells.Count);
			}
			if (this.commandMessage.Shells.Count != 0)
			{
				this.gclass2907_0.Int_0 = this.commandMessage.Shells.First<int>();
				this.commandMessage.Shells.RemoveAt(0);
			}
		}

		// Token: 0x060138B6 RID: 80054 RVA: 0x0024C437 File Offset: 0x0024A637
		public void method_4()
		{
			this.complete.Complete();
			this.gclass2907_0.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
		}

		// Token: 0x04010506 RID: 66822
		public GClass2907 gclass2907_0;

		// Token: 0x04010507 RID: 66823
		public GClass2875 commandMessage;

		// Token: 0x04010508 RID: 66824
		public WeaponManagerClass firearms;

		// Token: 0x04010509 RID: 66825
		public AmmoItemClass ammoForLoad;

		// Token: 0x0401050A RID: 66826
		public HandsControllerClass handsController;

		// Token: 0x0401050B RID: 66827
		public TaskCompletionClass complete;
	}
}
