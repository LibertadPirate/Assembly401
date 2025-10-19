using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x020017BB RID: 6075
public class GClass2914 : GClass2905<GStruct334, GClass2914.GStruct344>
{
	// Token: 0x0600C0D8 RID: 49368 RVA: 0x001F7E88 File Offset: 0x001F6088
	public static GClass2914 CreateInstance()
	{
		return new GClass2914();
	}

	// Token: 0x17001ED9 RID: 7897
	// (get) Token: 0x0600C0D9 RID: 49369 RVA: 0x001F7E8F File Offset: 0x001F608F
	public override bool CanFastForward
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600C0DA RID: 49370 RVA: 0x0053CBA4 File Offset: 0x0053ADA4
	public override GClass2914.GStruct344 Start(GStruct334 input)
	{
		TaskCompletionClass taskCompletionClass = new TaskCompletionClass();
		GClass2904 callbacks = base.Callbacks;
		callbacks.LauncherDissapeared = (Action)Delegate.Combine(callbacks.LauncherDissapeared, new Action(taskCompletionClass.Complete));
		return new GClass2914.GStruct344
		{
			Complete = taskCompletionClass.Task
		};
	}

	// Token: 0x0600C0DB RID: 49371 RVA: 0x001F7E92 File Offset: 0x001F6092
	public override void FastForward()
	{
		Action launcherDissapeared = base.Callbacks.LauncherDissapeared;
		if (launcherDissapeared == null)
		{
			return;
		}
		launcherDissapeared();
	}

	// Token: 0x02002FB8 RID: 12216
	public struct GStruct344 : GInterface320
	{
		// Token: 0x1700310B RID: 12555
		// (get) Token: 0x060139C5 RID: 80325 RVA: 0x0024CDDE File Offset: 0x0024AFDE
		// (set) Token: 0x060139C6 RID: 80326 RVA: 0x0024CDE6 File Offset: 0x0024AFE6
		public Task Complete { readonly get; set; }

		// Token: 0x040106BC RID: 67260
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;
	}
}
