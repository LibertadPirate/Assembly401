using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x02001778 RID: 6008
public struct GStruct333 : GInterface320
{
	// Token: 0x17001E0D RID: 7693
	// (get) Token: 0x0600BCF4 RID: 48372 RVA: 0x001F5430 File Offset: 0x001F3630
	public readonly Task Complete { get; }

	// Token: 0x0600BCF5 RID: 48373 RVA: 0x001F5438 File Offset: 0x001F3638
	public GStruct333(Task complete)
	{
		this.Complete = complete;
	}

	// Token: 0x0600BCF6 RID: 48374 RVA: 0x001F5441 File Offset: 0x001F3641
	public static GStruct333 CompletedInstance()
	{
		return new GStruct333(Task.CompletedTask);
	}

	// Token: 0x040096C5 RID: 38597
	[CompilerGenerated]
	[NonSerialized]
	public Task Task_0;
}
