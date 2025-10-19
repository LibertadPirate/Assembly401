using System;
using System.Runtime.CompilerServices;

// Token: 0x020017D2 RID: 6098
public class GClass2937 : GClass2905<GClass2937.GStruct357, GInterface320>
{
	// Token: 0x0600C140 RID: 49472 RVA: 0x001F8249 File Offset: 0x001F6449
	public static GClass2937 CreateInstance()
	{
		return new GClass2937();
	}

	// Token: 0x0600C141 RID: 49473 RVA: 0x0053DF10 File Offset: 0x0053C110
	public override GInterface320 Start(GClass2937.GStruct357 input)
	{
		TaskCompletionClass taskCompletionClass = new TaskCompletionClass().WithCompleteByTimeout("QuickUseItemHandsOperation", 3f, null);
		GClass2904 callbacks = base.Callbacks;
		callbacks.OnFireEnd = (Action)Delegate.Combine(callbacks.OnFireEnd, new Action(this.method_0));
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.OnFireEnd = (Action)Delegate.Combine(callbacks2.OnFireEnd, new Action(taskCompletionClass.Complete));
		return new GStruct333(taskCompletionClass.Task);
	}

	// Token: 0x0600C142 RID: 49474 RVA: 0x001F8250 File Offset: 0x001F6450
	public override void FastForward()
	{
		Action onFireEnd = base.Callbacks.OnFireEnd;
		if (onFireEnd == null)
		{
			return;
		}
		onFireEnd();
	}

	// Token: 0x0600C144 RID: 49476 RVA: 0x001F826F File Offset: 0x001F646F
	[CompilerGenerated]
	public void method_0()
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetActiveParam(false, true);
	}

	// Token: 0x02002FD0 RID: 12240
	public struct GStruct357
	{
	}
}
