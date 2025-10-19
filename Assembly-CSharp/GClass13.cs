using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using CustomPlayerLoopSystem;
using UnityEngine.Profiling;

// Token: 0x020000D8 RID: 216
public class GClass13 : IDisposable
{
	// Token: 0x14000007 RID: 7
	// (add) Token: 0x060005A6 RID: 1446 RVA: 0x0027E5E0 File Offset: 0x0027C7E0
	// (remove) Token: 0x060005A7 RID: 1447 RVA: 0x0027E618 File Offset: 0x0027C818
	public event Action OnUpdate
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000008 RID: 8
	// (add) Token: 0x060005A8 RID: 1448 RVA: 0x0027E650 File Offset: 0x0027C850
	// (remove) Token: 0x060005A9 RID: 1449 RVA: 0x0027E688 File Offset: 0x0027C888
	public event Action BeforeNewFileCreated
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170001B0 RID: 432
	// (get) Token: 0x060005AA RID: 1450 RVA: 0x0017937F File Offset: 0x0017757F
	public int CurrentFrameCounter
	{
		get
		{
			return this.Int_2;
		}
	}

	// Token: 0x170001B1 RID: 433
	// (get) Token: 0x060005AB RID: 1451 RVA: 0x00179387 File Offset: 0x00177587
	public static GClass13 Instance
	{
		get
		{
			GClass13 result;
			if ((result = GClass13.Gclass13_0) == null)
			{
				result = (GClass13.Gclass13_0 = new GClass13());
			}
			return result;
		}
	}

	// Token: 0x060005AC RID: 1452 RVA: 0x0027E6C0 File Offset: 0x0027C8C0
	public GClass13()
	{
		this.WaitCallback_0 = new WaitCallback(GClass13.smethod_0);
		this.CustomSampler_0 = CustomSampler.Create("EmbeddedProfiler.Update", false);
		StartOfFrame.OnUpdate += this.Update;
	}

	// Token: 0x060005AD RID: 1453 RVA: 0x0017939D File Offset: 0x0017759D
	public void Dispose()
	{
		this.StopProfiling();
		StartOfFrame.OnUpdate -= this.Update;
	}

	// Token: 0x170001B2 RID: 434
	// (get) Token: 0x060005AE RID: 1454 RVA: 0x001793B6 File Offset: 0x001775B6
	// (set) Token: 0x060005AF RID: 1455 RVA: 0x001793BE File Offset: 0x001775BE
	public bool Started { get; set; }

	// Token: 0x170001B3 RID: 435
	// (get) Token: 0x060005B0 RID: 1456 RVA: 0x001793C7 File Offset: 0x001775C7
	// (set) Token: 0x060005B1 RID: 1457 RVA: 0x001793CF File Offset: 0x001775CF
	public bool Paused
	{
		get
		{
			return this.Bool_0;
		}
		set
		{
			if (this.Started)
			{
				if (this.Bool_0 != value)
				{
					this.Bool_0 = value;
					Profiler.enabled = !value;
					return;
				}
			}
		}
	}

	// Token: 0x060005B2 RID: 1458 RVA: 0x0027E714 File Offset: 0x0027C914
	public void StartProfiling(Func<int, string> fileNameGetter, int framesPerFile, int maxFilesCount, bool paused, params ProfilerArea[] profilerAreas)
	{
		this.StopProfiling();
		this.Func_0 = fileNameGetter;
		this.Int_1 = maxFilesCount;
		this.Int_0 = framesPerFile;
		this.Int_2 = 0;
		this.Int_3 = 0;
		this.Queue_0.Clear();
		GClass13.EnableAreas(profilerAreas);
		this.method_0();
		this.Started = true;
		this.Bool_0 = paused;
		Profiler.enabled = !paused;
	}

	// Token: 0x060005B3 RID: 1459 RVA: 0x001793F5 File Offset: 0x001775F5
	public void StopProfiling()
	{
		if (!this.Started)
		{
			return;
		}
		Profiler.enableBinaryLog = false;
		Profiler.enabled = false;
		Profiler.logFile = "";
		this.Started = false;
		this.Bool_0 = false;
	}

