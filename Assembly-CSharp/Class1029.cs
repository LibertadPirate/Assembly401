using System;
using System.Runtime.CompilerServices;
using Diz.Jobs;
using UnityEngine;

// Token: 0x02000E88 RID: 3720
public class Class1029 : GInterface151, INotifyCompletion
{
	// Token: 0x1700100C RID: 4108
	// (get) Token: 0x060072D5 RID: 29397 RVA: 0x001C5172 File Offset: 0x001C3372
	public bool IsCompleted
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x060072D6 RID: 29398 RVA: 0x001C517A File Offset: 0x001C337A
	public Class1029 Init(JobYieldClass jobYield, bool runSynchronously)
	{
		this.JobYieldClass = jobYield;
		this.Bool_0 = runSynchronously;
		return this;
	}

	// Token: 0x060072D7 RID: 29399 RVA: 0x001C518B File Offset: 0x001C338B
	public void OnCompleted(Action continuation)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		JobScheduler.smethod_1(continuation, this.JobYieldClass);
	}

	// Token: 0x060072D8 RID: 29400 RVA: 0x001C51A1 File Offset: 0x001C33A1
	public void GetResult()
	{
	}

	// Token: 0x04006384 RID: 25476
	[NonSerialized]
	public JobYieldClass JobYieldClass;

	// Token: 0x04006385 RID: 25477
	[NonSerialized]
	public bool Bool_0;
}
