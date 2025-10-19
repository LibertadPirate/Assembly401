using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x020017C0 RID: 6080
public class GClass2919 : GClass2905<GStruct334, GClass2919.GStruct348>
{
	// Token: 0x0600C0EF RID: 49391 RVA: 0x001F7F6D File Offset: 0x001F616D
	public static GClass2919 CreateInstance()
	{
		return new GClass2919();
	}

	// Token: 0x17001EDB RID: 7899
	// (get) Token: 0x0600C0F0 RID: 49392 RVA: 0x001F7F74 File Offset: 0x001F6174
	public override bool CanFastForward
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600C0F1 RID: 49393 RVA: 0x0053CE8C File Offset: 0x0053B08C
	public override GClass2919.GStruct348 Start(GStruct334 input)
	{
		TaskCompletionClass taskCompletionClass = new TaskCompletionClass();
		GClass2904 callbacks = base.Callbacks;
		callbacks.LauncherAppeared = (Action)Delegate.Combine(callbacks.LauncherAppeared, new Action(taskCompletionClass.Complete));
		return new GClass2919.GStruct348
		{
			Complete = taskCompletionClass.Task
		};
	}

	// Token: 0x0600C0F2 RID: 49394 RVA: 0x001F7F77 File Offset: 0x001F6177
	public override void FastForward()
	{
		Action launcherAppeared = base.Callbacks.LauncherAppeared;
		if (launcherAppeared == null)
		{
			return;
		}
		launcherAppeared();
	}

	// Token: 0x02002FBF RID: 12223
	public struct GStruct348 : GInterface320
	{
		// Token: 0x17003112 RID: 12562
		// (get) Token: 0x060139D9 RID: 80345 RVA: 0x0024CE6D File Offset: 0x0024B06D
		// (set) Token: 0x060139DA RID: 80346 RVA: 0x0024CE75 File Offset: 0x0024B075
		public Task Complete { readonly get; set; }

		// Token: 0x040106CA RID: 67274
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;
	}
}
