using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Hideout.ShootingRange;

// Token: 0x0200148F RID: 5263
public class GClass2466 : GClass2460
{
	// Token: 0x0600A8AC RID: 43180 RVA: 0x001E8559 File Offset: 0x001E6759
	public GClass2466(RailTargets railTargets, GClass2465.Setting setting, float duration)
	{
		this.RailTargets_0 = railTargets;
		this.Setting_0 = setting;
		this.Float_0 = duration;
	}

	// Token: 0x0600A8AD RID: 43181 RVA: 0x004F9CBC File Offset: 0x004F7EBC
	public override Task Start(CancellationToken token)
	{
		GClass2466.Struct730 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2466_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2466.Struct730>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8AE RID: 43182 RVA: 0x004F9D08 File Offset: 0x004F7F08
	public override Task Complete(CancellationToken token)
	{
		GClass2466.Struct728 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2466_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2466.Struct728>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8AF RID: 43183 RVA: 0x004F9D54 File Offset: 0x004F7F54
	public Task method_0(CancellationToken token)
	{
		GClass2466.Struct731 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2466_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2466.Struct731>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8B0 RID: 43184 RVA: 0x004F9DA0 File Offset: 0x004F7FA0
	public Task method_1(CancellationToken token)
	{
		GClass2466.Struct729 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2466_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2466.Struct729>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8B1 RID: 43185 RVA: 0x001E8576 File Offset: 0x001E6776
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_2(CancellationToken token)
	{
		return base.Start(token);
	}

	// Token: 0x0600A8B2 RID: 43186 RVA: 0x001E857F File Offset: 0x001E677F
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_3(CancellationToken token)
	{
		return base.Complete(token);
	}

	// Token: 0x04008861 RID: 34913
	[NonSerialized]
	public RailTargets RailTargets_0;

	// Token: 0x04008862 RID: 34914
	[NonSerialized]
	public GClass2465.Setting Setting_0;

	// Token: 0x04008863 RID: 34915
	[NonSerialized]
	public float Float_0;
}
