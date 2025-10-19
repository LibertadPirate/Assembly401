using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Profiling;

// Token: 0x020021A9 RID: 8617
public abstract class GClass4062
{
	// Token: 0x06010BC6 RID: 68550 RVA: 0x0022E005 File Offset: 0x0022C205
	[Conditional("DEBUG")]
	public static void BeginSampleInMainThread(string name)
	{
		if (!GClass4062.Boolean_0)
		{
			UnityEngine.Debug.LogError("Invalid thread. Begin Sample:'" + name + "' skipped.");
		}
	}

	// Token: 0x06010BC7 RID: 68551 RVA: 0x0022E023 File Offset: 0x0022C223
	[Conditional("DEBUG")]
	public static void BeginSample(string name, [CallerMemberName] string callerMemberName = "")
	{
	}

	// Token: 0x06010BC8 RID: 68552 RVA: 0x0022E025 File Offset: 0x0022C225
	public static void ReleaseBeginSample(string name, [CallerMemberName] string callerMemberName = "")
	{
	}

	// Token: 0x06010BC9 RID: 68553 RVA: 0x0022E027 File Offset: 0x0022C227
	[Conditional("DEBUG")]
	public static void smethod_0(string name, string callerMemberName)
	{
		bool boolean_ = GClass4062.Boolean_0;
	}

	// Token: 0x06010BCA RID: 68554 RVA: 0x0022E02F File Offset: 0x0022C22F
	[Conditional("PROFILER_MARKERS_DEBUG")]
	public static void smethod_1(string name, string callerMemberName)
	{
		GClass4062.Stack_0.Push(new GClass4062.Struct1306(name, callerMemberName));
	}

	// Token: 0x06010BCB RID: 68555 RVA: 0x0022E042 File Offset: 0x0022C242
	[Conditional("DEBUG")]
	public static void EndSampleIsMainThread()
	{
		if (!GClass4062.Boolean_0)
		{
			UnityEngine.Debug.LogError("Invalid thread. End Sample skipped.");
		}
	}

	// Token: 0x06010BCC RID: 68556 RVA: 0x0022E055 File Offset: 0x0022C255
	[Conditional("DEBUG")]
	public static void EndSample(bool ignoreInconsistency = false, [CallerMemberName] string callerMemberName = "")
	{
	}

	// Token: 0x06010BCD RID: 68557 RVA: 0x0022E057 File Offset: 0x0022C257
	[Conditional("ENABLE_RELEASE_PROFILER")]
	public static void ReleaseEndSample(bool ignoreInconsistency = false, [CallerMemberName] string callerMemberName = "")
	{
	}

	// Token: 0x06010BCE RID: 68558 RVA: 0x0022E059 File Offset: 0x0022C259
	[Conditional("DEBUG")]
	public static void smethod_2(bool ignoreInconsistency, string callerMemberName)
	{
		bool boolean_ = GClass4062.Boolean_0;
	}

	// Token: 0x06010BCF RID: 68559 RVA: 0x0063A864 File Offset: 0x00638A64
	[Conditional("PROFILER_MARKERS_DEBUG")]
	public static void smethod_3(string callerMemberName, bool ignoreInconsistency)
	{
		if (GClass4062.Stack_0.Count > 0)
		{
			GClass4062.Struct1306 @struct = GClass4062.Stack_0.Pop();
			if (@struct.CallerMemberName != callerMemberName && !ignoreInconsistency)
			{
				UnityEngine.Debug.LogErrorFormat("Profiler sample '{0}' started at '{1}' but finished at '{2}'", new object[]
				{
					@struct.MarkerName,
					@struct.CallerMemberName,
					callerMemberName
				});
				UnityEngine.Debug.Break();
				return;
			}
		}
		else
		{
			UnityEngine.Debug.LogError("No markers left but EndSample was called");
			UnityEngine.Debug.Break();
		}
	}

	// Token: 0x06010BD0 RID: 68560 RVA: 0x0022E061 File Offset: 0x0022C261
	[Conditional("PROFILER_MARKERS_DEBUG")]
	public static void smethod_4()
	{
		if (GClass4062.Int_0 != Time.frameCount)
		{
			GClass4062.Int_0 = Time.frameCount;
		}
	}

