using System;
using System.Runtime.CompilerServices;

// Token: 0x020015A1 RID: 5537
public class MetricsCollectorClass : MetricsCollectorAbstractClass
{
	// Token: 0x17001ACA RID: 6858
	// (get) Token: 0x0600AF05 RID: 44805 RVA: 0x001EC6F4 File Offset: 0x001EA8F4
	public GClass2625 RenderBinMetricCollector { get; }

	// Token: 0x17001ACB RID: 6859
	// (get) Token: 0x0600AF06 RID: 44806 RVA: 0x001EC6FC File Offset: 0x001EA8FC
	public GClass2617 GameUpdateBinMetricCollector { get; }

	// Token: 0x0600AF07 RID: 44807 RVA: 0x0050E58C File Offset: 0x0050C78C
	public MetricsCollectorClass(MetricsConfigClass metricsConfig, ICurrentRaidNumber raidCounter) : base(raidCounter)
	{
		this.SettingsPauseReason = metricsConfig.PauseReasons.ToBitMask(GClass14.EPauseReason.All);
		base.FrameBinMetricCollector = new GClass2615(metricsConfig.Keys);
		base.method_0(base.FrameBinMetricCollector);
		this.RenderBinMetricCollector = new GClass2625(metricsConfig.RenderBins);
		base.method_0(this.RenderBinMetricCollector);
		this.GameUpdateBinMetricCollector = new GClass2617(metricsConfig.GameUpdateBins);
		base.method_0(this.GameUpdateBinMetricCollector);
		base.MemoryMetricCollector = new GClass2627(metricsConfig.MemoryMeasureInterval, 30f);
		base.method_0(base.MemoryMetricCollector);
	}

	// Token: 0x17001ACC RID: 6860
	// (get) Token: 0x0600AF08 RID: 44808 RVA: 0x001EC704 File Offset: 0x001EA904
	public GClass14.EPauseReason SettingsPauseReason { get; }

	// Token: 0x17001ACD RID: 6861
	// (get) Token: 0x0600AF09 RID: 44809 RVA: 0x001EC70C File Offset: 0x001EA90C
	// (set) Token: 0x0600AF0A RID: 44810 RVA: 0x001EC713 File Offset: 0x001EA913
	public static GClass14.EPauseReason PauseReason { get; set; }

	// Token: 0x17001ACE RID: 6862
	// (get) Token: 0x0600AF0B RID: 44811 RVA: 0x001EC71B File Offset: 0x001EA91B
	public static bool Paused
	{
		get
		{
			return MetricsCollectorClass.PauseReason > GClass14.EPauseReason.None;
		}
	}

	// Token: 0x0600AF0C RID: 44812 RVA: 0x0050E62C File Offset: 0x0050C82C
	public void TryPauseFrameRelatedMetrics(GClass14.EPauseReason pauseReason)
	{
		if ((this.SettingsPauseReason & pauseReason) == GClass14.EPauseReason.None)
		{
			return;
		}
		GClass14.EPauseReason epauseReason = MetricsCollectorClass.PauseReason | pauseReason;
		if (epauseReason != MetricsCollectorClass.PauseReason)
		{
			bool flag = MetricsCollectorClass.PauseReason == GClass14.EPauseReason.None;
			MetricsCollectorClass.PauseReason = epauseReason;
			if (flag)
			{
				this.method_1(true);
			}
		}
	}

	// Token: 0x0600AF0D RID: 44813 RVA: 0x0050E66C File Offset: 0x0050C86C
	public void TryResumeFrameRelatedMetrics(GClass14.EPauseReason pauseReason)
	{
		if ((this.SettingsPauseReason & pauseReason) == GClass14.EPauseReason.None)
		{
			return;
		}
		GClass14.EPauseReason epauseReason = MetricsCollectorClass.PauseReason & ~pauseReason;
		if (epauseReason != MetricsCollectorClass.PauseReason)
		{
			MetricsCollectorClass.PauseReason = epauseReason;
			if (MetricsCollectorClass.PauseReason == GClass14.EPauseReason.None)
			{
				this.method_1(false);
			}
		}
	}

	// Token: 0x0600AF0E RID: 44814 RVA: 0x001EC725 File Offset: 0x001EA925
	public void method_1(bool pause)
	{
		base.FrameBinMetricCollector.Paused = pause;
		this.RenderBinMetricCollector.Paused = pause;
		this.GameUpdateBinMetricCollector.Paused = pause;
	}

	// Token: 0x04008DCA RID: 36298
	[CompilerGenerated]
	[NonSerialized]
	public GClass2625 Gclass2625_0;

	// Token: 0x04008DCB RID: 36299
	[CompilerGenerated]
	[NonSerialized]
	public GClass2617 Gclass2617_0;

	// Token: 0x04008DCC RID: 36300
	[CompilerGenerated]
	[NonSerialized]
	public GClass14.EPauseReason EpauseReason_0;

	// Token: 0x04008DCD RID: 36301
	[CompilerGenerated]
	[NonSerialized]
	public static GClass14.EPauseReason EpauseReason_1;
}
