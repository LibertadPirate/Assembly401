using System;
using System.Diagnostics;

// Token: 0x02000CFC RID: 3324
public class GClass1361
{
	// Token: 0x17000E8E RID: 3726
	// (get) Token: 0x0600674A RID: 26442 RVA: 0x00426F2C File Offset: 0x0042512C
	public double CurrentMilliseconds
	{
		get
		{
			return new TimeSpan(this.Stopwatch_0.ElapsedTicks).TotalMilliseconds;
		}
	}

	// Token: 0x0600674B RID: 26443 RVA: 0x001BD0E3 File Offset: 0x001BB2E3
	public GClass1361(string name, IFPSMeasureStatistics measureStatistics)
	{
		this.GroupName = name;
		this.Stopwatch_0 = new Stopwatch();
		this.Bool_0 = false;
		this.MeasureStatistics = measureStatistics;
	}

	// Token: 0x0600674C RID: 26444 RVA: 0x001BD10B File Offset: 0x001BB30B
	public void StartMeasure()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.Bool_0 = true;
		this.Stopwatch_0.Reset();
		this.Stopwatch_0.Start();
	}

	// Token: 0x0600674D RID: 26445 RVA: 0x00426F54 File Offset: 0x00425154
	public void StopMeasure(bool summarize = false)
	{
		if (!this.Bool_0)
		{
			return;
		}
		this.Stopwatch_0.Stop();
		this.Bool_0 = false;
		if (summarize)
		{
			this.Long_0 += this.Stopwatch_0.ElapsedTicks;
			return;
		}
		this.Long_0 = this.Stopwatch_0.ElapsedTicks;
		this.AddMeasurement();
	}

	// Token: 0x0600674E RID: 26446 RVA: 0x00426FB0 File Offset: 0x004251B0
	public void AddMeasurement()
	{
		TimeSpan timeSpan = new TimeSpan(this.Long_0);
		this.MeasureStatistics.AddMeasurement(new GStruct132
		{
			Value = timeSpan.TotalMilliseconds,
			DateTime = DateTime.UtcNow
		});
		this.Long_0 = 0L;
	}

	// Token: 0x04005A8C RID: 23180
	public readonly string GroupName;

	// Token: 0x04005A8D RID: 23181
	public readonly IFPSMeasureStatistics MeasureStatistics;

	// Token: 0x04005A8E RID: 23182
	[NonSerialized]
	public Stopwatch Stopwatch_0;

	// Token: 0x04005A8F RID: 23183
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04005A90 RID: 23184
	[NonSerialized]
	public long Long_0;
}
