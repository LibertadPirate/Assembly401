using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Hideout.ShootingRange;

// Token: 0x02001494 RID: 5268
public class GClass2471 : GClass2460
{
	// Token: 0x0600A8BF RID: 43199 RVA: 0x004F9F1C File Offset: 0x004F811C
	public GClass2471(RailTargets railTargets, PopperTargets popperTargets, GClass2471.Setting setting)
	{
		this.RailTargets_0 = railTargets;
		this.PopperTargets_0 = popperTargets;
		this.Setting_0 = setting;
		this.Gclass2461_0 = new GClass2461[this.Setting_0.Phases.Length];
		this.Gclass2465_0 = new GClass2465[this.Setting_0.Phases.Length];
		this.Gclass2466_0 = new GClass2466[this.Setting_0.Phases.Length];
		for (int i = 0; i < this.Setting_0.Phases.Length; i++)
		{
			GClass2471.PhaseSetting phaseSetting = setting.Phases[i];
			this.Gclass2461_0[i] = new GClass2461(popperTargets, phaseSetting.PopperTargets, phaseSetting.Duration);
			this.Gclass2465_0[i] = new GClass2465(railTargets, phaseSetting.RailTargets, phaseSetting.Duration);
			this.Gclass2466_0[i] = new GClass2466(railTargets, phaseSetting.RailTargets, phaseSetting.Duration);
		}
	}

	// Token: 0x0600A8C0 RID: 43200 RVA: 0x004FA01C File Offset: 0x004F821C
	public void Destroy()
	{
		GClass2461[] gclass2461_ = this.Gclass2461_0;
		for (int i = 0; i < gclass2461_.Length; i++)
		{
			gclass2461_[i].Destroy();
		}
		GClass2465[] gclass2465_ = this.Gclass2465_0;
		for (int i = 0; i < gclass2465_.Length; i++)
		{
			gclass2465_[i].Destroy();
		}
	}

