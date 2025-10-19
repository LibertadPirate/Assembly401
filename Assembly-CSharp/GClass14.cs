using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Profiling;

// Token: 0x020000D9 RID: 217
public abstract class GClass14
{
	// Token: 0x170001B4 RID: 436
	// (get) Token: 0x060005BB RID: 1467 RVA: 0x00179463 File Offset: 0x00177663
	// (set) Token: 0x060005BC RID: 1468 RVA: 0x0017946A File Offset: 0x0017766A
	public static GClass14.EPauseReason PauseReason { get; set; }

	// Token: 0x170001B5 RID: 437
	// (get) Token: 0x060005BD RID: 1469 RVA: 0x00179472 File Offset: 0x00177672
	public static bool Paused
	{
		get
		{
			return GClass14.PauseReason > GClass14.EPauseReason.None;
		}
	}

	// Token: 0x170001B6 RID: 438
	// (get) Token: 0x060005BE RID: 1470 RVA: 0x0017947C File Offset: 0x0017767C
	public static ApplicationConfigClass.ProfilingSettings ProfilingSettings_0
	{
		get
		{
			return BackendConfigAbstractClass.Config.Profiling;
		}
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x0027E8DC File Offset: 0x0027CADC
	[Conditional("DEBUG")]
	public static void StartSpikeAnalyzer(float triggerTime)
	{
		List<GStruct2> list = new List<GStruct2>();
		List<GStruct2> list2 = new List<GStruct2>();
		GStruct2 item = new GStruct2("PlayerLoop", false);
		List<GStruct2> list3 = new List<GStruct2>
		{
			new GStruct2("FixedUpdate.ScriptRunBehaviourFixedUpdate", false),
			new GStruct2("FixedUpdate.ScriptRunDelayedFixedFrameRate", false),
			new GStruct2("FixedUpdate.DirectorFixedUpdate", false),
			new GStruct2("FixedUpdate.DirectorFixedUpdatePostPhysics", false),
			new GStruct2("PreLateUpdate.UNetUpdate", false)
		};
		List<GStruct2> list4 = new List<GStruct2>();
		foreach (GStruct2 gstruct in list3)
		{
			list4.Add(new GStruct2(gstruct.SamplerName, true));
		}
		switch (GClass14.ProfilingSettings_0.DetectType)
		{
		case GClass14.DetectType.Loop:
			list.Add(item);
			break;
		case GClass14.DetectType.FixedUpdate:
			list.AddRange(list3);
			break;
		case GClass14.DetectType.SingleAVGFixedUpdate:
			list.AddRange(list4);
			break;
		case GClass14.DetectType.LoopWithoutFixedUpdate:
			list.Add(item);
			list2.AddRange(list3);
			break;
		case GClass14.DetectType.LoopWithSingleAVGFixedUpdateOnly:
			list.Add(item);
			list2.AddRange(list3);
			list.AddRange(list4);
			break;
		default:
			throw new ArgumentOutOfRangeException("DetectType");
		}
		string workingDirectory;
		if (!string.IsNullOrEmpty(GClass14.ProfilingSettings_0.WorkingDirectory))
		{
			workingDirectory = GClass14.ProfilingSettings_0.WorkingDirectory;
		}
		else
		{
			workingDirectory = Application.dataPath + "/SpikeAnalyzer/" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss-fff");
		}
		GClass14.Gclass16_0 = new GClass16(workingDirectory, list, list2, triggerTime, GClass14.ProfilingSettings_0.FramesCountPerFile, GClass14.Paused, GClass14.ProfilingSettings_0.ProfilingAreas);
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x00179488 File Offset: 0x00177688
	[Conditional("DEBUG")]
	public static void StopSpikeAnalyzer(bool resetPauseState = true)
	{
		if (resetPauseState)
		{
			GClass14.PauseReason = GClass14.EPauseReason.None;
		}
		GClass16 gclass = Interlocked.Exchange<GClass16>(ref GClass14.Gclass16_0, null);
		if (gclass == null)
		{
			return;
		}
		gclass.Dispose();
	}

	// Token: 0x060005C1 RID: 1473 RVA: 0x001794A8 File Offset: 0x001776A8
	[Conditional("DEBUG")]
	public static void TryStartSpikeAnalyzer()
	{
		bool enableInGameSpikeAnalyzer = GClass14.ProfilingSettings_0.EnableInGameSpikeAnalyzer;
	}

	// Token: 0x060005C2 RID: 1474 RVA: 0x001794B5 File Offset: 0x001776B5
	[Conditional("DEBUG")]
	public static void TryStopSpikeAnalyzer(bool resetPauseState = true)
	{
		bool enableInGameSpikeAnalyzer = GClass14.ProfilingSettings_0.EnableInGameSpikeAnalyzer;
	}

	// Token: 0x060005C3 RID: 1475 RVA: 0x0027EA94 File Offset: 0x0027CC94
	[Conditional("DEBUG")]
	public static void TryPauseSpikeAnalyzer(GClass14.EPauseReason pauseReason)
	{
		if ((GClass14.ProfilingSettings_0.PauseReason & pauseReason) == GClass14.EPauseReason.None)
		{
			return;
		}
		GClass14.EPauseReason epauseReason = GClass14.PauseReason | pauseReason;
		if (epauseReason != GClass14.PauseReason)
		{
			bool flag = GClass14.PauseReason == GClass14.EPauseReason.None;
			GClass14.PauseReason = epauseReason;
			if (flag)
			{
				GClass16 gclass16_ = GClass14.Gclass16_0;
				if (gclass16_ == null)
				{
					return;
				}
				gclass16_.Pause();
			}
		}
	}

	// Token: 0x060005C4 RID: 1476 RVA: 0x0027EAE0 File Offset: 0x0027CCE0
	[Conditional("DEBUG")]
	public static void TryResumeSpikeAnalyzer(GClass14.EPauseReason pauseReason)
	{
		if ((GClass14.ProfilingSettings_0.PauseReason & pauseReason) == GClass14.EPauseReason.None)
		{
			return;
		}
		GClass14.EPauseReason epauseReason = GClass14.PauseReason & ~pauseReason;
		if (epauseReason != GClass14.PauseReason)
		{
			GClass14.PauseReason = epauseReason;
			if (GClass14.PauseReason == GClass14.EPauseReason.None)
			{
				GClass16 gclass16_ = GClass14.Gclass16_0;
				if (gclass16_ == null)
				{
					return;
				}
				gclass16_.Resume();
			}
		}
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x001794C2 File Offset: 0x001776C2
	[Conditional("DEBUG")]
	public static void InitMarks()
	{
		GameObject gameObject = new GameObject("ProfilerHelper_mark (debug only)");
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		GClass14.Rigidbody2D_0 = gameObject.AddComponent<Rigidbody2D>();
		GClass14.Rigidbody2D_0.bodyType = RigidbodyType2D.Kinematic;
		Physics2D.simulationMode = SimulationMode2D.Script;
		Physics2D.autoSyncTransforms = false;
	}

	// Token: 0x060005C6 RID: 1478 RVA: 0x001794F5 File Offset: 0x001776F5
	[Conditional("DEBUG")]
	public static void MakeMark()
	{
		GClass14.Rigidbody2D_0.bodyType = ((GClass14.Rigidbody2D_0.bodyType == RigidbodyType2D.Kinematic) ? RigidbodyType2D.Static : RigidbodyType2D.Kinematic);
	}

	// Token: 0x060005C7 RID: 1479 RVA: 0x0027EB30 File Offset: 0x0027CD30
	public static void PrintMemoryUsage()
	{
		GClass14.smethod_0("Profiler.GetTotalReservedMemory", Profiler.GetTotalReservedMemoryLong());
		GClass14.smethod_0("Profiler.GetTotalAllocatedMemory", Profiler.GetTotalAllocatedMemoryLong());
		GClass14.smethod_0("Profiler.GetTotalUnusedReservedMemory", Profiler.GetTotalUnusedReservedMemoryLong());
		GClass14.smethod_0("Profiler.GetMonoHeapSize", Profiler.GetMonoHeapSizeLong());
		GClass14.smethod_0("Profiler.GetMonoUsedSize", Profiler.GetMonoUsedSizeLong());
		GClass14.smethod_0("GC.GetTotalMemory", (long)((ulong)((uint)GC.GetTotalMemory(true))));
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x0027EB9C File Offset: 0x0027CD9C
	public static void smethod_0(string description, long newValue)
	{
		long num;
		GClass14.Dictionary_0.TryGetValue(description, out num);
		long num2 = newValue - num;
		string text;
		string text2;
		if (num2 > 0L)
		{
			text = "+";
			text2 = "red";
		}
		else
		{
			text = "-";
			text2 = "blue";
		}
		UnityEngine.Debug.LogFormat("{0}: {1} <color={2}>{3}{4}</color>", new object[]
		{
			description,
			GClass856.SplitNumber(newValue, ".", 3),
			text2,
			text,
			GClass856.SplitNumber(Math.Abs(num2), ".", 3)
		});
		GClass14.Dictionary_0[description] = newValue;
	}

	// Token: 0x0400059F RID: 1439
	[CompilerGenerated]
	[NonSerialized]
	public static GClass14.EPauseReason EpauseReason_0;

	// Token: 0x040005A0 RID: 1440
	[NonSerialized]
	public static GClass16 Gclass16_0;

	// Token: 0x040005A1 RID: 1441
	[NonSerialized]
	public static Rigidbody2D Rigidbody2D_0;

	// Token: 0x040005A2 RID: 1442
	[NonSerialized]
	public static Dictionary<string, long> Dictionary_0 = new Dictionary<string, long>();

	// Token: 0x02002207 RID: 8711
	[Flags]
	public enum EPauseReason : byte
	{
		// Token: 0x0400CFC8 RID: 53192
		None = 0,
		// Token: 0x0400CFC9 RID: 53193
		Inventory = 1,
		// Token: 0x0400CFCA RID: 53194
		Snapshot = 2,
		// Token: 0x0400CFCB RID: 53195
		AltTab = 4,
		// Token: 0x0400CFCC RID: 53196
		All = 7
	}

	// Token: 0x02002208 RID: 8712
	public enum DetectType
	{
		// Token: 0x0400CFCE RID: 53198
		Loop,
		// Token: 0x0400CFCF RID: 53199
		FixedUpdate,
		// Token: 0x0400CFD0 RID: 53200
		SingleAVGFixedUpdate,
		// Token: 0x0400CFD1 RID: 53201
		LoopWithoutFixedUpdate,
		// Token: 0x0400CFD2 RID: 53202
		LoopWithSingleAVGFixedUpdateOnly
	}
}
