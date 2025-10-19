using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x02000CF6 RID: 3318
public class GClass1356
{
	// Token: 0x17000E71 RID: 3697
	// (get) Token: 0x060066F7 RID: 26359 RVA: 0x001BCE4A File Offset: 0x001BB04A
	// (set) Token: 0x060066F8 RID: 26360 RVA: 0x001BCE52 File Offset: 0x001BB052
	public GClass1354 PacketsQueueCount { get; set; }

	// Token: 0x17000E72 RID: 3698
	// (get) Token: 0x060066F9 RID: 26361 RVA: 0x001BCE5B File Offset: 0x001BB05B
	// (set) Token: 0x060066FA RID: 26362 RVA: 0x001BCE63 File Offset: 0x001BB063
	public GClass1354 ReceivedPacketsCount { get; set; }

	// Token: 0x17000E73 RID: 3699
	// (get) Token: 0x060066FB RID: 26363 RVA: 0x001BCE6C File Offset: 0x001BB06C
	// (set) Token: 0x060066FC RID: 26364 RVA: 0x001BCE74 File Offset: 0x001BB074
	public GClass1354 ProcessedPacketsCount { get; set; }

	// Token: 0x17000E74 RID: 3700
	// (get) Token: 0x060066FD RID: 26365 RVA: 0x001BCE7D File Offset: 0x001BB07D
	// (set) Token: 0x060066FE RID: 26366 RVA: 0x001BCE85 File Offset: 0x001BB085
	public GClass1354 SkippedPacketsCount { get; set; }

	// Token: 0x17000E75 RID: 3701
	// (get) Token: 0x060066FF RID: 26367 RVA: 0x001BCE8E File Offset: 0x001BB08E
	// (set) Token: 0x06006700 RID: 26368 RVA: 0x001BCE96 File Offset: 0x001BB096
	public GClass1354 UnprocessedPacketsCount { get; set; }

	// Token: 0x17000E76 RID: 3702
	// (get) Token: 0x06006701 RID: 26369 RVA: 0x001BCE9F File Offset: 0x001BB09F
	// (set) Token: 0x06006702 RID: 26370 RVA: 0x001BCEA7 File Offset: 0x001BB0A7
	public GClass1360 MaxPacketsQueueCount { get; set; }

	// Token: 0x17000E77 RID: 3703
	// (get) Token: 0x06006703 RID: 26371 RVA: 0x001BCEB0 File Offset: 0x001BB0B0
	// (set) Token: 0x06006704 RID: 26372 RVA: 0x001BCEB8 File Offset: 0x001BB0B8
	public GClass1360 MaxPacketsQueueTime { get; set; }

	// Token: 0x17000E78 RID: 3704
	// (get) Token: 0x06006705 RID: 26373 RVA: 0x001BCEC1 File Offset: 0x001BB0C1
	// (set) Token: 0x06006706 RID: 26374 RVA: 0x001BCEC9 File Offset: 0x001BB0C9
	public GClass1360 MaxRtt { get; set; }

	// Token: 0x17000E79 RID: 3705
	// (get) Token: 0x06006707 RID: 26375 RVA: 0x001BCED2 File Offset: 0x001BB0D2
	// (set) Token: 0x06006708 RID: 26376 RVA: 0x001BCEDA File Offset: 0x001BB0DA
	public GClass1360 MaxLoss { get; set; }

	// Token: 0x17000E7A RID: 3706
	// (get) Token: 0x06006709 RID: 26377 RVA: 0x001BCEE3 File Offset: 0x001BB0E3
	// (set) Token: 0x0600670A RID: 26378 RVA: 0x001BCEEB File Offset: 0x001BB0EB
	public GClass1360 MaxClientServerTimeDiff { get; set; }

	// Token: 0x17000E7B RID: 3707
	// (get) Token: 0x0600670B RID: 26379 RVA: 0x001BCEF4 File Offset: 0x001BB0F4
	public uint[] MaxClientServerTimeDiffByPlayerValues
	{
		get
		{
			return this.Dictionary_0.Values.ToArray<uint>();
		}
	}

