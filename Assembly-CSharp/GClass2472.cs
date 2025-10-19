using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

// Token: 0x02001497 RID: 5271
public class GClass2472
{
	// Token: 0x0600A8DC RID: 43228 RVA: 0x001E8690 File Offset: 0x001E6890
	public void method_0(GClass2460 targetScenario)
	{
		this.Gclass2460_0 = targetScenario;
	}

	// Token: 0x0600A8DD RID: 43229 RVA: 0x001E8699 File Offset: 0x001E6899
	public void method_1()
	{
		this.Gclass2460_0 = null;
	}

	// Token: 0x0600A8DE RID: 43230 RVA: 0x001E86A2 File Offset: 0x001E68A2
	public Task method_2(CancellationToken token)
	{
		GClass2460 gclass2460_ = this.Gclass2460_0;
		if (gclass2460_ == null)
		{
			return null;
		}
		return gclass2460_.Start(token);
	}

	// Token: 0x0600A8DF RID: 43231 RVA: 0x001E86B6 File Offset: 0x001E68B6
	public Task method_3(CancellationToken token)
	{
		GClass2460 gclass2460_ = this.Gclass2460_0;
		Task result;
		if (gclass2460_ != null)
		{
			if ((result = gclass2460_.Complete(token)) != null)
			{
				return result;
			}
		}
		result = Task.CompletedTask;
		return result;
	}

	// Token: 0x0600A8E0 RID: 43232 RVA: 0x001E86D4 File Offset: 0x001E68D4
	public void method_4()
	{
		CancellationTokenSource cancellationTokenSource_ = this.CancellationTokenSource_0;
		if (cancellationTokenSource_ != null)
		{
			cancellationTokenSource_.Cancel();
		}
		GClass2460 gclass2460_ = this.Gclass2460_0;
		if (gclass2460_ == null)
		{
			return;
		}
		gclass2460_.Cancel();
	}

	// Token: 0x0600A8E1 RID: 43233 RVA: 0x004FA434 File Offset: 0x004F8634
	public CancellationTokenSource method_5()
	{
		CancellationTokenSource cancellationTokenSource_ = this.CancellationTokenSource_0;
		if (cancellationTokenSource_ != null)
		{
			cancellationTokenSource_.Cancel();
		}
		return this.CancellationTokenSource_0 = new CancellationTokenSource();
	}

	// Token: 0x0600A8E2 RID: 43234 RVA: 0x004FA460 File Offset: 0x004F8660
	public CancellationTokenSource method_6(CancellationToken token)
	{
		CancellationTokenSource cancellationTokenSource_ = this.CancellationTokenSource_0;
		if (cancellationTokenSource_ != null)
		{
			cancellationTokenSource_.Cancel();
		}
		return this.CancellationTokenSource_0 = CancellationTokenSource.CreateLinkedTokenSource(new CancellationToken[]
		{
			token
		});
	}

	// Token: 0x0600A8E3 RID: 43235 RVA: 0x004FA49C File Offset: 0x004F869C
	public Task Start(GClass2460 targetScenario)
	{
		GClass2472.Struct752 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2472_0 = this;
		@struct.targetScenario = targetScenario;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2472.Struct752>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8E4 RID: 43236 RVA: 0x004FA4E8 File Offset: 0x004F86E8
	public Task Start(GClass2460 targetScenario, CancellationToken token)
	{
		GClass2472.Struct750 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2472_0 = this;
		@struct.targetScenario = targetScenario;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2472.Struct750>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8E5 RID: 43237 RVA: 0x004FA53C File Offset: 0x004F873C
	public Task Start(CancellationToken token)
	{
		GClass2472.Struct751 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2472_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2472.Struct751>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8E6 RID: 43238 RVA: 0x004FA588 File Offset: 0x004F8788
	public Task Complete(GClass2460 targetScenario)
	{
		GClass2472.Struct746 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2472_0 = this;
		@struct.targetScenario = targetScenario;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2472.Struct746>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8E7 RID: 43239 RVA: 0x004FA5D4 File Offset: 0x004F87D4
	public Task Complete(GClass2460 targetScenario, CancellationToken token)
	{
		GClass2472.Struct747 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2472_0 = this;
		@struct.targetScenario = targetScenario;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2472.Struct747>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8E8 RID: 43240 RVA: 0x004FA628 File Offset: 0x004F8828
	public Task method_7(CancellationToken token)
	{
		GClass2472.Struct748 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2472_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2472.Struct748>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8E9 RID: 43241 RVA: 0x004FA674 File Offset: 0x004F8874
	public Task Complete()
	{
		GClass2472.Struct749 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2472_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2472.Struct749>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A8EA RID: 43242 RVA: 0x001E86F7 File Offset: 0x001E68F7
	public void Cancel()
	{
		this.method_4();
		this.method_1();
	}

	// Token: 0x04008876 RID: 34934
	[NonSerialized]
	public GClass2460 Gclass2460_0;

	// Token: 0x04008877 RID: 34935
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;
}
