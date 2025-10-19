using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;

// Token: 0x020017BD RID: 6077
public class GClass2916 : GClass2905<GClass2859, GClass2916.GStruct345>
{
	// Token: 0x0600C0E3 RID: 49379 RVA: 0x001F7EFB File Offset: 0x001F60FB
	public static GClass2916 CreateInstance()
	{
		return new GClass2916();
	}

	// Token: 0x0600C0E4 RID: 49380 RVA: 0x0053CBF4 File Offset: 0x0053ADF4
	public override GClass2916.GStruct345 Start(GClass2859 input)
	{
		GClass2916.Class2202 @class = new GClass2916.Class2202();
		@class.gclass2916_0 = this;
		@class.magShow = new TaskCompletionClass();
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.Discharge(input.DischargeAmmo);
		this.BaseAnimationHandsController_0.HandsAnimator.SetCamoraIndexForUnloadAmmo(input.CamoraIndex);
		GClass2904 callbacks = base.Callbacks;
		callbacks.OnMagShow = (Action)Delegate.Combine(callbacks.OnMagShow, new Action(@class.method_0));
		return new GClass2916.GStruct345
		{
			Complete = @class.magShow.Task,
			MagShow = @class.magShow.Task
		};
	}

	// Token: 0x0600C0E5 RID: 49381 RVA: 0x001F7F02 File Offset: 0x001F6102
	public override void FastForward()
	{
		Action onMagShow = base.Callbacks.OnMagShow;
		if (onMagShow == null)
		{
			return;
		}
		onMagShow();
	}

	// Token: 0x02002FB9 RID: 12217
	public struct GStruct345 : GInterface320
	{
		// Token: 0x1700310C RID: 12556
		// (get) Token: 0x060139C7 RID: 80327 RVA: 0x0024CDEF File Offset: 0x0024AFEF
		// (set) Token: 0x060139C8 RID: 80328 RVA: 0x0024CDF7 File Offset: 0x0024AFF7
		public Task Complete { readonly get; set; }

		// Token: 0x1700310D RID: 12557
		// (get) Token: 0x060139C9 RID: 80329 RVA: 0x0024CE00 File Offset: 0x0024B000
		// (set) Token: 0x060139CA RID: 80330 RVA: 0x0024CE08 File Offset: 0x0024B008
		public Task MagShow { readonly get; set; }

		// Token: 0x040106BD RID: 67261
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x040106BE RID: 67262
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;
	}

	// Token: 0x02002FBA RID: 12218
	[CompilerGenerated]
	public class Class2202
	{
		// Token: 0x060139CC RID: 80332 RVA: 0x006D565C File Offset: 0x006D385C
		public void method_0()
		{
			this.gclass2916_0.BaseAnimationHandsController_0.HandsAnimator.Discharge(false);
			this.magShow.Complete();
			this.gclass2916_0.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
		}

		// Token: 0x040106BF RID: 67263
		public GClass2916 gclass2916_0;

		// Token: 0x040106C0 RID: 67264
		public TaskCompletionClass magShow;
	}
}