	// Token: 0x0600670C RID: 26380 RVA: 0x004265B4 File Offset: 0x004247B4
	public void CreateMeasurers()
	{
		int framesCountForAvgForTimeMeasurers = BackendConfigAbstractClass.Config.Log.FramesCountForAvgForTimeMeasurers;
		this.PacketsQueueCount = GClass1355.CreateAvgMeasurer("PacketsQueueCount", framesCountForAvgForTimeMeasurers);
		this.ReceivedPacketsCount = GClass1355.CreateAvgMeasurer("ReceivedPacketsCount", framesCountForAvgForTimeMeasurers);
		this.ProcessedPacketsCount = GClass1355.CreateAvgMeasurer("ProcessedPacketsCount", framesCountForAvgForTimeMeasurers);
		this.SkippedPacketsCount = GClass1355.CreateAvgMeasurer("SkippedPacketsCount", framesCountForAvgForTimeMeasurers);
		this.UnprocessedPacketsCount = GClass1355.CreateAvgMeasurer("UnprocessedPacketsCount", framesCountForAvgForTimeMeasurers);
		this.MaxPacketsQueueCount = GClass1355.CreateMaxMeasurer("MaxPacketsQueueCount", framesCountForAvgForTimeMeasurers);
		this.MaxPacketsQueueTime = GClass1355.CreateMaxMeasurer("MaxPacketsQueueTime", framesCountForAvgForTimeMeasurers);
		this.MaxRtt = GClass1355.CreateMaxMeasurer("MaxRtt", framesCountForAvgForTimeMeasurers);
		this.MaxLoss = GClass1355.CreateMaxMeasurer("MaxLoss", framesCountForAvgForTimeMeasurers);
		this.MaxClientServerTimeDiff = GClass1355.CreateMaxMeasurer("MaxClientServerTimeDiff", framesCountForAvgForTimeMeasurers);
	}

	// Token: 0x0600670D RID: 26381 RVA: 0x0042667C File Offset: 0x0042487C
	public void Commit()
	{
		this.PacketsQueueCount.Commit();
		this.ReceivedPacketsCount.Commit();
		this.ProcessedPacketsCount.Commit();
		this.SkippedPacketsCount.Commit();
		this.UnprocessedPacketsCount.Commit();
		this.MaxPacketsQueueCount.Commit();
		this.MaxPacketsQueueTime.Commit();
		this.MaxRtt.Commit();
		this.MaxLoss.Commit();
		this.MaxClientServerTimeDiff.Commit();
	}

	// Token: 0x0600670E RID: 26382 RVA: 0x004266F8 File Offset: 0x004248F8
	public void TrackMaxClientServerTimeDiffByPlayer(string player, uint value)
	{
		uint num = this.Dictionary_0.ContainsKey(player) ? this.Dictionary_0[player] : 0U;
		if (value > num)
		{
			this.Dictionary_0[player] = value;
		}
	}

	// Token: 0x0600670F RID: 26383 RVA: 0x00426734 File Offset: 0x00424934
	public override string ToString()
	{
		return string.Format("ReceivedPacketsCount={0:F1} ProcessedPacketsCount={1:F1} SkippedPacketsCount={2:F1} UnprocessedPacketsCount={3:F1} PacketsQueueCount={4:F1} MaxPacketsQueueCount={5:F1} MaxPacketsQueueTime={6:F1} MaxRtt={7:F1} MaxLoss={8:F1} MaxClientServerTimeDiff={9:F1}", new object[]
		{
			this.ReceivedPacketsCount.MeasureStatistics.Average,
			this.ProcessedPacketsCount.MeasureStatistics.Average,
			this.SkippedPacketsCount.MeasureStatistics.Average,
			this.UnprocessedPacketsCount.MeasureStatistics.Average,
			this.PacketsQueueCount.MeasureStatistics.Average,
			this.MaxPacketsQueueCount.MeasureStatistics.Average,
			this.MaxPacketsQueueTime.MeasureStatistics.Average,
			this.MaxRtt.MeasureStatistics.Average,
			this.MaxLoss.MeasureStatistics.Average,
			this.MaxClientServerTimeDiff.MeasureStatistics.Average
		});
	}

	// Token: 0x04005A59 RID: 23129
	[CompilerGenerated]
	[NonSerialized]
	public GClass1354 Gclass1354_0;

	// Token: 0x04005A5A RID: 23130
	[CompilerGenerated]
	[NonSerialized]
	public GClass1354 Gclass1354_1;

	// Token: 0x04005A5B RID: 23131
	[CompilerGenerated]
	[NonSerialized]
	public GClass1354 Gclass1354_2;

	// Token: 0x04005A5C RID: 23132
	[CompilerGenerated]
	[NonSerialized]
	public GClass1354 Gclass1354_3;

	// Token: 0x04005A5D RID: 23133
	[CompilerGenerated]
	[NonSerialized]
	public GClass1354 Gclass1354_4;

	// Token: 0x04005A5E RID: 23134
	[CompilerGenerated]
	[NonSerialized]
	public GClass1360 Gclass1360_0;

	// Token: 0x04005A5F RID: 23135
	[CompilerGenerated]
	[NonSerialized]
	public GClass1360 Gclass1360_1;

	// Token: 0x04005A60 RID: 23136
	[CompilerGenerated]
	[NonSerialized]
	public GClass1360 Gclass1360_2;

	// Token: 0x04005A61 RID: 23137
	[CompilerGenerated]
	[NonSerialized]
	public GClass1360 Gclass1360_3;

	// Token: 0x04005A62 RID: 23138
	[CompilerGenerated]
	[NonSerialized]
	public GClass1360 Gclass1360_4;

	// Token: 0x04005A63 RID: 23139
	[NonSerialized]
	public Dictionary<string, uint> Dictionary_0 = new Dictionary<string, uint>();
}
