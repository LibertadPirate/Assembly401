using System;
using System.Runtime.CompilerServices;

// Token: 0x020017BA RID: 6074
public class GClass2913 : GClass2905<GStruct334, GInterface320>
{
	// Token: 0x0600C0D3 RID: 49363 RVA: 0x001F7E4F File Offset: 0x001F604F
	public static GClass2913 CreateInstance()
	{
		return new GClass2913();
	}

	// Token: 0x0600C0D4 RID: 49364 RVA: 0x0053CB10 File Offset: 0x0053AD10
	public override GInterface320 Start(GStruct334 input)
	{
		TaskCompletionClass taskCompletionClass = new TaskCompletionClass();
		this.BaseAnimationHandsController_0.HandsAnimator.SetupMod(true);
		this.BaseAnimationHandsController_0.HandsAnimator.SetFire(false);
		GClass2904 callbacks = base.Callbacks;
		callbacks.OnModChanged = (Action)Delegate.Combine(callbacks.OnModChanged, new Action(this.method_0));
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.OnModChanged = (Action)Delegate.Combine(callbacks2.OnModChanged, new Action(taskCompletionClass.Complete));
		return new GStruct333(taskCompletionClass.Task);
	}

	// Token: 0x0600C0D5 RID: 49365 RVA: 0x001F7E56 File Offset: 0x001F6056
	public override void FastForward()
	{
		Action onModChanged = base.Callbacks.OnModChanged;
		if (onModChanged == null)
		{
			return;
		}
		onModChanged();
	}

	// Token: 0x0600C0D7 RID: 49367 RVA: 0x001F7E75 File Offset: 0x001F6075
	[CompilerGenerated]
	public void method_0()
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetupMod(false);
	}
}
