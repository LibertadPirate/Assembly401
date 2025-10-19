using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Hideout.ShootingRange;

// Token: 0x0200148D RID: 5261
public class GClass2464 : GClass2460
{
	// Token: 0x0600A89A RID: 43162 RVA: 0x001E8465 File Offset: 0x001E6665
	public GClass2464(PopperTargets targets)
	{
		this.PopperTargets_0 = targets;
	}

	// Token: 0x0600A89B RID: 43163 RVA: 0x004F9A5C File Offset: 0x004F7C5C
	public override Task Start(CancellationToken token)
	{
		GClass2464.Struct721 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2464_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2464.Struct721>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A89C RID: 43164 RVA: 0x001E8474 File Offset: 0x001E6674
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_0(CancellationToken token)
	{
		return base.Start(token);
	}

	// Token: 0x0400885B RID: 34907
	[NonSerialized]
	public PopperTargets PopperTargets_0;
}
