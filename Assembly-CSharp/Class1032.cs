using System;

// Token: 0x02000E8C RID: 3724
public class Class1032 : Interface5
{
	// Token: 0x060072E7 RID: 29415 RVA: 0x001C52A3 File Offset: 0x001C34A3
	public void Init(JobYieldClass jobYield)
	{
		this.JobYieldClass = jobYield;
		this.JobFinished = false;
	}

	// Token: 0x060072E8 RID: 29416 RVA: 0x001C52B3 File Offset: 0x001C34B3
	public bool CanExecute(Struct263 continuation)
	{
		return !this.JobFinished && continuation.jobYield == this.JobYieldClass && !continuation.wasExecuted;
	}

	// Token: 0x060072E9 RID: 29417 RVA: 0x001C52D9 File Offset: 0x001C34D9
	public void Execute(ref Struct263 continuation)
	{
		continuation.Execute();
		this.HasExecution = true;
		if (!this.JobYieldClass.IsInProgress)
		{
			this.JobFinished = true;
		}
	}

	// Token: 0x0400638F RID: 25487
	[NonSerialized]
	public JobYieldClass JobYieldClass;

	// Token: 0x04006390 RID: 25488
	public bool JobFinished;

	// Token: 0x04006391 RID: 25489
	public bool HasExecution;
}
