using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;

// Token: 0x020017DA RID: 6106
public class GClass2945 : GClass2905<GClass2880, GClass2945.GStruct363>
{
	// Token: 0x0600C16B RID: 49515 RVA: 0x001F8470 File Offset: 0x001F6670
	public static GClass2945 CreateInstance()
	{
		return new GClass2945();
	}

	// Token: 0x0600C16C RID: 49516 RVA: 0x0053EF38 File Offset: 0x0053D138
	public override GClass2945.GStruct363 Start(GClass2880 input)
	{
		GClass2945.Class2218 @class = new GClass2945.Class2218();
		@class.input = input;
		@class.gclass2945_0 = this;
		@class.removeAmmoFromChamber = new TaskCompletionClass();
		@class.addAmmoInChamber = new TaskCompletionClass();
		@class.shellEject = new TaskCompletionClass();
		@class.malfunctionOff = new TaskCompletionClass();
		this.BaseAnimationHandsController_0.HandsAnimator.SetLayerWeight(this.BaseAnimationHandsController_0.HandsAnimator.MALFUNCTION_LAYER_INDEX, 0);
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.BaseAnimationHandsController_0.HandsAnimator.Malfunction((int)@class.input.MalfunctionState);
		this.BaseAnimationHandsController_0.HandsAnimator.MalfunctionRepair(true);
		this.BaseAnimationHandsController_0.HandsAnimator.MisfireSlideUnknown(false);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoOnMag(@class.input.AmmoInMag);
		GClass2904 callbacks = base.Callbacks;
		callbacks.RemoveAmmoFromChamber = (Action)Delegate.Combine(callbacks.RemoveAmmoFromChamber, new Action(@class.method_0));
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.AddAmmoInChamber = (Action)Delegate.Combine(callbacks2.AddAmmoInChamber, new Action(@class.method_1));
		GClass2904 callbacks3 = base.Callbacks;
		callbacks3.ShellEject = (Action)Delegate.Combine(callbacks3.ShellEject, new Action(@class.method_2));
		GClass2904 callbacks4 = base.Callbacks;
		callbacks4.MalfunctionOff = (Action)Delegate.Combine(callbacks4.MalfunctionOff, new Action(@class.method_3));
		return new GClass2945.GStruct363
		{
			Complete = @class.malfunctionOff.Task,
			RemoveAmmoFromChamber = @class.removeAmmoFromChamber.Task,
			ShellEject = @class.shellEject.Task,
			AddAmmoInChamber = @class.addAmmoInChamber.Task,
			MalfunctionOff = @class.malfunctionOff.Task
		};
	}

	// Token: 0x0600C16D RID: 49517 RVA: 0x0053F118 File Offset: 0x0053D318
	public override void FastForward()
	{
		Action removeAmmoFromChamber = base.Callbacks.RemoveAmmoFromChamber;
		if (removeAmmoFromChamber != null)
		{
			removeAmmoFromChamber();
		}
		Action addAmmoInChamber = base.Callbacks.AddAmmoInChamber;
		if (addAmmoInChamber != null)
		{
			addAmmoInChamber();
		}
		Action shellEject = base.Callbacks.ShellEject;
		if (shellEject != null)
		{
			shellEject();
		}
		Action malfunctionOff = base.Callbacks.MalfunctionOff;
		if (malfunctionOff == null)
		{
			return;
		}
		malfunctionOff();
	}

	// Token: 0x02002FDB RID: 12251
	public struct GStruct363 : GInterface320
	{
		// Token: 0x1700313A RID: 12602
		// (get) Token: 0x06013A53 RID: 80467 RVA: 0x0024D341 File Offset: 0x0024B541
		// (set) Token: 0x06013A54 RID: 80468 RVA: 0x0024D349 File Offset: 0x0024B549
		public Task Complete { readonly get; set; }

		// Token: 0x1700313B RID: 12603
		// (get) Token: 0x06013A55 RID: 80469 RVA: 0x0024D352 File Offset: 0x0024B552
		// (set) Token: 0x06013A56 RID: 80470 RVA: 0x0024D35A File Offset: 0x0024B55A
		public Task RemoveAmmoFromChamber { readonly get; set; }

		// Token: 0x1700313C RID: 12604
		// (get) Token: 0x06013A57 RID: 80471 RVA: 0x0024D363 File Offset: 0x0024B563
		// (set) Token: 0x06013A58 RID: 80472 RVA: 0x0024D36B File Offset: 0x0024B56B
		public Task AddAmmoInChamber { readonly get; set; }

		// Token: 0x1700313D RID: 12605
		// (get) Token: 0x06013A59 RID: 80473 RVA: 0x0024D374 File Offset: 0x0024B574
		// (set) Token: 0x06013A5A RID: 80474 RVA: 0x0024D37C File Offset: 0x0024B57C
		public Task MalfunctionOff { readonly get; set; }

		// Token: 0x1700313E RID: 12606
		// (get) Token: 0x06013A5B RID: 80475 RVA: 0x0024D385 File Offset: 0x0024B585
		// (set) Token: 0x06013A5C RID: 80476 RVA: 0x0024D38D File Offset: 0x0024B58D
		public Task ShellEject { readonly get; set; }

		// Token: 0x04010720 RID: 67360
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x04010721 RID: 67361
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;

		// Token: 0x04010722 RID: 67362
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_2;

		// Token: 0x04010723 RID: 67363
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_3;

		// Token: 0x04010724 RID: 67364
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_4;
	}

	// Token: 0x02002FDC RID: 12252
	[CompilerGenerated]
	public class Class2218
	{
		// Token: 0x06013A5E RID: 80478 RVA: 0x0024D39E File Offset: 0x0024B59E
		public void method_0()
		{
			this.removeAmmoFromChamber.Complete();
		}

		// Token: 0x06013A5F RID: 80479 RVA: 0x0024D3AB File Offset: 0x0024B5AB
		public void method_1()
		{
			this.addAmmoInChamber.Complete();
			if (this.input.AmmoToLoadAfterRepair != null)
			{
				this.gclass2945_0.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(1f);
			}
		}

		// Token: 0x06013A60 RID: 80480 RVA: 0x0024D3E4 File Offset: 0x0024B5E4
		public void method_2()
		{
			this.shellEject.Complete();
		}

		// Token: 0x06013A61 RID: 80481 RVA: 0x0024D3F1 File Offset: 0x0024B5F1
		public void method_3()
		{
			this.gclass2945_0.BaseAnimationHandsController_0.HandsAnimator.MalfunctionRepair(false);
			this.gclass2945_0.BaseAnimationHandsController_0.HandsAnimator.Malfunction(0);
			this.malfunctionOff.Complete();
		}

		// Token: 0x04010725 RID: 67365
		public TaskCompletionClass removeAmmoFromChamber;

		// Token: 0x04010726 RID: 67366
		public TaskCompletionClass addAmmoInChamber;

		// Token: 0x04010727 RID: 67367
		public GClass2880 input;

		// Token: 0x04010728 RID: 67368
		public GClass2945 gclass2945_0;

		// Token: 0x04010729 RID: 67369
		public TaskCompletionClass shellEject;

		// Token: 0x0401072A RID: 67370
		public TaskCompletionClass malfunctionOff;
	}
}
