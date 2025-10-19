using System;
using Diz.Jobs;

// Token: 0x02000E87 RID: 3719
public class Class1028 : GInterface150
{
	// Token: 0x060072D2 RID: 29394 RVA: 0x001C5141 File Offset: 0x001C3341
	public Class1028 Init(JobYieldClass jobYield, bool runSynchronously)
	{
		this.JobYieldClass = jobYield;
		this.Bool_0 = runSynchronously;
		return this;
	}

	// Token: 0x060072D3 RID: 29395 RVA: 0x001C5152 File Offset: 0x001C3352
	public GInterface151 GetAwaiter()
	{
		return JobScheduler.class1029_0.Init(this.JobYieldClass, this.Bool_0);
	}

	// Token: 0x04006382 RID: 25474
	[NonSerialized]
	public JobYieldClass JobYieldClass;

	// Token: 0x04006383 RID: 25475
	[NonSerialized]
	public bool Bool_0;
}
