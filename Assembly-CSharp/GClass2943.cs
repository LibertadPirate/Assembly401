using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;

// Token: 0x020017D8 RID: 6104
public class GClass2943 : GClass2905<GClass2886, GClass2943.GStruct361>
{
	// Token: 0x0600C161 RID: 49505 RVA: 0x001F8415 File Offset: 0x001F6615
	public static GClass2943 CreateInstance()
	{
		return new GClass2943();
	}

	// Token: 0x0600C162 RID: 49506 RVA: 0x0053EBFC File Offset: 0x0053CDFC
	public override GClass2943.GStruct361 Start(GClass2886 input)
	{
		GClass2943.Class2217 @class = new GClass2943.Class2217();
		@class.gclass2943_0 = this;
		@class.shellEject = new TaskCompletionClass();
		@class.magShow = new TaskCompletionClass();
		@class.addAmmoInChamber = new TaskCompletionClass();
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.Bool_0 = (input.ShellToUnload != null);
		this.Bool_1 = (input.AmmoToUnload != null);
		this.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(this.Bool_0 ? 1 : 0);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber((float)(this.Bool_1 ? 1 : 0));
		this.BaseAnimationHandsController_0.HandsAnimator.Reload(true);
		this.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(true);
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.SetWeaponLevel((float)input.WeaponLevel);
		this.BaseAnimationHandsController_0.HandsAnimator.SetInventory(input.InInventory);
		if (!this.Bool_0 && !this.Bool_1)
		{
			@class.shellEject.Complete();
		}
		else
		{
			GClass2904 callbacks = base.Callbacks;
			callbacks.ShellEject = (Action)Delegate.Combine(callbacks.ShellEject, new Action(@class.method_0));
		}
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.OnMagShow = (Action)Delegate.Combine(callbacks2.OnMagShow, new Action(@class.method_1));
		GClass2904 callbacks3 = base.Callbacks;
		callbacks3.AddAmmoInChamber = (Action)Delegate.Combine(callbacks3.AddAmmoInChamber, new Action(@class.method_2));
		return new GClass2943.GStruct361
		{
			Complete = @class.addAmmoInChamber.Task,
			ShellEject = @class.shellEject.Task,
			MagShow = @class.magShow.Task,
			AddAmmoInChamber = @class.addAmmoInChamber.Task
		};
	}

	// Token: 0x0600C163 RID: 49507 RVA: 0x0053EDF0 File Offset: 0x0053CFF0
	public override void FastForward()
	{
		if (this.Bool_0 || this.Bool_1)
		{
			Action shellEject = base.Callbacks.ShellEject;
			if (shellEject != null)
			{
				shellEject();
			}
		}
		Action onMagShow = base.Callbacks.OnMagShow;
		if (onMagShow != null)
		{
			onMagShow();
		}
		Action addAmmoInChamber = base.Callbacks.AddAmmoInChamber;
		if (addAmmoInChamber == null)
		{
			return;
		}
		addAmmoInChamber();
	}

	// Token: 0x04009920 RID: 39200
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009921 RID: 39201
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x02002FD8 RID: 12248
	public struct GStruct361 : GInterface320
	{
		// Token: 0x17003136 RID: 12598
		// (get) Token: 0x06013A47 RID: 80455 RVA: 0x0024D2AB File Offset: 0x0024B4AB
		// (set) Token: 0x06013A48 RID: 80456 RVA: 0x0024D2B3 File Offset: 0x0024B4B3
		public Task Complete { readonly get; set; }

		// Token: 0x17003137 RID: 12599
		// (get) Token: 0x06013A49 RID: 80457 RVA: 0x0024D2BC File Offset: 0x0024B4BC
		// (set) Token: 0x06013A4A RID: 80458 RVA: 0x0024D2C4 File Offset: 0x0024B4C4
		public Task ShellEject { readonly get; set; }

		// Token: 0x17003138 RID: 12600
		// (get) Token: 0x06013A4B RID: 80459 RVA: 0x0024D2CD File Offset: 0x0024B4CD
		// (set) Token: 0x06013A4C RID: 80460 RVA: 0x0024D2D5 File Offset: 0x0024B4D5
		public Task MagShow { readonly get; set; }

		// Token: 0x17003139 RID: 12601
		// (get) Token: 0x06013A4D RID: 80461 RVA: 0x0024D2DE File Offset: 0x0024B4DE
		// (set) Token: 0x06013A4E RID: 80462 RVA: 0x0024D2E6 File Offset: 0x0024B4E6
		public Task AddAmmoInChamber { readonly get; set; }

		// Token: 0x04010716 RID: 67350
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x04010717 RID: 67351
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;

		// Token: 0x04010718 RID: 67352
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_2;

		// Token: 0x04010719 RID: 67353
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_3;
	}

	// Token: 0x02002FD9 RID: 12249
	[CompilerGenerated]
	public class Class2217
	{
		// Token: 0x06013A50 RID: 80464 RVA: 0x0024D2F7 File Offset: 0x0024B4F7
		public void method_0()
		{
			this.gclass2943_0.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(0);
			this.gclass2943_0.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(0f);
			this.shellEject.Complete();
		}

		// Token: 0x06013A51 RID: 80465 RVA: 0x0024D334 File Offset: 0x0024B534
		public void method_1()
		{
			this.magShow.Complete();
		}

		// Token: 0x06013A52 RID: 80466 RVA: 0x006D5CF0 File Offset: 0x006D3EF0
		public void method_2()
		{
			this.gclass2943_0.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(1f);
			this.gclass2943_0.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(false);
			this.addAmmoInChamber.Complete();
			this.gclass2943_0.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
		}

		// Token: 0x0401071A RID: 67354
		public GClass2943 gclass2943_0;

		// Token: 0x0401071B RID: 67355
		public TaskCompletionClass shellEject;

		// Token: 0x0401071C RID: 67356
		public TaskCompletionClass magShow;

		// Token: 0x0401071D RID: 67357
		public TaskCompletionClass addAmmoInChamber;
	}
}
