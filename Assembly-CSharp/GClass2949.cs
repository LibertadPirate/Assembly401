using System;
using EFT;

// Token: 0x020017DF RID: 6111
public class GClass2949 : GClass2905<float, GInterface320>
{
	// Token: 0x0600C17F RID: 49535 RVA: 0x001F84D5 File Offset: 0x001F66D5
	public static GClass2949 CreateInstance()
	{
		return new GClass2949();
	}

	// Token: 0x17001EE0 RID: 7904
	// (get) Token: 0x0600C180 RID: 49536 RVA: 0x001F84DC File Offset: 0x001F66DC
	public override bool CanFastForward
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600C181 RID: 49537 RVA: 0x0053F39C File Offset: 0x0053D59C
	public override GInterface320 Start(float animationSpeed)
	{
		TaskCompletionClass taskCompletionClass = new TaskCompletionClass().WithCompleteByTimeout("SpawnHandsOperation", 3f, null);
		GStruct333 gstruct = new GStruct333(taskCompletionClass.Task);
		GClass2904 callbacks = base.Callbacks;
		callbacks.OnWeapIn = (Action)Delegate.Combine(callbacks.OnWeapIn, new Action(taskCompletionClass.Complete));
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.OnWeapOut = (Action)Delegate.Combine(callbacks2.OnWeapOut, new Action(this.BaseAnimationHandsController_0.Complete));
		this.BaseAnimationHandsController_0.HandsAnimator.SetAnimationSpeed(animationSpeed);
		return gstruct;
	}

	// Token: 0x0600C182 RID: 49538 RVA: 0x001F84DF File Offset: 0x001F66DF
	public override void FastForward()
	{
		Action onWeapIn = base.Callbacks.OnWeapIn;
		if (onWeapIn != null)
		{
			onWeapIn();
		}
		this.BaseAnimationHandsController_0.BodyAnimator.SetInteger(PlayerAnimator.FIRST_PERSON_ACTION, 1);
	}
}
