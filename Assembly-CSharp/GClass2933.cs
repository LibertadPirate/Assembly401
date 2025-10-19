using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;

// Token: 0x020017CE RID: 6094
public class GClass2933 : GClass2905<GClass2870, GClass2933.GStruct355>
{
	// Token: 0x0600C12E RID: 49454 RVA: 0x001F8194 File Offset: 0x001F6394
	public static GClass2933 CreateInstance()
	{
		return new GClass2933();
	}

	// Token: 0x0600C12F RID: 49455 RVA: 0x0053DA64 File Offset: 0x0053BC64
	public override GClass2933.GStruct355 Start(GClass2870 input)
	{
		GClass2933.Class2211 @class = new GClass2933.Class2211();
		@class.gclass2933_0 = this;
		@class.input = input;
		@class.onComplete = new TaskCompletionClass();
		@class.onShellEject = new TaskCompletionClass();
		@class.removeAmmo = new TaskCompletionClass();
		if (@class.input.MalfunctionState != Weapon.EMalfunctionState.None)
		{
			if (@class.input.MalfunctionState != Weapon.EMalfunctionState.Misfire)
			{
				this.BaseAnimationHandsController_0.HandsAnimator.Malfunction((int)@class.input.MalfunctionState);
				this.BaseAnimationHandsController_0.HandsAnimator.MalfunctionRepair(false);
				this.BaseAnimationHandsController_0.HandsAnimator.MisfireSlideUnknown(true);
				GClass2904 callbacks = base.Callbacks;
				callbacks.ShellEject = (Action)Delegate.Combine(callbacks.ShellEject, new Action(@class.method_0));
				GClass2904 callbacks2 = base.Callbacks;
				callbacks2.RemoveAmmoFromChamber = (Action)Delegate.Combine(callbacks2.RemoveAmmoFromChamber, new Action(@class.method_1));
				GClass2904 callbacks3 = base.Callbacks;
				callbacks3.MalfunctionOff = (Action)Delegate.Combine(callbacks3.MalfunctionOff, new Action(@class.method_2));
				if (@class.input.MalfunctionState == Weapon.EMalfunctionState.Misfire)
				{
					return new GClass2933.GStruct355
					{
						Complete = @class.onComplete.Task
					};
				}
				return new GClass2933.GStruct355
				{
					Complete = @class.onComplete.Task,
					ShellEject = @class.onShellEject.Task,
					RemoveAmmo = @class.removeAmmo.Task
				};
			}
		}
		this.BaseAnimationHandsController_0.HandsAnimator.MalfunctionRepair(false);
		this.BaseAnimationHandsController_0.HandsAnimator.Malfunction(0);
		@class.onComplete.Complete();
		return new GClass2933.GStruct355
		{
			Complete = @class.onComplete.Task
		};
	}

	// Token: 0x0600C130 RID: 49456 RVA: 0x0053DC30 File Offset: 0x0053BE30
	public override void FastForward()
	{
		Action shellEject = base.Callbacks.ShellEject;
		if (shellEject != null)
		{
			shellEject();
		}
		Action removeAmmoFromChamber = base.Callbacks.RemoveAmmoFromChamber;
		if (removeAmmoFromChamber != null)
		{
			removeAmmoFromChamber();
		}
		Action malfunctionOff = base.Callbacks.MalfunctionOff;
		if (malfunctionOff == null)
		{
			return;
		}
		malfunctionOff();
	}

	// Token: 0x02002FCC RID: 12236
	public struct GStruct355 : GInterface320
	{
		// Token: 0x17003124 RID: 12580
		// (get) Token: 0x06013A0E RID: 80398 RVA: 0x0024D05B File Offset: 0x0024B25B
		// (set) Token: 0x06013A0F RID: 80399 RVA: 0x0024D063 File Offset: 0x0024B263
		public Task Complete { readonly get; set; }

		// Token: 0x17003125 RID: 12581
		// (get) Token: 0x06013A10 RID: 80400 RVA: 0x0024D06C File Offset: 0x0024B26C
		// (set) Token: 0x06013A11 RID: 80401 RVA: 0x0024D074 File Offset: 0x0024B274
		public Task ShellEject { readonly get; set; }

		// Token: 0x17003126 RID: 12582
		// (get) Token: 0x06013A12 RID: 80402 RVA: 0x0024D07D File Offset: 0x0024B27D
		// (set) Token: 0x06013A13 RID: 80403 RVA: 0x0024D085 File Offset: 0x0024B285
		public Task RemoveAmmo { readonly get; set; }

		// Token: 0x040106F0 RID: 67312
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x040106F1 RID: 67313
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;

		// Token: 0x040106F2 RID: 67314
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_2;
	}

	// Token: 0x02002FCD RID: 12237
	[CompilerGenerated]
	public class Class2211
	{
		// Token: 0x06013A15 RID: 80405 RVA: 0x0024D096 File Offset: 0x0024B296
		public void method_0()
		{
			this.onShellEject.Complete();
		}

		// Token: 0x06013A16 RID: 80406 RVA: 0x0024D0A3 File Offset: 0x0024B2A3
		public void method_1()
		{
			this.gclass2933_0.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber((float)(1 - ((this.input.AmmoWillBeLoadedToChamber != null) ? 1 : 0)));
			this.removeAmmo.Complete();
		}

		// Token: 0x06013A17 RID: 80407 RVA: 0x006D59F4 File Offset: 0x006D3BF4
		public void method_2()
		{
			this.gclass2933_0.BaseAnimationHandsController_0.HandsAnimator.SetLayerWeight(this.gclass2933_0.BaseAnimationHandsController_0.HandsAnimator.MALFUNCTION_LAYER_INDEX, 1);
			this.gclass2933_0.BaseAnimationHandsController_0.HandsAnimator.MalfunctionRepair(false);
			this.gclass2933_0.BaseAnimationHandsController_0.HandsAnimator.Malfunction(-1);
			this.onComplete.Complete();
		}

		// Token: 0x040106F3 RID: 67315
		public TaskCompletionClass onShellEject;

		// Token: 0x040106F4 RID: 67316
		public GClass2933 gclass2933_0;

		// Token: 0x040106F5 RID: 67317
		public GClass2870 input;

		// Token: 0x040106F6 RID: 67318
		public TaskCompletionClass removeAmmo;

		// Token: 0x040106F7 RID: 67319
		public TaskCompletionClass onComplete;
	}
}
