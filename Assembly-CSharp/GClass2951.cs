using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x020017E1 RID: 6113
public class GClass2951 : GClass2905<GClass2891, GClass2951.GStruct365>
{
	// Token: 0x0600C189 RID: 49545 RVA: 0x001F853C File Offset: 0x001F673C
	public static GClass2951 CreateInstance()
	{
		return new GClass2951();
	}

	// Token: 0x17001EE1 RID: 7905
	// (get) Token: 0x0600C18A RID: 49546 RVA: 0x001F8543 File Offset: 0x001F6743
	public override bool CanFastForward
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600C18B RID: 49547 RVA: 0x0053F4D4 File Offset: 0x0053D6D4
	public override GClass2951.GStruct365 Start(GClass2891 input)
	{
		GClass2951.Class2219 @class = new GClass2951.Class2219();
		@class.gclass2951_0 = this;
		TaskCompletionClass taskCompletionClass = new TaskCompletionClass();
		@class.magShow = new TaskCompletionClass();
		@class.addAmmoInChamber = new TaskCompletionClass();
		this.Bool_0 = (input.ShellToUnload != null);
		this.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(this.Bool_0 ? 1 : 0);
		this.BaseAnimationHandsController_0.HandsAnimator.Reload(true);
		this.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(true);
		if (this.Bool_0)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(0f);
			GClass2904 callbacks = base.Callbacks;
			callbacks.ShellEject = (Action)Delegate.Combine(callbacks.ShellEject, new Action(taskCompletionClass.Complete));
		}
		else
		{
			taskCompletionClass.Complete();
		}
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.OnMagShow = (Action)Delegate.Combine(callbacks2.OnMagShow, new Action(@class.method_0));
		GClass2904 callbacks3 = base.Callbacks;
		callbacks3.AddAmmoInChamber = (Action)Delegate.Combine(callbacks3.AddAmmoInChamber, new Action(@class.method_1));
		return new GClass2951.GStruct365
		{
			Complete = @class.addAmmoInChamber.Task,
			ShellEject = taskCompletionClass.Task,
			MagShow = @class.magShow.Task,
			AddAmmoInChamber = @class.addAmmoInChamber.Task
		};
	}

	// Token: 0x0600C18C RID: 49548 RVA: 0x0053F640 File Offset: 0x0053D840
	public override void FastForward()
	{
		if (this.Bool_0)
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

	// Token: 0x04009924 RID: 39204
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002FE0 RID: 12256
	public struct GStruct365 : GInterface320
	{
		// Token: 0x17003140 RID: 12608
		// (get) Token: 0x06013A68 RID: 80488 RVA: 0x0024D457 File Offset: 0x0024B657
		// (set) Token: 0x06013A69 RID: 80489 RVA: 0x0024D45F File Offset: 0x0024B65F
		public Task ShellEject { readonly get; set; }

		// Token: 0x17003141 RID: 12609
		// (get) Token: 0x06013A6A RID: 80490 RVA: 0x0024D468 File Offset: 0x0024B668
		// (set) Token: 0x06013A6B RID: 80491 RVA: 0x0024D470 File Offset: 0x0024B670
		public Task MagShow { readonly get; set; }

		// Token: 0x17003142 RID: 12610
		// (get) Token: 0x06013A6C RID: 80492 RVA: 0x0024D479 File Offset: 0x0024B679
		// (set) Token: 0x06013A6D RID: 80493 RVA: 0x0024D481 File Offset: 0x0024B681
		public Task AddAmmoInChamber { readonly get; set; }

		// Token: 0x17003143 RID: 12611
		// (get) Token: 0x06013A6E RID: 80494 RVA: 0x0024D48A File Offset: 0x0024B68A
		// (set) Token: 0x06013A6F RID: 80495 RVA: 0x0024D492 File Offset: 0x0024B692
		public Task Complete { readonly get; set; }

		// Token: 0x0401073B RID: 67387
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x0401073C RID: 67388
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;

		// Token: 0x0401073D RID: 67389
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_2;

		// Token: 0x0401073E RID: 67390
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_3;
	}

	// Token: 0x02002FE1 RID: 12257
	[CompilerGenerated]
	public class Class2219
	{
		// Token: 0x06013A71 RID: 80497 RVA: 0x0024D4A3 File Offset: 0x0024B6A3
		public void method_0()
		{
			this.magShow.Complete();
		}

		// Token: 0x06013A72 RID: 80498 RVA: 0x006D6034 File Offset: 0x006D4234
		public void method_1()
		{
			this.gclass2951_0.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(1f);
			this.gclass2951_0.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(0);
			this.gclass2951_0.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(false);
			this.addAmmoInChamber.Complete();
		}

		// Token: 0x0401073F RID: 67391
		public TaskCompletionClass magShow;

		// Token: 0x04010740 RID: 67392
		public GClass2951 gclass2951_0;

		// Token: 0x04010741 RID: 67393
		public TaskCompletionClass addAmmoInChamber;
	}
}
