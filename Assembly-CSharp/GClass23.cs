using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020000E1 RID: 225
public class GClass23
{
	// Token: 0x060005F5 RID: 1525 RVA: 0x001796A0 File Offset: 0x001778A0
	public GClass23()
	{
		this.Stopwatch_0.Start();
	}

	// Token: 0x060005F6 RID: 1526 RVA: 0x001796D4 File Offset: 0x001778D4
	public static double smethod_0(double ticks)
	{
		return ticks / (double)Stopwatch.Frequency * 1000.0;
	}

	// Token: 0x060005F7 RID: 1527 RVA: 0x001796E8 File Offset: 0x001778E8
	public double method_0()
	{
		return (double)this.Stopwatch_0.ElapsedTicks;
	}

	// Token: 0x060005F8 RID: 1528 RVA: 0x0027F2E4 File Offset: 0x0027D4E4
	public GClass19.GClass20 method_1(string name)
	{
		GClass19.GClass20 gclass = this.Gclass19_0.StartDiff(name, this.method_0(), this.Gclass20_0);
		this.Gclass20_0 = gclass;
		return gclass;
	}

	// Token: 0x060005F9 RID: 1529 RVA: 0x0027F314 File Offset: 0x0027D514
	public void method_2(GClass19.GClass20 counter)
	{
		counter.FinishDiff(this.method_0());
		if (this.Gclass20_0 == counter)
		{
			this.Gclass20_0 = this.Gclass20_0.Parent;
		}
		else
		{
			string format = "Finishing {0} but current counter is {1}";
			object[] array = new object[2];
			array[0] = counter.GetFullName();
			int num = 1;
			GClass19.GClass20 gclass20_ = this.Gclass20_0;
			array[num] = ((gclass20_ != null) ? gclass20_.GetFullName() : null);
			UnityEngine.Debug.LogWarningFormat(format, array);
			this.Gclass20_0 = counter.Parent;
		}
		this.Bool_0 = true;
	}

	// Token: 0x060005FA RID: 1530 RVA: 0x001796F6 File Offset: 0x001778F6
	public void BeginSample(string name)
	{
		this.method_1(name);
	}

	// Token: 0x060005FB RID: 1531 RVA: 0x0027F38C File Offset: 0x0027D58C
	public GClass23.GStruct4 BeginSampleWithToken(string name)
	{
		GClass19.GClass20 counter = this.method_1(name);
		return new GClass23.GStruct4(this, counter);
	}

	// Token: 0x060005FC RID: 1532 RVA: 0x0027F3A8 File Offset: 0x0027D5A8
	public void EndSample(string name)
	{
		GClass19.GClass20 counter = this.Gclass19_0.GetCounter(name);
		this.method_2(counter);
	}

	// Token: 0x060005FD RID: 1533 RVA: 0x00179700 File Offset: 0x00177900
	public void EndSample()
	{
		if (this.Gclass20_0 != null)
		{
			this.method_2(this.Gclass20_0);
			return;
		}
		UnityEngine.Debug.LogWarning("No current counter to finish");
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x00179721 File Offset: 0x00177921
	public void Reset()
	{
		this.Gclass19_0.Reset();
		this.Gclass20_0 = null;
		this.Bool_0 = false;
	}

	// Token: 0x060005FF RID: 1535 RVA: 0x0017973C File Offset: 0x0017793C
	public void Clear()
	{
		this.Gclass19_0.Clear();
		this.Gclass20_0 = null;
	}

	// Token: 0x06000600 RID: 1536 RVA: 0x0027F3CC File Offset: 0x0027D5CC
	public string GetStringReport()
	{
		this.StringBuilder_0.Clear();
		foreach (GClass19.GClass20 gclass in this.Gclass19_0.GetCounters().Values)
		{
			if (gclass.IsValidResultValue)
			{
				double num = GClass23.smethod_0(gclass.Result);
				this.StringBuilder_0.AppendFormat("{0}: {1:0.##}\n", gclass.GetFullName(), num);
			}
		}
		return this.StringBuilder_0.ToString();
	}

	// Token: 0x06000601 RID: 1537 RVA: 0x00179750 File Offset: 0x00177950
	public void PrintReport()
	{
		UnityEngine.Debug.Log(this.GetStringReport());
	}

	// Token: 0x06000602 RID: 1538 RVA: 0x0027F46C File Offset: 0x0027D66C
	[CanBeNull]
	public List<GClass23.GStruct5> GetSamples(bool fullSampleName)
	{
		if (!this.Bool_0)
		{
			return null;
		}
		List<GClass23.GStruct5> list = new List<GClass23.GStruct5>();
		Dictionary<string, GClass19.GClass20>.Enumerator enumerator = this.Gclass19_0.GetCounters().GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<string, GClass19.GClass20> keyValuePair = enumerator.Current;
			GClass19.GClass20 value = keyValuePair.Value;
			if (value.IsValidResultValue)
			{
				double value2 = GClass23.smethod_0(value.Result);
				list.Add(new GClass23.GStruct5(fullSampleName ? value.GetFullName() : value.Name, value2));
			}
		}
		enumerator.Dispose();
		return list;
	}

	// Token: 0x040005BA RID: 1466
	[NonSerialized]
	public Stopwatch Stopwatch_0 = new Stopwatch();

	// Token: 0x040005BB RID: 1467
	[NonSerialized]
	public StringBuilder StringBuilder_0 = new StringBuilder();

	// Token: 0x040005BC RID: 1468
	[NonSerialized]
	public GClass19 Gclass19_0 = new GClass19();

	// Token: 0x040005BD RID: 1469
	[NonSerialized]
	public GClass19.GClass20 Gclass20_0;

	// Token: 0x040005BE RID: 1470
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002210 RID: 8720
	public readonly struct GStruct4 : IDisposable
	{
		// Token: 0x06010D62 RID: 68962 RVA: 0x0022F033 File Offset: 0x0022D233
		public GStruct4(GClass23 simpleProfiler, GClass19.GClass20 counter)
		{
			this.Gclass23_0 = simpleProfiler;
			this.Gclass20_0 = counter;
		}

		// Token: 0x06010D63 RID: 68963 RVA: 0x0022F043 File Offset: 0x0022D243
		public void Dispose()
		{
			this.Gclass23_0.method_2(this.Gclass20_0);
		}

		// Token: 0x0400CFE8 RID: 53224
		[NonSerialized]
		public GClass23 Gclass23_0;

		// Token: 0x0400CFE9 RID: 53225
		[NonSerialized]
		public GClass19.GClass20 Gclass20_0;
	}

	// Token: 0x02002211 RID: 8721
	public struct GStruct5
	{
		// Token: 0x06010D64 RID: 68964 RVA: 0x0022F056 File Offset: 0x0022D256
		public GStruct5(string name, double value)
		{
			this.name = name;
			this.value = value;
		}

		// Token: 0x0400CFEA RID: 53226
		public string name;

		// Token: 0x0400CFEB RID: 53227
		public double value;
	}
}
