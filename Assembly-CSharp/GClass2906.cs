using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x02001783 RID: 6019
public class GClass2906 : GClass2905<GClass2809, GClass2906.GStruct335>
{
	// Token: 0x0600BD1B RID: 48411 RVA: 0x001F54F7 File Offset: 0x001F36F7
	public static GClass2906 CreateInstance()
	{
		return new GClass2906();
	}

	// Token: 0x0600BD1C RID: 48412 RVA: 0x0052FFD4 File Offset: 0x0052E1D4
	public override GClass2906.GStruct335 Start(GClass2809 input)
	{
		this.TaskCompletionClass = this.TaskCompletionClass.WithCompleteByTimeout("DryShotFireHandsOperation", 0.1f, new Action(this.FastForward));
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.SetFire(true);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(0f);
		GClass2904 callbacks = base.Callbacks;
		callbacks.DryFireSound = (Action)Delegate.Combine(callbacks.DryFireSound, new Action(this.method_0));
		return new GClass2906.GStruct335
		{
			Complete = this.TaskCompletionClass.Task,
			Sound = this.TaskCompletionClass.Task
		};
	}

	// Token: 0x0600BD1D RID: 48413 RVA: 0x001F54FE File Offset: 0x001F36FE
	public override void FastForward()
	{
		Action dryFireSound = base.Callbacks.DryFireSound;
		if (dryFireSound == null)
		{
			return;
		}
		dryFireSound();
	}

	// Token: 0x0600BD1F RID: 48415 RVA: 0x001F5528 File Offset: 0x001F3728
	[CompilerGenerated]
	public void method_0()
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetFire(false);
		this.TaskCompletionClass.Complete();
	}

	// Token: 0x040096E4 RID: 38628
	[NonSerialized]
	public TaskCompletionClass TaskCompletionClass = new TaskCompletionClass();

	// Token: 0x02002F4E RID: 12110
	public struct GStruct335 : GInterface320
	{
		// Token: 0x170030F7 RID: 12535
		// (get) Token: 0x060138AD RID: 80045 RVA: 0x0024C3CD File Offset: 0x0024A5CD
		// (set) Token: 0x060138AE RID: 80046 RVA: 0x0024C3D5 File Offset: 0x0024A5D5
		public Task Complete { readonly get; set; }

		// Token: 0x170030F8 RID: 12536
		// (get) Token: 0x060138AF RID: 80047 RVA: 0x0024C3DE File Offset: 0x0024A5DE
		// (set) Token: 0x060138B0 RID: 80048 RVA: 0x0024C3E6 File Offset: 0x0024A5E6
		public Task Sound { readonly get; set; }

		// Token: 0x04010504 RID: 66820
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x04010505 RID: 66821
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;
	}
}