	// Token: 0x0600A8C1 RID: 43201 RVA: 0x004FA064 File Offset: 0x004F8264
	public override Task Start(CancellationToken token)
	{
		GClass2471.Struct739 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2471_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2471.Struct739>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8C2 RID: 43202 RVA: 0x004FA0B0 File Offset: 0x004F82B0
	public override Task Complete(CancellationToken token)
	{
		GClass2471.Struct736 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2471_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2471.Struct736>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8C3 RID: 43203 RVA: 0x004FA0FC File Offset: 0x004F82FC
	public override void Cancel()
	{
		GClass2460[] targetScenarios = this.Gclass2461_0;
		this.method_4(targetScenarios);
		targetScenarios = this.Gclass2465_0;
		this.method_4(targetScenarios);
		targetScenarios = this.Gclass2466_0;
		this.method_4(targetScenarios);
		base.Cancel();
	}

	// Token: 0x0600A8C4 RID: 43204 RVA: 0x004FA13C File Offset: 0x004F833C
	public Task method_0(CancellationToken token)
	{
		GClass2471.Struct741 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2471_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2471.Struct741>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8C5 RID: 43205 RVA: 0x004FA188 File Offset: 0x004F8388
	public Task method_1(CancellationToken token)
	{
		GClass2471.Struct737 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2471_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2471.Struct737>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8C6 RID: 43206 RVA: 0x004FA1D4 File Offset: 0x004F83D4
	public Task method_2(CancellationToken token)
	{
		GClass2471.Struct738 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2471_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2471.Struct738>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8C7 RID: 43207 RVA: 0x004FA220 File Offset: 0x004F8420
	public Task method_3(GClass2472 targetControl, GClass2460[] targetScenarios, CancellationToken token)
	{
		GClass2471.Struct740 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.targetControl = targetControl;
		@struct.targetScenarios = targetScenarios;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2471.Struct740>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8C8 RID: 43208 RVA: 0x004FA274 File Offset: 0x004F8474
	public void method_4(GClass2460[] targetScenarios)
	{
		for (int i = 0; i < targetScenarios.Length; i++)
		{
			targetScenarios[i].Cancel();
		}
	}

	// Token: 0x0600A8C9 RID: 43209 RVA: 0x004FA29C File Offset: 0x004F849C
	public int Score()
	{
		int num = 0;
		GInterface261[] list = this.Gclass2461_0;
		int num2 = num + this.method_5(list);
		list = this.Gclass2465_0;
		return num2 + this.method_5(list);
	}

	// Token: 0x0600A8CA RID: 43210 RVA: 0x001E85E8 File Offset: 0x001E67E8
	public int method_5(GInterface261[] list)
	{
		return list.Sum(new Func<GInterface261, int>(GClass2471.Class2028.class2028_0.method_0));
	}

	// Token: 0x0600A8CB RID: 43211 RVA: 0x004FA2C8 File Offset: 0x004F84C8
	public void method_6()
	{
		GInterface261[] list = this.Gclass2461_0;
		this.method_7(list);
		list = this.Gclass2465_0;
		this.method_7(list);
	}

	// Token: 0x0600A8CC RID: 43212 RVA: 0x004FA2F4 File Offset: 0x004F84F4
	public void method_7(GInterface261[] list)
	{
		for (int i = 0; i < list.Length; i++)
		{
			list[i].ResetScore();
		}
	}

	// Token: 0x0600A8CD RID: 43213 RVA: 0x001E860F File Offset: 0x001E680F
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_8(CancellationToken token)
	{
		return base.Start(token);
	}

	// Token: 0x0600A8CE RID: 43214 RVA: 0x001E8618 File Offset: 0x001E6818
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_9(CancellationToken token)
	{
		return base.Complete(token);
	}

	// Token: 0x04008868 RID: 34920
	[NonSerialized]
	public RailTargets RailTargets_0;

	// Token: 0x04008869 RID: 34921
	[NonSerialized]
	public PopperTargets PopperTargets_0;

	// Token: 0x0400886A RID: 34922
	[NonSerialized]
	public GClass2471.Setting Setting_0;

	// Token: 0x0400886B RID: 34923
	[NonSerialized]
	public GClass2461[] Gclass2461_0;

	// Token: 0x0400886C RID: 34924
	[NonSerialized]
	public GClass2465[] Gclass2465_0;

	// Token: 0x0400886D RID: 34925
	[NonSerialized]
	public GClass2466[] Gclass2466_0;

	// Token: 0x0400886E RID: 34926
	[NonSerialized]
	public GClass2472 Gclass2472_0 = new GClass2472();

	// Token: 0x0400886F RID: 34927
	[NonSerialized]
	public GClass2472 Gclass2472_1 = new GClass2472();

	// Token: 0x04008870 RID: 34928
	[NonSerialized]
	public GClass2472 Gclass2472_2 = new GClass2472();

	// Token: 0x02002E59 RID: 11865
	[Serializable]
	public class Setting
	{
		// Token: 0x04010173 RID: 65907
		public float Delay;

		// Token: 0x04010174 RID: 65908
		public GClass2471.PhaseSetting[] Phases;
	}

	// Token: 0x02002E5A RID: 11866
	[Serializable]
	public class PhaseSetting
	{
		// Token: 0x04010175 RID: 65909
		public float Duration;

		// Token: 0x04010176 RID: 65910
		public GClass2461.Setting PopperTargets;

		// Token: 0x04010177 RID: 65911
		public GClass2465.Setting RailTargets;
	}

	// Token: 0x02002E5B RID: 11867
	[CompilerGenerated]
	[Serializable]
	public class Class2028
	{
		// Token: 0x0601362C RID: 79404 RVA: 0x0024A87D File Offset: 0x00248A7D
		public int method_0(GInterface261 v)
		{
			return v.Score();
		}

		// Token: 0x04010178 RID: 65912
		public static readonly GClass2471.Class2028 class2028_0 = new GClass2471.Class2028();

		// Token: 0x04010179 RID: 65913
		public static Func<GInterface261, int> func_0;
	}
}
