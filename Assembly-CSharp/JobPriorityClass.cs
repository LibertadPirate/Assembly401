using System;
using System.Runtime.CompilerServices;
using Diz.Jobs;

// Token: 0x02000E90 RID: 3728
public abstract class JobPriorityClass
{
	// Token: 0x1700100E RID: 4110
	// (get) Token: 0x060072F0 RID: 29424 RVA: 0x001C530C File Offset: 0x001C350C
	public static GDelegate62 General
	{
		get
		{
			return new GDelegate62(JobPriorityClass.Class1033.class1033_0.method_0);
		}
	}

	// Token: 0x1700100F RID: 4111
	// (get) Token: 0x060072F1 RID: 29425 RVA: 0x001C532D File Offset: 0x001C352D
	public static GDelegate62 Low
	{
		get
		{
			return new GDelegate62(JobPriorityClass.Class1033.class1033_0.method_1);
		}
	}

	// Token: 0x17001010 RID: 4112
	// (get) Token: 0x060072F2 RID: 29426 RVA: 0x001C534E File Offset: 0x001C354E
	public static GDelegate62 Immediate
	{
		get
		{
			return new GDelegate62(JobPriorityClass.Class1033.class1033_0.method_2);
		}
	}

	// Token: 0x060072F3 RID: 29427 RVA: 0x001C536F File Offset: 0x001C356F
	public static EJobPriority Priority(this GDelegate62 priorityDelegate)
	{
		if (priorityDelegate == JobPriorityClass.General)
		{
			return EJobPriority.General;
		}
		if (priorityDelegate == JobPriorityClass.Low)
		{
			return EJobPriority.Low;
		}
		if (!(priorityDelegate == JobPriorityClass.Immediate))
		{
			throw new NotImplementedException();
		}
		return EJobPriority.Immediate;
	}

	// Token: 0x060072F4 RID: 29428 RVA: 0x001C53A3 File Offset: 0x001C35A3
	public static GDelegate62 GetYieldDelegate(EJobPriority priority)
	{
		switch (priority)
		{
		case EJobPriority.Low:
			return JobPriorityClass.Low;
		case EJobPriority.General:
			return JobPriorityClass.General;
		case EJobPriority.Immediate:
			return JobPriorityClass.Immediate;
		default:
			throw new ArgumentOutOfRangeException("priority", priority, null);
		}
	}

	// Token: 0x02002841 RID: 10305
	[CompilerGenerated]
	[Serializable]
	public class Class1033
	{
		// Token: 0x06011F7C RID: 73596 RVA: 0x0023B47B File Offset: 0x0023967B
		public GInterface150 method_0(JobYieldClass jobYield)
		{
			return JobScheduler.Yield(EJobPriority.General, jobYield);
		}

		// Token: 0x06011F7D RID: 73597 RVA: 0x0023B484 File Offset: 0x00239684
		public GInterface150 method_1(JobYieldClass jobYield)
		{
			return JobScheduler.Yield(EJobPriority.Low, jobYield);
		}

		// Token: 0x06011F7E RID: 73598 RVA: 0x0023B48D File Offset: 0x0023968D
		public GInterface150 method_2(JobYieldClass jobYield)
		{
			return JobScheduler.Yield(EJobPriority.Immediate, jobYield);
		}

		// Token: 0x0400E7B8 RID: 59320
		public static readonly JobPriorityClass.Class1033 class1033_0 = new JobPriorityClass.Class1033();

		// Token: 0x0400E7B9 RID: 59321
		public static GDelegate62 gdelegate62_0;

		// Token: 0x0400E7BA RID: 59322
		public static GDelegate62 gdelegate62_1;

		// Token: 0x0400E7BB RID: 59323
		public static GDelegate62 gdelegate62_2;
	}
}
