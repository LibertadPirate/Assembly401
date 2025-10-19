using System;
using System.Diagnostics;
using UnityEngine;

// Token: 0x020000E0 RID: 224
public abstract class CounterCreatorAbstractClass
{
	// Token: 0x060005EE RID: 1518 RVA: 0x0027F248 File Offset: 0x0027D448
	[Conditional("UNITY_EDITOR")]
	[Conditional("ENABLE_DEBUG_TIME_MEASURER")]
	public static void Start(string name)
	{
		double value = CounterCreatorAbstractClass.Stopwatch_0.ElapsedMillisecondsAsDouble();
		CounterCreatorAbstractClass.Gclass20_0 = CounterCreatorAbstractClass.Gclass19_0.StartDiff(name, value, CounterCreatorAbstractClass.Gclass20_0);
	}

	// Token: 0x060005EF RID: 1519 RVA: 0x0027F278 File Offset: 0x0027D478
	[Conditional("UNITY_EDITOR")]
	[Conditional("ENABLE_DEBUG_TIME_MEASURER")]
	public static void Finish(string name)
	{
		double value = CounterCreatorAbstractClass.Stopwatch_0.ElapsedMillisecondsAsDouble();
		CounterCreatorAbstractClass.Gclass19_0.FinishDiff(name, value);
		GClass19.GClass20 gclass20_ = CounterCreatorAbstractClass.Gclass20_0;
		CounterCreatorAbstractClass.Gclass20_0 = ((gclass20_ != null) ? gclass20_.Parent : null);
	}

	// Token: 0x060005F0 RID: 1520 RVA: 0x00179667 File Offset: 0x00177867
	public static CounterCreatorAbstractClass.GStruct3 StartWithToken(string name)
	{
		return new CounterCreatorAbstractClass.GStruct3(name);
	}

	// Token: 0x060005F1 RID: 1521 RVA: 0x0017966F File Offset: 0x0017786F
	public static string GetReport(string title, bool fullName = true)
	{
		return "Time samples of " + title + ":\n" + CounterCreatorAbstractClass.Gclass19_0.GetReport(fullName);
	}

	// Token: 0x060005F2 RID: 1522 RVA: 0x0027F2B4 File Offset: 0x0027D4B4
	[Conditional("UNITY_EDITOR")]
	[Conditional("ENABLE_DEBUG_TIME_MEASURER")]
	public static void PrintReport(string title, bool fullName = true)
	{
		string report = CounterCreatorAbstractClass.GetReport(title, fullName);
		if (CounterCreatorAbstractClass.Action_0 != null)
		{
			CounterCreatorAbstractClass.Action_0(report);
			return;
		}
		UnityEngine.Debug.Log(report);
	}

	// Token: 0x060005F3 RID: 1523 RVA: 0x0017968C File Offset: 0x0017788C
	[Conditional("UNITY_EDITOR")]
	[Conditional("ENABLE_DEBUG_TIME_MEASURER")]
	public static void Clear()
	{
		CounterCreatorAbstractClass.Gclass19_0.Clear();
	}

	// Token: 0x060005F4 RID: 1524 RVA: 0x00179698 File Offset: 0x00177898
	[Conditional("UNITY_EDITOR")]
	[Conditional("ENABLE_DEBUG_TIME_MEASURER")]
	public static void SetPrintDelegate(Action<string> printDelegate)
	{
		CounterCreatorAbstractClass.Action_0 = printDelegate;
	}

	// Token: 0x040005B6 RID: 1462
	[NonSerialized]
	public static GClass19 Gclass19_0 = new GClass19();

	// Token: 0x040005B7 RID: 1463
	[NonSerialized]
	public static Stopwatch Stopwatch_0;

	// Token: 0x040005B8 RID: 1464
	[NonSerialized]
	public static GClass19.GClass20 Gclass20_0;

	// Token: 0x040005B9 RID: 1465
	[NonSerialized]
	public static Action<string> Action_0;

	// Token: 0x0200220F RID: 8719
	public struct GStruct3 : IDisposable
	{
		// Token: 0x06010D60 RID: 68960 RVA: 0x0022F028 File Offset: 0x0022D228
		public GStruct3(string counterName)
		{
			this.String_0 = counterName;
		}

		// Token: 0x06010D61 RID: 68961 RVA: 0x0022F031 File Offset: 0x0022D231
		public void Dispose()
		{
		}

		// Token: 0x0400CFE7 RID: 53223
		[NonSerialized]
		public string String_0;
	}
}
