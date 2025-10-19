using System;
using EFT;

// Token: 0x020017D9 RID: 6105
public class GClass2944 : GClass2905<GClass2944.GStruct362, GInterface320>
{
	// Token: 0x0600C165 RID: 49509 RVA: 0x001F8424 File Offset: 0x001F6624
	public static GClass2944 CreateInstance()
	{
		return new GClass2944();
	}

	// Token: 0x17001EDF RID: 7903
	// (get) Token: 0x0600C166 RID: 49510 RVA: 0x001F842B File Offset: 0x001F662B
	public override bool CanFastForward
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600C167 RID: 49511 RVA: 0x0053EE50 File Offset: 0x0053D050
	public override GInterface320 Start(GClass2944.GStruct362 input)
	{
		TaskCompletionClass taskCompletionClass = new TaskCompletionClass().WithCompleteByTimeout("RemoveHandsOperation", 3f, null);
		GClass2904 callbacks = base.Callbacks;
		callbacks.OnWeapOut = (Action)Delegate.Combine(callbacks.OnWeapOut, new Action(taskCompletionClass.Complete));
		this.BaseAnimationHandsController_0.HandsAnimator.SetAnimationSpeed(1f);
		this.BaseAnimationHandsController_0.HandsAnimator.SetSpeedParameters(1f, input.animationSpeed);
		this.BaseAnimationHandsController_0.HandsAnimator.SetFastHide(input.fastHide);
		this.BaseAnimationHandsController_0.HandsAnimator.SetActiveParam(false, true);
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		if (this.BaseAnimationHandsController_0.IsCompleted || this.Bool_0)
		{
			taskCompletionClass.Complete();
		}
		return new GStruct333(taskCompletionClass.Task);
	}

	// Token: 0x0600C168 RID: 49512 RVA: 0x001F842E File Offset: 0x001F662E
	public override void Entry(GInterface322 from)
	{
		base.Entry(from);
		this.Bool_0 = (from is GClass2924 || from is GClass2937);
	}

	// Token: 0x0600C169 RID: 49513 RVA: 0x001F8451 File Offset: 0x001F6651
	public override void FastForward()
	{
		Action onWeapOut = base.Callbacks.OnWeapOut;
		if (onWeapOut == null)
		{
			return;
		}
		onWeapOut();
	}

	// Token: 0x04009922 RID: 39202
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002FDA RID: 12250
	public struct GStruct362
	{
		// Token: 0x0401071E RID: 67358
		public float animationSpeed;

		// Token: 0x0401071F RID: 67359
		public bool fastHide;
	}
}
