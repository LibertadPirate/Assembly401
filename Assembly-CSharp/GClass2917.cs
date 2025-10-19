using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;

// Token: 0x020017BE RID: 6078
public class GClass2917 : GClass2905<GClass2860, GClass2917.GStruct346>
{
	// Token: 0x0600C0E7 RID: 49383 RVA: 0x001F7F21 File Offset: 0x001F6121
	public static GClass2917 CreateInstance()
	{
		return new GClass2917();
	}

	// Token: 0x0600C0E8 RID: 49384 RVA: 0x0053CCC4 File Offset: 0x0053AEC4
	public override GClass2917.GStruct346 Start(GClass2860 input)
	{
		GClass2917.Class2203 @class = new GClass2917.Class2203();
		@class.gclass2917_0 = this;
		@class.input = input;
		@class.magHide = new TaskCompletionClass();
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.Discharge(true);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(1f);
		this.BaseAnimationHandsController_0.HandsAnimator.SetChamberIndexForLoadUnloadAmmo((float)@class.input.ChamberIndex);
		GClass2904 callbacks = base.Callbacks;
		callbacks.OnMagHide = (Action)Delegate.Combine(callbacks.OnMagHide, new Action(@class.method_0));
		return new GClass2917.GStruct346
		{
			Complete = @class.magHide.Task,
			MagHide = @class.magHide.Task
		};
	}

	// Token: 0x0600C0E9 RID: 49385 RVA: 0x001F7F28 File Offset: 0x001F6128
	public override void FastForward()
	{
		Action onMagHide = base.Callbacks.OnMagHide;
		if (onMagHide == null)
		{
			return;
		}
		onMagHide();
	}

	// Token: 0x02002FBB RID: 12219
	public struct GStruct346 : GInterface320
	{
		// Token: 0x1700310E RID: 12558
		// (get) Token: 0x060139CD RID: 80333 RVA: 0x0024CE19 File Offset: 0x0024B019
		// (set) Token: 0x060139CE RID: 80334 RVA: 0x0024CE21 File Offset: 0x0024B021
		public Task Complete { readonly get; set; }

		// Token: 0x1700310F RID: 12559
		// (get) Token: 0x060139CF RID: 80335 RVA: 0x0024CE2A File Offset: 0x0024B02A
		// (set) Token: 0x060139D0 RID: 80336 RVA: 0x0024CE32 File Offset: 0x0024B032
		public Task MagHide { readonly get; set; }

		// Token: 0x040106C1 RID: 67265
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x040106C2 RID: 67266
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;
	}

	// Token: 0x02002FBC RID: 12220
	[CompilerGenerated]
	public class Class2203
	{
		// Token: 0x060139D2 RID: 80338 RVA: 0x006D56AC File Offset: 0x006D38AC
		public void method_0()
		{
			this.magHide.Complete();
			this.gclass2917_0.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(0f);
			this.gclass2917_0.BaseAnimationHandsController_0.HandsAnimator.Discharge(false);
			if (this.input.InMisfireMalfunction)
			{
				this.gclass2917_0.BaseAnimationHandsController_0.HandsAnimator.Malfunction(0);
			}
			this.gclass2917_0.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
		}

		// Token: 0x040106C3 RID: 67267
		public TaskCompletionClass magHide;

		// Token: 0x040106C4 RID: 67268
		public GClass2917 gclass2917_0;

		// Token: 0x040106C5 RID: 67269
		public GClass2860 input;
	}
}
