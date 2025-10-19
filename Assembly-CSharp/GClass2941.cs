using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x020017D6 RID: 6102
public class GClass2941 : GClass2905<ValueTuple<GClass2878, WeaponManagerClass>, GInterface320>
{
	// Token: 0x0600C156 RID: 49494 RVA: 0x001F83B5 File Offset: 0x001F65B5
	public static GClass2941 CreateInstance()
	{
		return new GClass2941();
	}

	// Token: 0x0600C157 RID: 49495 RVA: 0x0053E738 File Offset: 0x0053C938
	public override GInterface320 Start(ValueTuple<GClass2878, WeaponManagerClass> input)
	{
		GClass2941.Class2215 @class = new GClass2941.Class2215();
		@class.gclass2941_0 = this;
		@class.commandMessage = input.Item1;
		@class.firearms = input.Item2;
		@class.complete = new TaskCompletionClass();
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.BaseAnimationHandsController_0.HandsAnimator.SetInventory(false);
		this.BaseAnimationHandsController_0.HandsAnimator.Reload(true);
		this.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(true);
		this.BaseAnimationHandsController_0.HandsAnimator.SetIsExternalMag(false);
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.SetMagInWeapon(@class.commandMessage.MagInWeapon);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber((float)(@class.commandMessage.HasAmmoInChamber ? 1 : 0));
		this.Int_0 = @class.commandMessage.MagFreeSpace;
		this.Int_1 = @class.commandMessage.AmmoPackCount;
		@class.ammoToLoad = HandsControllerClass.CreateAmmo(@class.commandMessage.AmmoToLoadTemplate);
		GClass2904 callbacks = base.Callbacks;
		callbacks.RemoveAmmoFromChamber = (Action)Delegate.Combine(callbacks.RemoveAmmoFromChamber, new Action(@class.method_0));
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.ShowAmmo = (Action)Delegate.Combine(callbacks2.ShowAmmo, new Action(@class.method_1));
		GClass2904 callbacks3 = base.Callbacks;
		callbacks3.AddAmmoInMag = (Action)Delegate.Combine(callbacks3.AddAmmoInMag, new Action(@class.method_2));
		GClass2904 callbacks4 = base.Callbacks;
		callbacks4.AddAmmoInChamber = (Action)Delegate.Combine(callbacks4.AddAmmoInChamber, new Action(@class.method_3));
		return new GStruct333(@class.complete.Task);
	}

	// Token: 0x0600C158 RID: 49496 RVA: 0x001F83BC File Offset: 0x001F65BC
	public override void CheckAbort(CommandMessageType messageType)
	{
		if (messageType == CommandMessageType.SetAbortReloadInternalMagWithOpenBolt)
		{
			this.Bool_0 = true;
		}
	}

	// Token: 0x0600C159 RID: 49497 RVA: 0x001F83CA File Offset: 0x001F65CA
	public override void FastForward()
	{
		this.Bool_0 = true;
		Action addAmmoInMag = base.Callbacks.AddAmmoInMag;
		if (addAmmoInMag != null)
		{
			addAmmoInMag();
		}
		Action addAmmoInChamber = base.Callbacks.AddAmmoInChamber;
		if (addAmmoInChamber == null)
		{
			return;
		}
		addAmmoInChamber();
	}

	// Token: 0x0400991B RID: 39195
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400991C RID: 39196
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400991D RID: 39197
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002FD5 RID: 12245
	[CompilerGenerated]
	public class Class2215
	{
		// Token: 0x06013A39 RID: 80441 RVA: 0x0024D22B File Offset: 0x0024B42B
		public void method_0()
		{
			this.firearms.DestroyPatronInWeapon(0);
		}

		// Token: 0x06013A3A RID: 80442 RVA: 0x0024D23A File Offset: 0x0024B43A
		public void method_1()
		{
			if (this.ammoToLoad != null)
			{
				this.firearms.SetRoundIntoWeapon(this.ammoToLoad, 0);
			}
		}

		// Token: 0x06013A3B RID: 80443 RVA: 0x006D5BA8 File Offset: 0x006D3DA8
		public void method_2()
		{
			this.gclass2941_0.Int_1 = this.gclass2941_0.Int_1 - 1;
			this.gclass2941_0.Int_0 = this.gclass2941_0.Int_0 - 1;
			this.firearms.DestroyPatronInWeapon(0);
			if (this.gclass2941_0.Int_0 <= 0 || this.gclass2941_0.Int_1 <= 0 || this.gclass2941_0.Bool_0)
			{
				this.gclass2941_0.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(false);
			}
		}

		// Token: 0x06013A3C RID: 80444 RVA: 0x006D5C34 File Offset: 0x006D3E34
		public void method_3()
		{
			if (this.commandMessage.InMisfireMalfunction)
			{
				this.gclass2941_0.BaseAnimationHandsController_0.HandsAnimator.Malfunction(0);
			}
			this.firearms.SetRoundIntoWeapon(this.ammoToLoad, 0);
			this.gclass2941_0.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
			this.complete.Complete();
		}

		// Token: 0x0401070A RID: 67338
		public WeaponManagerClass firearms;

		// Token: 0x0401070B RID: 67339
		public AmmoItemClass ammoToLoad;

		// Token: 0x0401070C RID: 67340
		public GClass2941 gclass2941_0;

		// Token: 0x0401070D RID: 67341
		public GClass2878 commandMessage;

		// Token: 0x0401070E RID: 67342
		public TaskCompletionClass complete;
	}
}
