using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;

// Token: 0x020017BF RID: 6079
public class GClass2918 : GClass2905<GClass2861, GClass2918.GStruct347>
{
	// Token: 0x0600C0EB RID: 49387 RVA: 0x001F7F47 File Offset: 0x001F6147
	public static GClass2918 CreateInstance()
	{
		return new GClass2918();
	}

	// Token: 0x0600C0EC RID: 49388 RVA: 0x0053CDB0 File Offset: 0x0053AFB0
	public override GClass2918.GStruct347 Start(GClass2861 input)
	{
		GClass2918.Class2204 @class = new GClass2918.Class2204();
		@class.gclass2918_0 = this;
		@class.magHide = new TaskCompletionClass();
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.Discharge(true);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(1f);
		this.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(0);
		GClass2904 callbacks = base.Callbacks;
		callbacks.OnMagHide = (Action)Delegate.Combine(callbacks.OnMagHide, new Action(@class.method_0));
		return new GClass2918.GStruct347
		{
			Complete = @class.magHide.Task,
			MagHide = @class.magHide.Task
		};
	}

	// Token: 0x0600C0ED RID: 49389 RVA: 0x001F7F4E File Offset: 0x001F614E
	public override void FastForward()
	{
		Action onMagHide = base.Callbacks.OnMagHide;
		if (onMagHide == null)
		{
			return;
		}
		onMagHide();
	}

	// Token: 0x02002FBD RID: 12221
	public struct GStruct347 : GInterface320
	{
		// Token: 0x17003110 RID: 12560
		// (get) Token: 0x060139D3 RID: 80339 RVA: 0x0024CE43 File Offset: 0x0024B043
		// (set) Token: 0x060139D4 RID: 80340 RVA: 0x0024CE4B File Offset: 0x0024B04B
		public Task Complete { readonly get; set; }

		// Token: 0x17003111 RID: 12561
		// (get) Token: 0x060139D5 RID: 80341 RVA: 0x0024CE54 File Offset: 0x0024B054
		// (set) Token: 0x060139D6 RID: 80342 RVA: 0x0024CE5C File Offset: 0x0024B05C
		public Task MagHide { readonly get; set; }

		// Token: 0x040106C6 RID: 67270
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x040106C7 RID: 67271
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;
	}

	// Token: 0x02002FBE RID: 12222
	[CompilerGenerated]
	public class Class2204
	{
		// Token: 0x060139D8 RID: 80344 RVA: 0x006D5738 File Offset: 0x006D3938
		public void method_0()
		{
			this.magHide.Complete();
			this.gclass2918_0.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(0f);
			this.gclass2918_0.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(0);
			this.gclass2918_0.BaseAnimationHandsController_0.HandsAnimator.Discharge(false);
			this.gclass2918_0.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
		}

		// Token: 0x040106C8 RID: 67272
		public TaskCompletionClass magHide;

		// Token: 0x040106C9 RID: 67273
		public GClass2918 gclass2918_0;
	}
}
