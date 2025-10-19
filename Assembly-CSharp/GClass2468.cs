using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Hideout.ShootingRange;

// Token: 0x02001491 RID: 5265
public class GClass2468 : GClass2460
{
	// Token: 0x0600A8B6 RID: 43190 RVA: 0x001E85A0 File Offset: 0x001E67A0
	public GClass2468(RailTargets targets)
	{
		this.RailTargets_0 = targets;
	}

	// Token: 0x0600A8B7 RID: 43191 RVA: 0x004F9E38 File Offset: 0x004F8038
	public override Task Start(CancellationToken token)
	{
		GClass2468.Struct733 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2468_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2468.Struct733>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8B8 RID: 43192 RVA: 0x001E85AF File Offset: 0x001E67AF
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_0(CancellationToken token)
	{
		return base.Start(token);
	}

	// Token: 0x04008865 RID: 34917
	[NonSerialized]
	public RailTargets RailTargets_0;
}
