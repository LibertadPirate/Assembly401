using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x02000E79 RID: 3705
public class GClass1520
{
	// Token: 0x06007296 RID: 29334 RVA: 0x00450638 File Offset: 0x0044E838
	public GClass1520(IProgress<float> progress, IEnumerable<string> keys)
	{
		this.Iprogress_0 = progress;
		this.Dictionary_0 = keys.ToDictionary(new Func<string, string>(GClass1520.Class1020.class1020_0.method_0), new Func<string, float>(GClass1520.Class1020.class1020_0.method_1));
		this.Stopwatch_0 = Stopwatch.StartNew();
	}

	// Token: 0x06007297 RID: 29335 RVA: 0x004506A8 File Offset: 0x0044E8A8
	public void Report(string key, float value)
	{
		this.Long_0 = this.Stopwatch_0.ElapsedTicks;
		this.Dictionary_0[key] = value;
		float value2 = this.Dictionary_0.Values.Sum() / (float)this.Dictionary_0.Count;
		this.Iprogress_0.Report(value2);
	}

	// Token: 0x06007298 RID: 29336 RVA: 0x001C4E80 File Offset: 0x001C3080
	public long GetTicksSinceUpdate()
	{
		return this.Stopwatch_0.ElapsedTicks - this.Long_0;
	}

	// Token: 0x06007299 RID: 29337 RVA: 0x001C4E94 File Offset: 0x001C3094
	public TimeSpan GetTimeSinceUpdate()
	{
		return TimeSpan.FromTicks(this.GetTicksSinceUpdate());
	}

	// Token: 0x0400636F RID: 25455
	[NonSerialized]
	public Dictionary<string, float> Dictionary_0;

	// Token: 0x04006370 RID: 25456
	[NonSerialized]
	public IProgress<float> Iprogress_0;

	// Token: 0x04006371 RID: 25457
	[NonSerialized]
	public Stopwatch Stopwatch_0;

	// Token: 0x04006372 RID: 25458
	[NonSerialized]
	public long Long_0;

	// Token: 0x0200283F RID: 10303
	[CompilerGenerated]
	[Serializable]
	public class Class1020
	{
		// Token: 0x06011F76 RID: 73590 RVA: 0x0023B43C File Offset: 0x0023963C
		public string method_0(string x)
		{
			return x;
		}

		// Token: 0x06011F77 RID: 73591 RVA: 0x0023B43F File Offset: 0x0023963F
		public float method_1(string x)
		{
			return 0f;
		}

		// Token: 0x0400E7B3 RID: 59315
		public static readonly GClass1520.Class1020 class1020_0 = new GClass1520.Class1020();

		// Token: 0x0400E7B4 RID: 59316
		public static Func<string, string> func_0;

		// Token: 0x0400E7B5 RID: 59317
		public static Func<string, float> func_1;
	}
}
