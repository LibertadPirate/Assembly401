using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;

// Token: 0x020017D7 RID: 6103
public class GClass2942 : GClass2905<GClass2879, GClass2942.GStruct360>
{
	// Token: 0x0600C15B RID: 49499 RVA: 0x001F8406 File Offset: 0x001F6606
	public static GClass2942 CreateInstance()
	{
		return new GClass2942();
	}

	// Token: 0x0600C15C RID: 49500 RVA: 0x0053E90C File Offset: 0x0053CB0C
	public override GClass2942.GStruct360 Start(GClass2879 input)
	{
		GClass2942.Class2216 @class = new GClass2942.Class2216();
		@class.gclass2942_0 = this;
		@class.removeShells = new TaskCompletionClass();
		@class.magAppeared = new TaskCompletionClass();
		@class.addAmmoInMag = new TaskCompletionClass();
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.method_0(input.AmmoToLoad);
		this.method_1(input.ShellToUnload);
		this.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(true);
		this.BaseAnimationHandsController_0.HandsAnimator.Reload(true);
		this.BaseAnimationHandsController_0.HandsAnimator.SetInventory(false);
		if (this.Int_0 != 0)
		{
			GClass2904 callbacks = base.Callbacks;
			callbacks.ShellEject = (Action)Delegate.Combine(callbacks.ShellEject, new Action(@class.method_0));
		}
		else
		{
			@class.removeShells.Complete();
		}
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.OnMagShow = (Action)Delegate.Combine(callbacks2.OnMagShow, new Action(@class.method_1));
		GClass2904 callbacks3 = base.Callbacks;
		callbacks3.AddAmmoInMag = (Action)Delegate.Combine(callbacks3.AddAmmoInMag, new Action(@class.method_2));
		return new GClass2942.GStruct360
		{
			MagAppeared = @class.magAppeared.Task,
			RemoveShells = @class.removeShells.Task,
			Complete = @class.addAmmoInMag.Task
		};
	}

	// Token: 0x0600C15D RID: 49501 RVA: 0x0053EA78 File Offset: 0x0053CC78
	public override void FastForward()
	{
		Action shellEject = base.Callbacks.ShellEject;
		if (shellEject != null)
		{
			shellEject();
		}
		Action onMagShow = base.Callbacks.OnMagShow;
		if (onMagShow != null)
		{
			onMagShow();
		}
		Action addAmmoInMag = base.Callbacks.AddAmmoInMag;
		if (addAmmoInMag == null)
		{
			return;
		}
		addAmmoInMag();
	}

	// Token: 0x0600C15E RID: 49502 RVA: 0x0053EAC8 File Offset: 0x0053CCC8
	public void method_0(MongoID?[] ammoToLoad)
	{
		this.Int_1 = 0;
		for (int i = 0; i < ammoToLoad.Length; i++)
		{
			if (ammoToLoad[i] != null)
			{
				this.Int_1++;
				this.BaseAnimationHandsController_0.HandsAnimator.SetChamberIndexForLoadUnloadAmmo((float)i);
			}
		}
		if (this.Int_1 == ammoToLoad.Length)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.SetChamberIndexForLoadUnloadAmmo((float)this.Int_1);
		}
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber((float)this.Int_1);
	}

	// Token: 0x0600C15F RID: 49503 RVA: 0x0053EB54 File Offset: 0x0053CD54
	public void method_1(MongoID?[] shellsToUnload)
	{
		this.Int_0 = 0;
		for (int i = 0; i < shellsToUnload.Length; i++)
		{
			if (shellsToUnload[i] != null)
			{
				this.Int_0++;
				this.BaseAnimationHandsController_0.HandsAnimator.SetChamberIndexWithShell((float)i);
			}
		}
		this.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(this.Int_0);
		if (this.Int_0 == shellsToUnload.Length)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.SetChamberIndexWithShell((float)this.Int_0);
		}
		if (this.Int_0 == 0)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.SetChamberIndexWithShell(-1f);
		}
	}

	// Token: 0x0400991E RID: 39198
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400991F RID: 39199
	[NonSerialized]
	public int Int_1;

	// Token: 0x02002FD6 RID: 12246
	public struct GStruct360 : GInterface320
	{
		// Token: 0x17003133 RID: 12595
		// (get) Token: 0x06013A3D RID: 80445 RVA: 0x0024D256 File Offset: 0x0024B456
		// (set) Token: 0x06013A3E RID: 80446 RVA: 0x0024D25E File Offset: 0x0024B45E
		public Task MagAppeared { readonly get; set; }

		// Token: 0x17003134 RID: 12596
		// (get) Token: 0x06013A3F RID: 80447 RVA: 0x0024D267 File Offset: 0x0024B467
		// (set) Token: 0x06013A40 RID: 80448 RVA: 0x0024D26F File Offset: 0x0024B46F
		public Task RemoveShells { readonly get; set; }

		// Token: 0x17003135 RID: 12597
		// (get) Token: 0x06013A41 RID: 80449 RVA: 0x0024D278 File Offset: 0x0024B478
		// (set) Token: 0x06013A42 RID: 80450 RVA: 0x0024D280 File Offset: 0x0024B480
		public Task Complete { readonly get; set; }

		// Token: 0x0401070F RID: 67343
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x04010710 RID: 67344
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;

		// Token: 0x04010711 RID: 67345
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_2;
	}

	// Token: 0x02002FD7 RID: 12247
	[CompilerGenerated]
	public class Class2216
	{
		// Token: 0x06013A44 RID: 80452 RVA: 0x0024D291 File Offset: 0x0024B491
		public void method_0()
		{
			this.removeShells.Complete();
		}

		// Token: 0x06013A45 RID: 80453 RVA: 0x0024D29E File Offset: 0x0024B49E
		public void method_1()
		{
			this.magAppeared.Complete();
		}

		// Token: 0x06013A46 RID: 80454 RVA: 0x006D5CA0 File Offset: 0x006D3EA0
		public void method_2()
		{
			this.gclass2942_0.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
			this.gclass2942_0.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(false);
			this.addAmmoInMag.Complete();
		}

		// Token: 0x04010712 RID: 67346
		public TaskCompletionClass removeShells;

		// Token: 0x04010713 RID: 67347
		public TaskCompletionClass magAppeared;

		// Token: 0x04010714 RID: 67348
		public GClass2942 gclass2942_0;

		// Token: 0x04010715 RID: 67349
		public TaskCompletionClass addAmmoInMag;
	}
}
