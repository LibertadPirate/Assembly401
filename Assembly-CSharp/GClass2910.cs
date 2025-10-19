using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x020017B7 RID: 6071
public class GClass2910 : GClass2905<GClass2855, GClass2910.GStruct343>
{
	// Token: 0x0600C0C7 RID: 49351 RVA: 0x001F7D90 File Offset: 0x001F5F90
	public static GClass2910 CreateInstance()
	{
		return new GClass2910();
	}

	// Token: 0x0600C0C8 RID: 49352 RVA: 0x0053CA54 File Offset: 0x0053AC54
	public override GClass2910.GStruct343 Start(GClass2855 input)
	{
		GClass2910.Class2201 @class = new GClass2910.Class2201();
		@class.gclass2910_0 = this;
		@class.shellEject = new TaskCompletionClass();
		@class.complete = new TaskCompletionClass();
		this.BaseAnimationHandsController_0.HandsAnimator.SetBoltActionReload(true);
		GClass2904 callbacks = base.Callbacks;
		callbacks.ShellEject = (Action)Delegate.Combine(callbacks.ShellEject, new Action(@class.method_0));
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.OnFireEnd = (Action)Delegate.Combine(callbacks2.OnFireEnd, new Action(@class.method_1));
		return new GClass2910.GStruct343
		{
			ShellEject = @class.shellEject.Task,
			Complete = @class.complete.Task
		};
	}

	// Token: 0x0600C0C9 RID: 49353 RVA: 0x001F7D97 File Offset: 0x001F5F97
	public override void FastForward()
	{
		Action shellEject = base.Callbacks.ShellEject;
		if (shellEject != null)
		{
			shellEject();
		}
		Action onFireEnd = base.Callbacks.OnFireEnd;
		if (onFireEnd == null)
		{
			return;
		}
		onFireEnd();
	}

	// Token: 0x02002FB6 RID: 12214
	public struct GStruct343 : GInterface320
	{
		// Token: 0x17003109 RID: 12553
		// (get) Token: 0x060139BE RID: 80318 RVA: 0x0024CD84 File Offset: 0x0024AF84
		// (set) Token: 0x060139BF RID: 80319 RVA: 0x0024CD8C File Offset: 0x0024AF8C
		public Task ShellEject { readonly get; set; }

		// Token: 0x1700310A RID: 12554
		// (get) Token: 0x060139C0 RID: 80320 RVA: 0x0024CD95 File Offset: 0x0024AF95
		// (set) Token: 0x060139C1 RID: 80321 RVA: 0x0024CD9D File Offset: 0x0024AF9D
		public Task Complete { readonly get; set; }

		// Token: 0x040106B7 RID: 67255
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x040106B8 RID: 67256
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;
	}

	// Token: 0x02002FB7 RID: 12215
	[CompilerGenerated]
	public class Class2201
	{
		// Token: 0x060139C3 RID: 80323 RVA: 0x0024CDAE File Offset: 0x0024AFAE
		public void method_0()
		{
			this.shellEject.Complete();
		}

		// Token: 0x060139C4 RID: 80324 RVA: 0x0024CDBB File Offset: 0x0024AFBB
		public void method_1()
		{
			this.gclass2910_0.BaseAnimationHandsController_0.HandsAnimator.SetFire(false);
			this.complete.Complete();
		}

		// Token: 0x040106B9 RID: 67257
		public TaskCompletionClass shellEject;

		// Token: 0x040106BA RID: 67258
		public GClass2910 gclass2910_0;

		// Token: 0x040106BB RID: 67259
		public TaskCompletionClass complete;
	}
}
