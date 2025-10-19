using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Hideout.ShootingRange;

// Token: 0x0200148B RID: 5259
public class GClass2462 : GClass2460
{
	// Token: 0x0600A890 RID: 43152 RVA: 0x001E83F5 File Offset: 0x001E65F5
	public GClass2462(PopperTargets targets)
	{
		this.PopperTargets_0 = targets;
	}

	// Token: 0x0600A891 RID: 43153 RVA: 0x004F9930 File Offset: 0x004F7B30
	public override Task Start(CancellationToken token)
	{
		GClass2462.Struct717 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2462_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2462.Struct717>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A892 RID: 43154 RVA: 0x001E8404 File Offset: 0x001E6604
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_0(CancellationToken token)
	{
		return base.Start(token);
	}

	// Token: 0x04008857 RID: 34903
	[NonSerialized]
	public PopperTargets PopperTargets_0;
}
