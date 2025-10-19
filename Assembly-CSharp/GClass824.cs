using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000695 RID: 1685
public class GClass824
{
	// Token: 0x1700092F RID: 2351
	// (get) Token: 0x060037E6 RID: 14310 RVA: 0x0019BFFD File Offset: 0x0019A1FD
	// (set) Token: 0x060037E7 RID: 14311 RVA: 0x0019C005 File Offset: 0x0019A205
	public float DeltaTime { get; set; }

	// Token: 0x060037E8 RID: 14312 RVA: 0x0034B7E8 File Offset: 0x003499E8
	public void RecordDeltaTime()
	{
		if (this.Stopwatch_0.IsRunning)
		{
			long elapsedMilliseconds = this.Stopwatch_0.ElapsedMilliseconds;
			this.DeltaTime = (float)((double)(elapsedMilliseconds - this.Long_1) / 1000.0);
			this.Long_1 = elapsedMilliseconds;
		}
		else
		{
			this.Stopwatch_0.Start();
			this.DeltaTime = Time.unscaledDeltaTime;
		}
		if (this.Long_1 > 10800000L)
		{
			this.Long_1 = 0L;
			this.Stopwatch_0.Restart();
		}
	}

	// Token: 0x04002BFF RID: 11263
	[NonSerialized]
	public const long Long_0 = 10800000L;

	// Token: 0x04002C00 RID: 11264
	[NonSerialized]
	public Stopwatch Stopwatch_0 = new Stopwatch();

	// Token: 0x04002C01 RID: 11265
	[NonSerialized]
	public long Long_1;

	// Token: 0x04002C02 RID: 11266
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;
}
