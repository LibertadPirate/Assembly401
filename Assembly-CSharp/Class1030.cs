using System;
using System.Collections.Generic;
using System.Diagnostics;

// Token: 0x02000E8A RID: 3722
public class Class1030
{
	// Token: 0x060072DE RID: 29406 RVA: 0x001C51F9 File Offset: 0x001C33F9
	[Conditional("DEBUG")]
	public void BeginSample(string jobId, string jobStageId)
	{
		if (!this.Enabled)
		{
			return;
		}
		this.Gclass1621_0 = this.method_0(jobId, jobStageId);
		Class1030.Stopwatch_0.Start();
	}

	// Token: 0x060072DF RID: 29407 RVA: 0x001C521C File Offset: 0x001C341C
	[Conditional("DEBUG")]
	public void EndSample()
	{
		if (!this.Enabled)
		{
			return;
		}
		Class1030.Stopwatch_0.Stop();
		this.Gclass1621_0.AddValue((double)Class1030.Stopwatch_0.ElapsedMilliseconds);
		this.Gclass1621_0 = null;
		Class1030.Stopwatch_0.Reset();
	}

	// Token: 0x060072E0 RID: 29408 RVA: 0x004507B0 File Offset: 0x0044E9B0
	public GClass1621 method_0(string jobId, string jobStageId)
	{
		Dictionary<string, GClass1621> dictionary;
		if (!this.Dictionary_0.TryGetValue(jobId, out dictionary))
		{
			dictionary = new Dictionary<string, GClass1621>();
			this.Dictionary_0[jobId] = dictionary;
		}
		GClass1621 gclass;
		if (!dictionary.TryGetValue(jobStageId, out gclass))
		{
			gclass = new GClass1621();
			dictionary[jobStageId] = gclass;
		}
		return gclass;
	}

	// Token: 0x060072E1 RID: 29409 RVA: 0x001C5258 File Offset: 0x001C3458
	public string GetReport()
	{
		return "<disabled>";
	}

	// Token: 0x0400638A RID: 25482
	[NonSerialized]
	public Dictionary<string, Dictionary<string, GClass1621>> Dictionary_0 = new Dictionary<string, Dictionary<string, GClass1621>>();

	// Token: 0x0400638B RID: 25483
	[NonSerialized]
	public static Stopwatch Stopwatch_0 = new Stopwatch();

	// Token: 0x0400638C RID: 25484
	[NonSerialized]
	public GClass1621 Gclass1621_0;

	// Token: 0x0400638D RID: 25485
	public bool Enabled;
}
