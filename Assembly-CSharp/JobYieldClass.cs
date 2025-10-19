using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Diz.Jobs;

// Token: 0x02000E95 RID: 3733
public class JobYieldClass
{
	// Token: 0x1700101B RID: 4123
	// (get) Token: 0x06007316 RID: 29462 RVA: 0x001C5572 File Offset: 0x001C3772
	// (set) Token: 0x06007317 RID: 29463 RVA: 0x001C557A File Offset: 0x001C377A
	public EJobPriority Priority { get; set; }

	// Token: 0x1700101C RID: 4124
	// (get) Token: 0x06007318 RID: 29464 RVA: 0x001C5583 File Offset: 0x001C3783
	// (set) Token: 0x06007319 RID: 29465 RVA: 0x001C558B File Offset: 0x001C378B
	public bool IsInProgress { get; set; }

	// Token: 0x1700101D RID: 4125
	// (get) Token: 0x0600731A RID: 29466 RVA: 0x001C5594 File Offset: 0x001C3794
	// (set) Token: 0x0600731B RID: 29467 RVA: 0x001C559C File Offset: 0x001C379C
	public bool IsCanceled { get; set; }

	// Token: 0x1700101E RID: 4126
	// (get) Token: 0x0600731C RID: 29468 RVA: 0x001C55A5 File Offset: 0x001C37A5
	// (set) Token: 0x0600731D RID: 29469 RVA: 0x001C55AD File Offset: 0x001C37AD
	public string Name { get; set; }

	// Token: 0x1700101F RID: 4127
	// (get) Token: 0x0600731E RID: 29470 RVA: 0x001C55B6 File Offset: 0x001C37B6
	// (set) Token: 0x0600731F RID: 29471 RVA: 0x001C55BE File Offset: 0x001C37BE
	public string CurrentStageName { get; set; }

	// Token: 0x06007320 RID: 29472 RVA: 0x001C55C7 File Offset: 0x001C37C7
	public JobYieldClass(string name = null)
	{
		this.Name = name;
	}

	// Token: 0x06007321 RID: 29473 RVA: 0x001C55E1 File Offset: 0x001C37E1
	public JobYieldClass WithPriority(EJobPriority priority)
	{
		this.Priority = priority;
		this.Gdelegate62_0 = JobPriorityClass.GetYieldDelegate(priority);
		return this;
	}

	// Token: 0x06007322 RID: 29474 RVA: 0x00450C28 File Offset: 0x0044EE28
	public Task Yield(string jobStageName = null)
	{
		JobYieldClass.Struct264 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.JobYieldClass = this;
		@struct.jobStageName = jobStageName;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<JobYieldClass.Struct264>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06007323 RID: 29475 RVA: 0x001C55F7 File Offset: 0x001C37F7
	public JobYieldClass.GStruct157 Begin()
	{
		this.method_2();
		this.method_0();
		this.IsInProgress = true;
		return new JobYieldClass.GStruct157(this);
	}

	// Token: 0x06007324 RID: 29476 RVA: 0x001C5612 File Offset: 0x001C3812
	public void End()
	{
		this.IsInProgress = false;
		this.method_2();
	}

	// Token: 0x06007325 RID: 29477 RVA: 0x001C5621 File Offset: 0x001C3821
	public bool ForceFinish()
	{
		return this.IsInProgress && JobScheduler.ForceExecuteContinuations(this);
	}

	// Token: 0x06007326 RID: 29478 RVA: 0x001C5633 File Offset: 0x001C3833
	public void Cancel(bool once = false)
	{
		this.IsCanceled = true;
		this.Bool_2 = once;
	}

	// Token: 0x06007327 RID: 29479 RVA: 0x001C5643 File Offset: 0x001C3843
	public void Reset()
	{
		this.IsCanceled = false;
		this.Bool_2 = false;
		this.IsInProgress = false;
		this.CurrentStageName = null;
	}

	// Token: 0x06007328 RID: 29480 RVA: 0x001C5661 File Offset: 0x001C3861
	public void method_0()
	{
		if (this.IsCanceled)
		{
			if (this.Bool_2)
			{
				this.IsCanceled = false;
			}
			this.method_1();
			throw new GException15();
		}
	}

	// Token: 0x06007329 RID: 29481 RVA: 0x001C5686 File Offset: 0x001C3886
	public void AddCancelAction(Action action)
	{
		this.Stack_0.Push(action);
	}

	// Token: 0x0600732A RID: 29482 RVA: 0x001C5694 File Offset: 0x001C3894
	public void method_1()
	{
		while (this.Stack_0.Count > 0)
		{
			this.Stack_0.Pop()();
		}
	}

	// Token: 0x0600732B RID: 29483 RVA: 0x001C56B7 File Offset: 0x001C38B7
	public void method_2()
	{
		this.Stack_0.Clear();
	}

	// Token: 0x040063B0 RID: 25520
	[NonSerialized]
	public GDelegate62 Gdelegate62_0;

	// Token: 0x040063B1 RID: 25521
	[CompilerGenerated]
	[NonSerialized]
	public EJobPriority EjobPriority_0;

	// Token: 0x040063B2 RID: 25522
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040063B3 RID: 25523
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040063B4 RID: 25524
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x040063B5 RID: 25525
	[CompilerGenerated]
	[NonSerialized]
	public string String_1;

	// Token: 0x040063B6 RID: 25526
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040063B7 RID: 25527
	[NonSerialized]
	public Stack<Action> Stack_0 = new Stack<Action>();

	// Token: 0x02002844 RID: 10308
	public struct GStruct157 : IDisposable
	{
		// Token: 0x06011F87 RID: 73607 RVA: 0x0023B4D1 File Offset: 0x002396D1
		public GStruct157(JobYieldClass jobYield)
		{
			this.JobYieldClass = jobYield;
		}

		// Token: 0x06011F88 RID: 73608 RVA: 0x0023B4DA File Offset: 0x002396DA
		public void Dispose()
		{
			this.JobYieldClass.End();
		}

		// Token: 0x0400E7C3 RID: 59331
		[NonSerialized]
		public JobYieldClass JobYieldClass;
	}
}
