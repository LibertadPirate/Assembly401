using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Hideout.ShootingRange;

// Token: 0x02001493 RID: 5267
public class GClass2470 : GClass2460
{
	// Token: 0x0600A8BC RID: 43196 RVA: 0x001E85D0 File Offset: 0x001E67D0
	public GClass2470(RailTargets targets)
	{
		this.RailTargets_0 = targets;
	}

	// Token: 0x0600A8BD RID: 43197 RVA: 0x004F9ED0 File Offset: 0x004F80D0
	public override Task Start(CancellationToken token)
	{
		GClass2470.Struct735 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2470_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2470.Struct735>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8BE RID: 43198 RVA: 0x001E85DF File Offset: 0x001E67DF
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_0(CancellationToken token)
	{
		return base.Start(token);
	}

	// Token: 0x04008867 RID: 34919
	[NonSerialized]
	public RailTargets RailTargets_0;
}
