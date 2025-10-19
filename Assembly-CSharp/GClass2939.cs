using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;

// Token: 0x020017D4 RID: 6100
public class GClass2939 : GClass2905<GClass2876, GClass2939.GStruct359>
{
	// Token: 0x0600C14D RID: 49485 RVA: 0x001F835E File Offset: 0x001F655E
	public static GClass2939 CreateInstance()
	{
		return new GClass2939();
	}

	// Token: 0x0600C14E RID: 49486 RVA: 0x0053E23C File Offset: 0x0053C43C
	public override GClass2939.GStruct359 Start(GClass2876 input)
	{
		GClass2939.Class2213 @class = new GClass2939.Class2213();
		@class.gclass2939_0 = this;
		@class.input = input;
		this.TaskCompletionClass = this.TaskCompletionClass.WithCompleteByTimeout("ReloadExternalMagazineHandsOperation", 8f, new Action(this.FastForward));
		this.Int_0 = @class.input.AmmoInChamberResult;
		this.Bool_0 = @class.input.InMisfireMalfunction;
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		if (@class.input.IsQuickReload)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.ReloadFast(true);
		}
		else
		{
			this.BaseAnimationHandsController_0.HandsAnimator.Reload(true);
		}
		this.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(true);
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber((float)@class.input.AmmoInChamberCurrent);
		this.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(@class.input.ShellsInWeapon);
		this.BaseAnimationHandsController_0.HandsAnimator.SetWeaponLevel((float)@class.input.WeaponLevel);
		this.BaseAnimationHandsController_0.HandsAnimator.SetInventory(@class.input.InInventory);
		this.BaseAnimationHandsController_0.HandsAnimator.SetMagInWeapon(@class.input.MagInWeapon);
		this.BaseAnimationHandsController_0.HandsAnimator.SetIsExternalMag(true);
		this.BaseAnimationHandsController_0.HandsAnimator.SetMagTypeCurrent(@class.input.OldMagAnimIndex);
		this.BaseAnimationHandsController_0.HandsAnimator.SetMagTypeNew(@class.input.NewMagAnimIndex);
		if (@class.input.MagOutFromInventory)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.PullOutMagInInventoryMode();
		}
		GClass2904 callbacks = base.Callbacks;
		callbacks.OnMagOut = (Action)Delegate.Combine(callbacks.OnMagOut, new Action(@class.method_0));
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.OnMagHide = (Action)Delegate.Combine(callbacks2.OnMagHide, new Action(this.TaskCompletionClass_1.Complete));
		GClass2904 callbacks3 = base.Callbacks;
		callbacks3.OnMagShow = (Action)Delegate.Combine(callbacks3.OnMagShow, new Action(this.TaskCompletionClass_3.Complete));
		GClass2904 callbacks4 = base.Callbacks;
		callbacks4.OnMagIn = (Action)Delegate.Combine(callbacks4.OnMagIn, new Action(@class.method_1));
		GClass2904 callbacks5 = base.Callbacks;
		callbacks5.AddAmmoInChamber = (Action)Delegate.Combine(callbacks5.AddAmmoInChamber, new Action(@class.method_2));
		return new GClass2939.GStruct359
		{
			Complete = this.TaskCompletionClass.Task,
			MagShow = this.TaskCompletionClass_3.Task,
			MagIn = this.TaskCompletionClass_4.Task,
			MagHide = this.TaskCompletionClass_1.Task,
			MagOut = this.TaskCompletionClass_2.Task
		};
	}

	// Token: 0x0600C14F RID: 49487 RVA: 0x0053E530 File Offset: 0x0053C730
	public void method_0()
	{
		if (this.Bool_0)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.Malfunction(0);
		}
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber((float)this.Int_0);
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
		this.TaskCompletionClass.Complete();
	}

	// Token: 0x0600C150 RID: 49488 RVA: 0x0053E594 File Offset: 0x0053C794
	public override void FastForward()
	{
		Action onMagOut = base.Callbacks.OnMagOut;
		if (onMagOut != null)
		{
			onMagOut();
		}
		Action onMagHide = base.Callbacks.OnMagHide;
		if (onMagHide != null)
		{
			onMagHide();
		}
		Action onMagShow = base.Callbacks.OnMagShow;
		if (onMagShow != null)
		{
			onMagShow();
		}
		Action onMagIn = base.Callbacks.OnMagIn;
		if (onMagIn != null)
		{
			onMagIn();
		}
		Action addAmmoInChamber = base.Callbacks.AddAmmoInChamber;
		if (addAmmoInChamber == null)
		{
			return;
		}
		addAmmoInChamber();
	}

	// Token: 0x04009914 RID: 39188
	[NonSerialized]
	public TaskCompletionClass TaskCompletionClass = new TaskCompletionClass();

	// Token: 0x04009915 RID: 39189
	[NonSerialized]
	public TaskCompletionClass TaskCompletionClass_1 = new TaskCompletionClass();

	// Token: 0x04009916 RID: 39190
	[NonSerialized]
	public TaskCompletionClass TaskCompletionClass_2 = new TaskCompletionClass();

	// Token: 0x04009917 RID: 39191
	[NonSerialized]
	public TaskCompletionClass TaskCompletionClass_3 = new TaskCompletionClass();

	// Token: 0x04009918 RID: 39192
	[NonSerialized]
	public TaskCompletionClass TaskCompletionClass_4 = new TaskCompletionClass();

	// Token: 0x04009919 RID: 39193
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400991A RID: 39194
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002FD2 RID: 12242
	public struct GStruct359 : GInterface320
	{
		// Token: 0x1700312E RID: 12590
		// (get) Token: 0x06013A28 RID: 80424 RVA: 0x0024D15D File Offset: 0x0024B35D
		// (set) Token: 0x06013A29 RID: 80425 RVA: 0x0024D165 File Offset: 0x0024B365
		public Task Complete { readonly get; set; }

		// Token: 0x1700312F RID: 12591
		// (get) Token: 0x06013A2A RID: 80426 RVA: 0x0024D16E File Offset: 0x0024B36E
		// (set) Token: 0x06013A2B RID: 80427 RVA: 0x0024D176 File Offset: 0x0024B376
		public Task MagShow { readonly get; set; }

		// Token: 0x17003130 RID: 12592
		// (get) Token: 0x06013A2C RID: 80428 RVA: 0x0024D17F File Offset: 0x0024B37F
		// (set) Token: 0x06013A2D RID: 80429 RVA: 0x0024D187 File Offset: 0x0024B387
		public Task MagIn { readonly get; set; }

		// Token: 0x17003131 RID: 12593
		// (get) Token: 0x06013A2E RID: 80430 RVA: 0x0024D190 File Offset: 0x0024B390
		// (set) Token: 0x06013A2F RID: 80431 RVA: 0x0024D198 File Offset: 0x0024B398
		public Task MagHide { readonly get; set; }

		// Token: 0x17003132 RID: 12594
		// (get) Token: 0x06013A30 RID: 80432 RVA: 0x0024D1A1 File Offset: 0x0024B3A1
		// (set) Token: 0x06013A31 RID: 80433 RVA: 0x0024D1A9 File Offset: 0x0024B3A9
		public Task MagOut { readonly get; set; }

		// Token: 0x04010701 RID: 67329
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x04010702 RID: 67330
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;

		// Token: 0x04010703 RID: 67331
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_2;

		// Token: 0x04010704 RID: 67332
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_3;

		// Token: 0x04010705 RID: 67333
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_4;
	}

	// Token: 0x02002FD3 RID: 12243
	[CompilerGenerated]
	public class Class2213
	{
		// Token: 0x06013A33 RID: 80435 RVA: 0x006D5AC0 File Offset: 0x006D3CC0
		public void method_0()
		{
			if (this.gclass2939_0.TaskCompletionClass_2.Task.IsCompleted)
			{
				return;
			}
			this.gclass2939_0.BaseAnimationHandsController_0.HandsAnimator.SetAmmoOnMag(0);
			this.gclass2939_0.BaseAnimationHandsController_0.HandsAnimator.SetMagInWeapon(false);
			this.gclass2939_0.TaskCompletionClass_2.Complete();
		}

		// Token: 0x06013A34 RID: 80436 RVA: 0x006D5B24 File Offset: 0x006D3D24
		public void method_1()
		{
			if (this.gclass2939_0.TaskCompletionClass_4.Task.IsCompleted)
			{
				return;
			}
			this.gclass2939_0.BaseAnimationHandsController_0.HandsAnimator.SetMagInWeapon(true);
			this.gclass2939_0.BaseAnimationHandsController_0.HandsAnimator.SetAmmoOnMag(this.input.AmmoInMag);
			this.gclass2939_0.TaskCompletionClass_4.Complete();
			if (!this.input.NeedToAddAmmoInChamber)
			{
				this.gclass2939_0.method_0();
			}
		}

		// Token: 0x06013A35 RID: 80437 RVA: 0x0024D1BA File Offset: 0x0024B3BA
		public void method_2()
		{
			if (this.gclass2939_0.TaskCompletionClass.Task.IsCompleted)
			{
				return;
			}
			this.gclass2939_0.method_0();
		}

		// Token: 0x04010706 RID: 67334
		public GClass2939 gclass2939_0;

		// Token: 0x04010707 RID: 67335
		public GClass2876 input;
	}
}
