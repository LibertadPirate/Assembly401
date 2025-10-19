using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x020017C2 RID: 6082
public class GClass2921 : GClass2905<GClass2921.GStruct349, GInterface320>
{
	// Token: 0x0600C0F9 RID: 49401 RVA: 0x001F7FCE File Offset: 0x001F61CE
	public static GClass2921 CreateInstance()
	{
		return new GClass2921();
	}

	// Token: 0x0600C0FA RID: 49402 RVA: 0x0053CFD8 File Offset: 0x0053B1D8
	public override GInterface320 Start(GClass2921.GStruct349 input)
	{
		GClass2921.Class2205 @class = new GClass2921.Class2205();
		@class.input = input;
		@class.gclass2921_0 = this;
		@class.completeTask = new TaskCompletionClass();
		if (@class.input.inInventory)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
			this.BaseAnimationHandsController_0.HandsAnimator.SetInventory(false);
		}
		this.BaseAnimationHandsController_0.HandsAnimator.Fold(@class.input.value);
		this.BaseAnimationHandsController_0.HandsAnimator.TriggerFold();
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.WEAPON_SIZE_MODIFIER_PARAM_HASH, @class.input.weaponSize);
		GClass2904 callbacks = base.Callbacks;
		callbacks.OnFoldOff = (Action)Delegate.Combine(callbacks.OnFoldOff, new Action(@class.method_0));
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.OnFoldOn = (Action)Delegate.Combine(callbacks2.OnFoldOn, new Action(@class.method_0));
		return new GStruct333(@class.completeTask.Task);
	}

	// Token: 0x0600C0FB RID: 49403 RVA: 0x001F7FD5 File Offset: 0x001F61D5
	public override void FastForward()
	{
		Action onFoldOff = base.Callbacks.OnFoldOff;
		if (onFoldOff == null)
		{
			return;
		}
		onFoldOff();
	}

	// Token: 0x02002FC0 RID: 12224
	public struct GStruct349
	{
		// Token: 0x040106CB RID: 67275
		public bool inInventory;

		// Token: 0x040106CC RID: 67276
		public bool value;

		// Token: 0x040106CD RID: 67277
		public float weaponSize;
	}

	// Token: 0x02002FC1 RID: 12225
	[CompilerGenerated]
	public class Class2205
	{
		// Token: 0x060139DC RID: 80348 RVA: 0x006D57B8 File Offset: 0x006D39B8
		public void method_0()
		{
			if (this.input.inInventory)
			{
				this.gclass2921_0.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
				this.gclass2921_0.BaseAnimationHandsController_0.HandsAnimator.SetInventory(this.input.inInventory);
			}
			this.gclass2921_0.BaseAnimationHandsController_0.HandsAnimator.Fold(!this.input.value);
			this.completeTask.Complete();
		}

		// Token: 0x040106CE RID: 67278
		public GClass2921.GStruct349 input;

		// Token: 0x040106CF RID: 67279
		public GClass2921 gclass2921_0;

		// Token: 0x040106D0 RID: 67280
		public TaskCompletionClass completeTask;
	}
}