	// Token: 0x060005B4 RID: 1460 RVA: 0x0027E77C File Offset: 0x0027C97C
	public static void EnableAreas(params ProfilerArea[] profilerAreas)
	{
		for (int i = 0; i < Profiler.areaCount; i++)
		{
		}
		if (profilerAreas != null && profilerAreas.Length != 0)
		{
			for (int j = 0; j < profilerAreas.Length; j++)
			{
			}
			return;
		}
	}

	// Token: 0x060005B5 RID: 1461 RVA: 0x00179424 File Offset: 0x00177624
	public void method_0()
	{
		Profiler.logFile = this.method_1();
		Profiler.enableBinaryLog = true;
	}

	// Token: 0x060005B6 RID: 1462 RVA: 0x0027E7B4 File Offset: 0x0027C9B4
	public void Update()
	{
		if (!this.Started || this.Bool_0)
		{
			return;
		}
		Action action = this.action_0;
		if (action != null)
		{
			action();
		}
		if (this.Int_2 >= this.Int_0 - 1)
		{
			Profiler.enableBinaryLog = false;
			Action action2 = this.action_1;
			if (action2 != null)
			{
				action2();
			}
			this.method_0();
			if (this.Queue_0.Count > this.Int_1)
			{
				string state = this.Queue_0.Dequeue();
				if (!this.Bool_1)
				{
					ThreadPool.QueueUserWorkItem(this.WaitCallback_0, state);
				}
				else
				{
					this.Bool_1 = false;
				}
			}
			this.Int_2 = 0;
			return;
		}
		this.Int_2++;
	}

	// Token: 0x060005B7 RID: 1463 RVA: 0x00179437 File Offset: 0x00177637
	public void KeepCurrentFile()
	{
		this.Bool_1 = true;
	}

	// Token: 0x060005B8 RID: 1464 RVA: 0x0027E86C File Offset: 0x0027CA6C
	public static void smethod_0(object state)
	{
		string text = state as string;
		if (text != null && File.Exists(text))
		{
			File.Delete(text);
		}
	}

	// Token: 0x060005B9 RID: 1465 RVA: 0x00179440 File Offset: 0x00177640
	public void PruneAllFiles()
	{
		while (this.Queue_0.Count > 0)
		{
			GClass13.smethod_0(this.Queue_0.Dequeue());
		}
	}

	// Token: 0x060005BA RID: 1466 RVA: 0x0027E894 File Offset: 0x0027CA94
	[CompilerGenerated]
	public string method_1()
	{
		string text = this.Func_0(this.Int_3);
		if (!this.Queue_0.Contains(text))
		{
			this.Queue_0.Enqueue(text);
		}
		this.Int_3++;
		return text;
	}

	// Token: 0x04000590 RID: 1424
	[NonSerialized]
	public static GClass13 Gclass13_0;

	// Token: 0x04000591 RID: 1425
	[NonSerialized]
	public Queue<string> Queue_0 = new Queue<string>();

	// Token: 0x04000592 RID: 1426
	[NonSerialized]
	public WaitCallback WaitCallback_0;

	// Token: 0x04000593 RID: 1427
	[NonSerialized]
	public CustomSampler CustomSampler_0;

	// Token: 0x04000594 RID: 1428
	[NonSerialized]
	public Func<int, string> Func_0;

	// Token: 0x04000595 RID: 1429
	[NonSerialized]
	public int Int_0;

	// Token: 0x04000596 RID: 1430
	[NonSerialized]
	public int Int_1;

	// Token: 0x04000597 RID: 1431
	[NonSerialized]
	public int Int_2;

	// Token: 0x04000598 RID: 1432
	[NonSerialized]
	public int Int_3;

	// Token: 0x04000599 RID: 1433
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400059A RID: 1434
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400059B RID: 1435
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x0400059C RID: 1436
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x0400059D RID: 1437
	public const string UpdateSamplerName = "EmbeddedProfiler.Update";

	// Token: 0x0400059E RID: 1438
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;
}
