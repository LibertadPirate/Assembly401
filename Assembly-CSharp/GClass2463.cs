using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Hideout.ShootingRange;

// Token: 0x0200148C RID: 5260
public class GClass2463 : GClass2460
{
	// Token: 0x0600A893 RID: 43155 RVA: 0x001E840D File Offset: 0x001E660D
	public GClass2463(PopperTargets targets, GClass2463.Setting setting)
	{
		this.PopperTargets_0 = targets;
		this.Setting_0 = setting;
		this.PopperTargets_0.OnHitTarget += this.method_0;
	}

	// Token: 0x0600A894 RID: 43156 RVA: 0x001E843A File Offset: 0x001E663A
	public void Destroy()
	{
		this.PopperTargets_0.OnHitTarget -= this.method_0;
	}

	// Token: 0x0600A895 RID: 43157 RVA: 0x004F997C File Offset: 0x004F7B7C
	public override Task Start(CancellationToken token)
	{
		GClass2463.Struct720 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2463_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2463.Struct720>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A896 RID: 43158 RVA: 0x004F99C8 File Offset: 0x004F7BC8
	public override Task Complete(CancellationToken token)
	{
		GClass2463.Struct718 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2463_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2463.Struct718>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A897 RID: 43159 RVA: 0x004F9A14 File Offset: 0x004F7C14
	public void method_0(PopperTarget target, int segmentTarget)
	{
		GClass2463.Struct719 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.gclass2463_0 = this;
		@struct.target = target;
		@struct.segmentTarget = segmentTarget;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<GClass2463.Struct719>(ref @struct);
	}

	// Token: 0x0600A898 RID: 43160 RVA: 0x001E8453 File Offset: 0x001E6653
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_1(CancellationToken token)
	{
		return base.Start(token);
	}

	// Token: 0x0600A899 RID: 43161 RVA: 0x001E845C File Offset: 0x001E665C
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_2(CancellationToken token)
	{
		return base.Complete(token);
	}

	// Token: 0x04008858 RID: 34904
	[NonSerialized]
	public PopperTargets PopperTargets_0;

	// Token: 0x04008859 RID: 34905
	[NonSerialized]
	public GClass2463.Setting Setting_0;

	// Token: 0x0400885A RID: 34906
	[NonSerialized]
	public CancellationToken CancellationToken_0;

	// Token: 0x02002E44 RID: 11844
	[Serializable]
	public class Setting
	{
		// Token: 0x04010104 RID: 65796
		public float ResetDelay;
	}
}
