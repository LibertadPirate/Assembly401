using System;
using System.Runtime.CompilerServices;

// Token: 0x02001785 RID: 6021
public class GClass2908 : GClass2905<GStruct334, GInterface320>
{
	// Token: 0x0600BD28 RID: 48424 RVA: 0x001F5595 File Offset: 0x001F3795
	public static GClass2908 CreateInstance()
	{
		return new GClass2908();
	}

	// Token: 0x0600BD29 RID: 48425 RVA: 0x00530354 File Offset: 0x0052E554
	public override GInterface320 Start(GStruct334 input)
	{
		GClass2908.Class2163 @class = new GClass2908.Class2163();
		@class.gclass2908_0 = this;
		@class.complete = new TaskCompletionClass();
		this.BaseAnimationHandsController_0.HandsAnimator.SetRollCylinder(true);
		GClass2904 callbacks = base.Callbacks;
		callbacks.OnMagHide = (Action)Delegate.Combine(callbacks.OnMagHide, new Action(@class.method_0));
		return new GStruct333(@class.complete.Task);
	}

	// Token: 0x0600BD2A RID: 48426 RVA: 0x001F559C File Offset: 0x001F379C
	public override void FastForward()
	{
		Action onMagHide = base.Callbacks.OnMagHide;
		if (onMagHide == null)
		{
			return;
		}
		onMagHide();
	}

	// Token: 0x02002F50 RID: 12112
	[CompilerGenerated]
	public class Class2163
	{
		// Token: 0x060138B8 RID: 80056 RVA: 0x0024C46B File Offset: 0x0024A66B
		public void method_0()
		{
			this.gclass2908_0.BaseAnimationHandsController_0.HandsAnimator.SetRollCylinder(false);
			this.complete.Complete();
		}

		// Token: 0x0401050C RID: 66828
		public GClass2908 gclass2908_0;

		// Token: 0x0401050D RID: 66829
		public TaskCompletionClass complete;
	}
}
