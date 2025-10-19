using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x020000E2 RID: 226
public class GClass24 : IDisposable
{
	// Token: 0x170001B7 RID: 439
	// (get) Token: 0x06000603 RID: 1539 RVA: 0x0017975D File Offset: 0x0017795D
	public List<GClass24.GStruct6> SpikeSamples { get; } = new List<GClass24.GStruct6>();

	// Token: 0x06000604 RID: 1540 RVA: 0x00179765 File Offset: 0x00177965
	public GClass24(double triggerValue, int maxRecords = 2147483647)
	{
		this.Double_0 = triggerValue;
		this.Int_0 = maxRecords;
	}

	// Token: 0x06000605 RID: 1541 RVA: 0x00179791 File Offset: 0x00177991
	public void Dispose()
	{
	}

	// Token: 0x040005BF RID: 1471
	[NonSerialized]
	public double Double_0;

	// Token: 0x040005C0 RID: 1472
	[NonSerialized]
	public int Int_0;

	// Token: 0x040005C1 RID: 1473
	[NonSerialized]
	public Stopwatch Stopwatch_0 = new Stopwatch();

	// Token: 0x040005C2 RID: 1474
	[CompilerGenerated]
	[NonSerialized]
	public List<GClass24.GStruct6> List_0;

	// Token: 0x02002212 RID: 8722
	public struct GStruct6
	{
		// Token: 0x0400CFEC RID: 53228
		public double Time;

		// Token: 0x0400CFED RID: 53229
		public List<GClass23.GStruct5> Samples;
	}
}
