using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;

// Token: 0x020017D1 RID: 6097
public class GClass2936 : GClass2905<GClass2872, GClass2936.GStruct356>
{
	// Token: 0x0600C13B RID: 49467 RVA: 0x001F81E5 File Offset: 0x001F63E5
	public static GClass2936 CreateInstance()
	{
		return new GClass2936();
	}

	// Token: 0x0600C13C RID: 49468 RVA: 0x0053DD68 File Offset: 0x0053BF68
	public override GClass2936.GStruct356 Start(GClass2872 input)
	{
		GClass2936.Class2212 @class = new GClass2936.Class2212();
		@class.gclass2936_0 = this;
		@class.input = input;
		TaskCompletionClass taskCompletionClass = new TaskCompletionClass();
		TaskCompletionClass taskCompletionClass2 = new TaskCompletionClass();
		this.BaseAnimationHandsController_0.HandsAnimator.SetMagInWeapon(true);
		this.BaseAnimationHandsController_0.HandsAnimator.PullOutMagInInventoryMode();
		this.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(false);
		this.BaseAnimationHandsController_0.HandsAnimator.ResetInsertMagInInventoryMode();
		this.BaseAnimationHandsController_0.HandsAnimator.SetFire(false);
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber((float)@class.input.AmmoInChamber);
		this.BaseAnimationHandsController_0.HandsAnimator.SetIsExternalMag(true);
		this.BaseAnimationHandsController_0.HandsAnimator.SetMagTypeCurrent(@class.input.MagTypeCurrent);
		if (@class.input.Boltcatch)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.SetBoltCatch(false);
		}
		GClass2904 callbacks = base.Callbacks;
		callbacks.OnMagOut = (Action)Delegate.Combine(callbacks.OnMagOut, new Action(@class.method_0));
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.OnMagOut = (Action)Delegate.Combine(callbacks2.OnMagOut, new Action(taskCompletionClass2.Complete));
		GClass2904 callbacks3 = base.Callbacks;
		callbacks3.OnMagHide = (Action)Delegate.Combine(callbacks3.OnMagHide, new Action(taskCompletionClass.Complete));
		return new GClass2936.GStruct356
		{
			Complete = taskCompletionClass2.Task,
			MagHide = taskCompletionClass.Task,
			MagOut = taskCompletionClass2.Task
		};
	}

	// Token: 0x0600C13D RID: 49469 RVA: 0x001F81EC File Offset: 0x001F63EC
	public override void Transition(Type toOperation, GInterface322 operation)
	{
		GClass2904 callbacks = operation.Callbacks;
		callbacks.OnMagHide = (Action)Delegate.Combine(callbacks.OnMagHide, base.Callbacks.OnMagHide);
	}

	// Token: 0x0600C13E RID: 49470 RVA: 0x001F8214 File Offset: 0x001F6414
	public override void FastForward()
	{
		Action onMagOut = base.Callbacks.OnMagOut;
		if (onMagOut != null)
		{
			onMagOut();
		}
		Action onMagHide = base.Callbacks.OnMagHide;
		if (onMagHide == null)
		{
			return;
		}
		onMagHide();
	}

	// Token: 0x02002FCE RID: 12238
	public struct GStruct356 : GInterface320
	{
		// Token: 0x17003127 RID: 12583
		// (get) Token: 0x06013A18 RID: 80408 RVA: 0x0024D0DE File Offset: 0x0024B2DE
		// (set) Token: 0x06013A19 RID: 80409 RVA: 0x0024D0E6 File Offset: 0x0024B2E6
		public Task Complete { readonly get; set; }

		// Token: 0x17003128 RID: 12584
		// (get) Token: 0x06013A1A RID: 80410 RVA: 0x0024D0EF File Offset: 0x0024B2EF
		// (set) Token: 0x06013A1B RID: 80411 RVA: 0x0024D0F7 File Offset: 0x0024B2F7
		public Task MagHide { readonly get; set; }

		// Token: 0x17003129 RID: 12585
		// (get) Token: 0x06013A1C RID: 80412 RVA: 0x0024D100 File Offset: 0x0024B300
		// (set) Token: 0x06013A1D RID: 80413 RVA: 0x0024D108 File Offset: 0x0024B308
		public Task MagOut { readonly get; set; }

		// Token: 0x040106F8 RID: 67320
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x040106F9 RID: 67321
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;

		// Token: 0x040106FA RID: 67322
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_2;
	}

	// Token: 0x02002FCF RID: 12239
	[CompilerGenerated]
	public class Class2212
	{
		// Token: 0x06013A1F RID: 80415 RVA: 0x006D5A64 File Offset: 0x006D3C64
		public void method_0()
		{
			this.gclass2936_0.BaseAnimationHandsController_0.HandsAnimator.SetAmmoOnMag(0);
			this.gclass2936_0.BaseAnimationHandsController_0.HandsAnimator.SetMagInWeapon(false);
			if (this.input.InMisfireMalfunction)
			{
				this.gclass2936_0.BaseAnimationHandsController_0.HandsAnimator.Malfunction(0);
			}
		}

		// Token: 0x040106FB RID: 67323
		public GClass2936 gclass2936_0;

		// Token: 0x040106FC RID: 67324
		public GClass2872 input;
	}
}
