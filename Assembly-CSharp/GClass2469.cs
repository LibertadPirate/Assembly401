using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Hideout.ShootingRange;

// Token: 0x02001492 RID: 5266
public class GClass2469 : GClass2460
{
	// Token: 0x0600A8B9 RID: 43193 RVA: 0x001E85B8 File Offset: 0x001E67B8
	public GClass2469(RailTargets targets)
	{
		this.RailTargets_0 = targets;
	}

	// Token: 0x0600A8BA RID: 43194 RVA: 0x004F9E84 File Offset: 0x004F8084
	public override Task Start(CancellationToken token)
	{
		GClass2469.Struct734 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2469_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2469.Struct734>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8BB RID: 43195 RVA: 0x001E85C7 File Offset: 0x001E67C7
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_0(CancellationToken token)
	{
		return base.Start(token);
	}

	// Token: 0x04008866 RID: 34918
	[NonSerialized]
	public RailTargets RailTargets_0;
}
