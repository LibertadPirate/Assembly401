using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Hideout.ShootingRange;

// Token: 0x02001490 RID: 5264
public class GClass2467 : GClass2460
{
	// Token: 0x0600A8B3 RID: 43187 RVA: 0x001E8588 File Offset: 0x001E6788
	public GClass2467(RailTargets targets)
	{
		this.RailTargets_0 = targets;
	}

	// Token: 0x0600A8B4 RID: 43188 RVA: 0x004F9DEC File Offset: 0x004F7FEC
	public override Task Start(CancellationToken token)
	{
		GClass2467.Struct732 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2467_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2467.Struct732>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8B5 RID: 43189 RVA: 0x001E8597 File Offset: 0x001E6797
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_0(CancellationToken token)
	{
		return base.Start(token);
	}

	// Token: 0x04008864 RID: 34916
	[NonSerialized]
	public RailTargets RailTargets_0;
}
