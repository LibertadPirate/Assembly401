using System;
using System.Diagnostics;
using System.Threading;

// Token: 0x02000CB3 RID: 3251
public struct GStruct125
{
	// Token: 0x060064D3 RID: 25811 RVA: 0x0041FE78 File Offset: 0x0041E078
	public GStruct125(int n)
	{
		this.Stopwatch_0 = new Stopwatch();
		this.Stopwatch_0.Start();
		this.Gstruct124_0 = new GStruct124(n);
		this.Double_0 = 0.0;
		this.average = 0.0;
	}

	// Token: 0x060064D4 RID: 25812 RVA: 0x0041FEC8 File Offset: 0x0041E0C8
	public void Begin()
	{
		this.Double_0 = this.Stopwatch_0.Elapsed.TotalSeconds;
	}

	// Token: 0x060064D5 RID: 25813 RVA: 0x0041FEF0 File Offset: 0x0041E0F0
	public void End()
	{
		double newValue = this.Stopwatch_0.Elapsed.TotalSeconds - this.Double_0;
		this.Gstruct124_0.Add(newValue);
		Interlocked.Exchange(ref this.average, this.Gstruct124_0.Value);
	}

	// Token: 0x04005926 RID: 22822
	[NonSerialized]
	public Stopwatch Stopwatch_0;

	// Token: 0x04005927 RID: 22823
	[NonSerialized]
	public double Double_0;

	// Token: 0x04005928 RID: 22824
	[NonSerialized]
	public GStruct124 Gstruct124_0;

	// Token: 0x04005929 RID: 22825
	public double average;
}
