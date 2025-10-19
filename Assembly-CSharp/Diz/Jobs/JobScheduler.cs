using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Diz.Jobs
{
	// Token: 0x02000E94 RID: 3732
	public class JobScheduler : MonoBehaviour
	{
		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x060072FA RID: 29434 RVA: 0x001C53DA File Offset: 0x001C35DA
		// (set) Token: 0x060072FB RID: 29435 RVA: 0x001C53EC File Offset: 0x001C35EC
		public static int AvgTimeBufferSize
		{
			get
			{
				GClass1622 gclass = JobScheduler.gclass1622_0;
				if (gclass == null)
				{
					return 0;
				}
				return gclass.BufferSize;
			}
			set
			{
				JobScheduler.gclass1622_0 = new GClass1622(value);
			}
		}

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x060072FC RID: 29436 RVA: 0x001C53F9 File Offset: 0x001C35F9
		// (set) Token: 0x060072FD RID: 29437 RVA: 0x001C5401 File Offset: 0x001C3601
		public long FrameTicks { get; set; } = 160000L;

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x060072FE RID: 29438 RVA: 0x001C540A File Offset: 0x001C360A
		public long LoopTicks
		{
			get
			{
				return this.FrameTicks / 2L;
			}
		}

		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x060072FF RID: 29439 RVA: 0x001C541C File Offset: 0x001C361C
		// (set) Token: 0x06007300 RID: 29440 RVA: 0x001C5424 File Offset: 0x001C3624
		public byte SlowFrames { get; set; } = 6;

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x06007301 RID: 29441 RVA: 0x001C542D File Offset: 0x001C362D
		public bool Boolean_0
		{
			get
			{
				return this.stopwatch_0.ElapsedTicks < this.FrameTicks || this.int_1 > (int)this.SlowFrames || this.bool_1;
			}
		}

		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x06007302 RID: 29442 RVA: 0x001C5458 File Offset: 0x001C3658
		public static bool Boolean_1
		{
			get
			{
				return JobScheduler.list_0.Count > 0 || JobScheduler.list_2.Count > 0 || JobScheduler.list_4.Count > 0;
			}
		}

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x06007303 RID: 29443 RVA: 0x001C5483 File Offset: 0x001C3683
		public bool Boolean_2
		{
			get
			{
				return (float)this.stopwatch_1.ElapsedTicks <= (float)this.LoopTicks * (this.bool_1 ? this.float_0 : 1f);
			}
		}

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x06007304 RID: 29444 RVA: 0x001C54B3 File Offset: 0x001C36B3
		public static int QueueLength
		{
			get
			{
				return JobScheduler.list_0.Count + JobScheduler.list_2.Count;
			}
		}

		// Token: 0x06007305 RID: 29445 RVA: 0x001C54CA File Offset: 0x001C36CA
		public void Init(bool enableContinuationProfiler)
		{
			JobScheduler.class1030_0.Enabled = enableContinuationProfiler;
			this.class1031_0 = new Class1031(new Func<Struct263, bool>(this.method_3));
		}

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x06007306 RID: 29446 RVA: 0x001C54EE File Offset: 0x001C36EE
		public bool IsForceModeEnabled
		{
			get
			{
				return this.bool_1;
			}
		}

		// Token: 0x06007307 RID: 29447 RVA: 0x004507FC File Offset: 0x0044E9FC
		public void SetForceMode(bool enable, float forceModeMultiplier = -1f)
		{
			if (forceModeMultiplier < 0f)
			{
				forceModeMultiplier = this.DefaultForceModeMultiplier;
			}
			UnityEngine.Debug.Log(string.Format("{0} {1}, {2}={3}", new object[]
			{
				"SetForceMode",
				enable,
				"forceModeMultiplier",
				forceModeMultiplier
			}));
			this.bool_1 = enable;
			this.float_0 = forceModeMultiplier;
		}

		// Token: 0x06007308 RID: 29448 RVA: 0x00450860 File Offset: 0x0044EA60
		public void SetTargetFrameRate(int frameRate)
		{
			if (frameRate <= 0)
			{
				return;
			}
			int num = 1000 / frameRate;
			this.FrameTicks = TimeSpan.FromMilliseconds((double)num).Ticks;
			UnityEngine.Debug.Log("FrameTicks:" + this.FrameTicks.ToString() + " frameRate:" + frameRate.ToString());
		}

		// Token: 0x06007309 RID: 29449 RVA: 0x001C54F6 File Offset: 0x001C36F6
		public IEnumerator Start()
		{
			JobScheduler.Class1034 @class = new JobScheduler.Class1034(0);
			@class.jobScheduler_0 = this;
			return @class;
		}

		// Token: 0x0600730A RID: 29450 RVA: 0x004508B8 File Offset: 0x0044EAB8
		public void LateUpdate()
		{
			long elapsedTicks = this.stopwatch_0.ElapsedTicks;
			JobScheduler.gclass1622_0.AddValue((double)elapsedTicks);
			this.method_0();
			this.stopwatch_0.Restart();
		}

		// Token: 0x0600730B RID: 29451 RVA: 0x004508F0 File Offset: 0x0044EAF0
		public void method_0()
		{
			if (!JobScheduler.Boolean_1)
			{
				return;
			}
			this.stopwatch_1.Restart();
			this.int_2 = JobScheduler.QueueLength;
			this.int_1++;
			while (this.Boolean_0 && JobScheduler.Boolean_1)
			{
				this.method_1(this.class1031_0);
				if (this.int_1 > (int)this.SlowFrames)
				{
					this.int_1 = (int)(this.SlowFrames / 2);
				}
				if (!this.Boolean_2)
				{
					break;
				}
			}
			if (this.int_2 <= 0)
			{
				this.int_1 = 0;
			}
		}

		// Token: 0x0600730C RID: 29452 RVA: 0x0045097C File Offset: 0x0044EB7C
		public void method_1(Interface5 executeCondition)
		{
			if (JobScheduler.bool_0)
			{
				UnityEngine.Debug.LogError("Trying to call ManualUpdate from the inside of ManualUpdate");
				return;
			}
			JobScheduler.bool_0 = true;
			this.method_2(ref JobScheduler.list_2, ref JobScheduler.list_3, JobScheduler.list_3, executeCondition);
			this.method_2(ref JobScheduler.list_0, ref JobScheduler.list_1, JobScheduler.list_2, executeCondition);
			JobScheduler.bool_0 = false;
		}

		// Token: 0x0600730D RID: 29453 RVA: 0x004509D4 File Offset: 0x0044EBD4
		public void method_2(ref List<Struct263> continuations, ref List<Struct263> continuationsDoubleBuffer, List<Struct263> delayedContinuations, Interface5 executeCondition)
		{
			if (continuations.Count == 0)
			{
				return;
			}
			JobScheduler.list_4 = continuations;
			continuations = continuationsDoubleBuffer;
			continuationsDoubleBuffer = JobScheduler.list_4;
			for (int i = 0; i < JobScheduler.list_4.Count; i++)
			{
				Struct263 @struct = JobScheduler.list_4[i];
				if (executeCondition.CanExecute(@struct) && this.Boolean_2)
				{
					this.int_2++;
					executeCondition.Execute(ref @struct);
					JobScheduler.list_4[i] = @struct;
				}
				else if (!@struct.wasExecuted)
				{
					delayedContinuations.Add(@struct);
				}
			}
			JobScheduler.list_4.Clear();
		}

		// Token: 0x0600730E RID: 29454 RVA: 0x00450A70 File Offset: 0x0044EC70
		public static bool ForceExecuteContinuations(JobYieldClass jobYield)
		{
			JobScheduler.class1032_0.Init(jobYield);
			while (jobYield.IsInProgress && JobScheduler.Boolean_1)
			{
				JobScheduler.class1032_0.HasExecution = false;
				JobScheduler.smethod_0(JobScheduler.list_4);
				JobScheduler.smethod_0(JobScheduler.list_2);
				JobScheduler.smethod_0(JobScheduler.list_0);
				if (!JobScheduler.class1032_0.HasExecution)
				{
					UnityEngine.Debug.LogErrorFormat("No continuations found for {0}", new object[]
					{
						jobYield.Name
					});
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600730F RID: 29455 RVA: 0x00450AEC File Offset: 0x0044ECEC
		public static void smethod_0(List<Struct263> continuations)
		{
			for (int i = 0; i < continuations.Count; i++)
			{
				Struct263 @struct = continuations[i];
				if (JobScheduler.class1032_0.CanExecute(@struct))
				{
					JobScheduler.class1032_0.Execute(ref @struct);
					continuations[i] = @struct;
				}
			}
		}

		// Token: 0x06007310 RID: 29456 RVA: 0x001C5505 File Offset: 0x001C3705
		public static void smethod_1(Action action, JobYieldClass jobYield)
		{
			JobScheduler.list_0.Add(new Struct263(action, jobYield));
		}

		// Token: 0x06007311 RID: 29457 RVA: 0x001C5518 File Offset: 0x001C3718
		public static GInterface150 Yield(EJobPriority priority = EJobPriority.General, JobYieldClass jobYield = null)
		{
			if (priority <= EJobPriority.General)
			{
				return JobScheduler.class1028_0.Init(jobYield, false);
			}
			if (priority != EJobPriority.Immediate)
			{
				throw new NotImplementedException();
			}
			return JobScheduler.class1028_0.Init(jobYield, true);
		}

		// Token: 0x06007312 RID: 29458 RVA: 0x001C5541 File Offset: 0x001C3741
		public static string GetPerformanceReport()
		{
			return string.Format("Stats: {0}\n\nContinuationProfiler: {1}", JobScheduler.WorkingStats, JobScheduler.class1030_0.GetReport());
		}

		// Token: 0x06007315 RID: 29461 RVA: 0x001C555C File Offset: 0x001C375C
		[CompilerGenerated]
		public bool method_3(Struct263 continuation)
		{
			return this.Boolean_0 && !continuation.wasExecuted;
		}

		// Token: 0x04006396 RID: 25494
		public static int FreeTimeWindowFrame;

		// Token: 0x04006397 RID: 25495
		public static float MaxAvgFrameLoad;

		// Token: 0x04006398 RID: 25496
		private static GClass1622 gclass1622_0 = new GClass1622(100);

		// Token: 0x04006399 RID: 25497
		public static readonly JobScheduler.GClass1619 WorkingStats = new JobScheduler.GClass1619();

		// Token: 0x0400639A RID: 25498
		private static bool bool_0;

		// Token: 0x0400639B RID: 25499
		private const int int_0 = 1024;

		// Token: 0x0400639C RID: 25500
		private static List<Struct263> list_0 = new List<Struct263>(1024);

		// Token: 0x0400639D RID: 25501
		private static List<Struct263> list_1 = new List<Struct263>(1024);

		// Token: 0x0400639E RID: 25502
		private static List<Struct263> list_2 = new List<Struct263>(1024);

		// Token: 0x0400639F RID: 25503
		private static List<Struct263> list_3 = new List<Struct263>(1024);

		// Token: 0x040063A0 RID: 25504
		private static List<Struct263> list_4 = new List<Struct263>();

		// Token: 0x040063A1 RID: 25505
		private Class1031 class1031_0;

		// Token: 0x040063A2 RID: 25506
		private static Class1032 class1032_0 = new Class1032();

		// Token: 0x040063A3 RID: 25507
		internal static readonly Class1029 class1029_0 = new Class1029();

		// Token: 0x040063A4 RID: 25508
		private static readonly Class1028 class1028_0 = new Class1028();

		// Token: 0x040063A5 RID: 25509
		internal static Class1030 class1030_0 = new Class1030();

		// Token: 0x040063A6 RID: 25510
		private static readonly WaitForEndOfFrame waitForEndOfFrame_0 = new WaitForEndOfFrame();

		// Token: 0x040063A7 RID: 25511
		private readonly Stopwatch stopwatch_0 = new Stopwatch();

		// Token: 0x040063A8 RID: 25512
		private readonly Stopwatch stopwatch_1 = new Stopwatch();

		// Token: 0x040063A9 RID: 25513
		private bool bool_1;

		// Token: 0x040063AA RID: 25514
		public float DefaultForceModeMultiplier = 3f;

		// Token: 0x040063AB RID: 25515
		private float float_0 = 3f;

		// Token: 0x040063AC RID: 25516
		[CompilerGenerated]
		private long long_0;

		// Token: 0x040063AD RID: 25517
		[CompilerGenerated]
		private byte byte_0;

		// Token: 0x040063AE RID: 25518
		private int int_1;

		// Token: 0x040063AF RID: 25519
		private int int_2;

		// Token: 0x02002842 RID: 10306
		public class GClass1619
		{
			// Token: 0x06011F7F RID: 73599 RVA: 0x00677B28 File Offset: 0x00675D28
			public override string ToString()
			{
				return string.Format("CurrentWorkCpuLoad: {0}\nCurrentWorkCpuLoadPercent: {1}\nAvgWorkCpuLoad ({2}): {3}\nMaxWorkCpuLoadPercent: {4}", new object[]
				{
					this.WorkCpuLoad,
					this.WorkCpuLoadPercent,
					this.AvgWorkCpuLoad.Count,
					this.AvgWorkCpuLoad.Average,
					this.MaxWorkCpuLoadPercent
				});
			}

			// Token: 0x0400E7BC RID: 59324
			public long WorkCpuLoad;

			// Token: 0x0400E7BD RID: 59325
			public float WorkCpuLoadPercent;

			// Token: 0x0400E7BE RID: 59326
			public GClass1621 AvgWorkCpuLoad = new GClass1621();

			// Token: 0x0400E7BF RID: 59327
			public float MaxWorkCpuLoadPercent;
		}
	}
}