	// Token: 0x06010BD1 RID: 68561 RVA: 0x0063A8D8 File Offset: 0x00638AD8
	[Conditional("PROFILER_MARKERS_DEBUG")]
	public static void smethod_5()
	{
		if (GClass4062.Stack_0.Count > 0)
		{
			string text = string.Join<GClass4062.Struct1306>("\n", GClass4062.Stack_0);
			GClass4062.Stack_0.Clear();
			UnityEngine.Debug.LogErrorFormat("Profiler samples have been left on frame changed:\n{0}", new object[]
			{
				text
			});
			UnityEngine.Debug.Break();
		}
	}

	// Token: 0x17002C80 RID: 11392
	// (get) Token: 0x06010BD2 RID: 68562 RVA: 0x0022E079 File Offset: 0x0022C279
	// (set) Token: 0x06010BD3 RID: 68563 RVA: 0x0022E080 File Offset: 0x0022C280
	public static bool enabled
	{
		get
		{
			return Profiler.enabled;
		}
		set
		{
			Profiler.enabled = value;
		}
	}

	// Token: 0x06010BD4 RID: 68564 RVA: 0x0022E088 File Offset: 0x0022C288
	[Conditional("DEBUG")]
	public static void BeginSampleDouble(string name1, string name2, [CallerMemberName] string callerMemberName = "")
	{
		bool boolean_ = GClass4062.Boolean_0;
	}

	// Token: 0x06010BD5 RID: 68565 RVA: 0x0022E090 File Offset: 0x0022C290
	[Conditional("DEBUG")]
	public static void EndSampleDouble([CallerMemberName] string callerMemberName = "")
	{
		bool boolean_ = GClass4062.Boolean_0;
	}

	// Token: 0x06010BD6 RID: 68566 RVA: 0x0063A928 File Offset: 0x00638B28
	public static GClass4062.GStruct463 BeginSampleWithToken(string name, [CallerMemberName] string callerMemberName = "")
	{
		return default(GClass4062.GStruct463);
	}

	// Token: 0x06010BD7 RID: 68567 RVA: 0x0063A940 File Offset: 0x00638B40
	public static GClass4062.GStruct464 ReleaseBeginSampleWithToken(string name, [CallerMemberName] string callerMemberName = "")
	{
		GClass4062.ReleaseBeginSample(name, callerMemberName);
		return default(GClass4062.GStruct464);
	}

	// Token: 0x17002C81 RID: 11393
	// (get) Token: 0x06010BD8 RID: 68568 RVA: 0x0022E098 File Offset: 0x0022C298
	public static bool Boolean_0
	{
		get
		{
			return Thread.CurrentThread.ManagedThreadId == 1;
		}
	}

	// Token: 0x0400CD38 RID: 52536
	[NonSerialized]
	public static Stack<GClass4062.Struct1306> Stack_0 = new Stack<GClass4062.Struct1306>();

	// Token: 0x0400CD39 RID: 52537
	[NonSerialized]
	public static int Int_0;

	// Token: 0x020038FB RID: 14587
	public struct GStruct463 : IDisposable
	{
		// Token: 0x060159B4 RID: 88500 RVA: 0x0026358A File Offset: 0x0026178A
		public void Dispose()
		{
		}
	}

	// Token: 0x020038FC RID: 14588
	public struct GStruct464 : IDisposable
	{
		// Token: 0x060159B5 RID: 88501 RVA: 0x0026358C File Offset: 0x0026178C
		public void Dispose()
		{
		}
	}

	// Token: 0x020038FD RID: 14589
	public readonly struct Struct1306
	{
		// Token: 0x060159B6 RID: 88502 RVA: 0x0026358E File Offset: 0x0026178E
		public Struct1306(string markerName, string callerMemberName)
		{
			this.MarkerName = markerName;
			this.CallerMemberName = callerMemberName;
		}

		// Token: 0x060159B7 RID: 88503 RVA: 0x0026359E File Offset: 0x0026179E
		public override string ToString()
		{
			return "MarkerName: " + this.MarkerName + " | CallerMemberName: " + this.CallerMemberName;
		}

		// Token: 0x0401260A RID: 75274
		public readonly string MarkerName;

		// Token: 0x0401260B RID: 75275
		public readonly string CallerMemberName;
	}
}
