using System;
using System.Runtime.CompilerServices;

// Token: 0x02001592 RID: 5522
public class ClientMetricsClass : MetricsCollectorAbstractClass
{
	// Token: 0x17001AB8 RID: 6840
	// (get) Token: 0x0600AEC9 RID: 44745 RVA: 0x001EC554 File Offset: 0x001EA754
	public GClass2625 RenderBinMetricCollector { get; }

	// Token: 0x17001AB9 RID: 6841
	// (get) Token: 0x0600AECA RID: 44746 RVA: 0x001EC55C File Offset: 0x001EA75C
	public GClass2617 GameUpdateBinMetricCollector { get; }

	// Token: 0x17001ABA RID: 6842
	// (get) Token: 0x0600AECB RID: 44747 RVA: 0x001EC564 File Offset: 0x001EA764
	public GClass2623 MaxRttBinMetricCollector { get; }

	// Token: 0x17001ABB RID: 6843
	// (get) Token: 0x0600AECC RID: 44748 RVA: 0x001EC56C File Offset: 0x001EA76C
	public GClass2620 MaxLossBinMetricCollector { get; }

	// Token: 0x17001ABC RID: 6844
	// (get) Token: 0x0600AECD RID: 44749 RVA: 0x001EC574 File Offset: 0x001EA774
	public GClass2618 MaxClientServerTimeDiffBinMetricCollector { get; }

	// Token: 0x17001ABD RID: 6845
	// (get) Token: 0x0600AECE RID: 44750 RVA: 0x001EC57C File Offset: 0x001EA77C
	public GClass2619 MaxClientServerTimeDiffByPlayerBinMetricCollector { get; }

	// Token: 0x17001ABE RID: 6846
	// (get) Token: 0x0600AECF RID: 44751 RVA: 0x001EC584 File Offset: 0x001EA784
	public GClass2621 MaxPacketsQueueCountBinMetricCollector { get; }

	// Token: 0x17001ABF RID: 6847
	// (get) Token: 0x0600AED0 RID: 44752 RVA: 0x001EC58C File Offset: 0x001EA78C
	public GClass2622 MaxPacketsQueueTimeBinMetricCollector { get; }

	// Token: 0x17001AC0 RID: 6848
	// (get) Token: 0x0600AED1 RID: 44753 RVA: 0x001EC594 File Offset: 0x001EA794
	public GClass2614 FixedUpdateBinMetricCollector { get; }

	// Token: 0x17001AC1 RID: 6849
	// (get) Token: 0x0600AED2 RID: 44754 RVA: 0x001EC59C File Offset: 0x001EA79C
	public GClass2616 FrameWithoutFixedUpdatesBinMetricCollector { get; }

	// Token: 0x17001AC2 RID: 6850
	// (get) Token: 0x0600AED3 RID: 44755 RVA: 0x001EC5A4 File Offset: 0x001EA7A4
	public GClass2624 ReceivedPacketsCountBinMetricCollector { get; }

	// Token: 0x17001AC3 RID: 6851
	// (get) Token: 0x0600AED4 RID: 44756 RVA: 0x001EC5AC File Offset: 0x001EA7AC
	public GClass2626 UnprocessedPacketsCountBinMetricCollector { get; }

	// Token: 0x0600AED5 RID: 44757 RVA: 0x0050D880 File Offset: 0x0050BA80
	public ClientMetricsClass(GClass2632 metricsConfig) : base(null)
	{
		base.FrameBinMetricCollector = new GClass2615(metricsConfig.Keys);
		base.method_0(base.FrameBinMetricCollector);
		this.RenderBinMetricCollector = new GClass2625(metricsConfig.RenderBins);
		base.method_0(this.RenderBinMetricCollector);
		this.GameUpdateBinMetricCollector = new GClass2617(metricsConfig.GameUpdateBins);
		base.method_0(this.GameUpdateBinMetricCollector);
		base.MemoryMetricCollector = new GClass2627(metricsConfig.MemoryMeasureInterval, 30f);
		base.method_0(base.MemoryMetricCollector);
		this.MaxRttBinMetricCollector = new GClass2623(metricsConfig.MaxRtt);
		base.method_0(this.MaxRttBinMetricCollector);
		this.MaxLossBinMetricCollector = new GClass2620(metricsConfig.MaxLoss);
		base.method_0(this.MaxLossBinMetricCollector);
		this.MaxClientServerTimeDiffBinMetricCollector = new GClass2618(metricsConfig.MaxClientServerTimeDiff);
		base.method_0(this.MaxClientServerTimeDiffBinMetricCollector);
		this.MaxClientServerTimeDiffByPlayerBinMetricCollector = new GClass2619(metricsConfig.MaxClientServerTimeDiffByPlayer);
		base.method_0(this.MaxClientServerTimeDiffByPlayerBinMetricCollector);
		this.MaxPacketsQueueCountBinMetricCollector = new GClass2621(metricsConfig.MaxPacketsQueueCount);
		base.method_0(this.MaxPacketsQueueCountBinMetricCollector);
		this.MaxPacketsQueueTimeBinMetricCollector = new GClass2622(metricsConfig.MaxPacketsQueueTime);
		base.method_0(this.MaxPacketsQueueTimeBinMetricCollector);
		this.FixedUpdateBinMetricCollector = new GClass2614(metricsConfig.FixedUpdate);
		base.method_0(this.FixedUpdateBinMetricCollector);
		this.FrameWithoutFixedUpdatesBinMetricCollector = new GClass2616(metricsConfig.FrameWithoutFixedUpdates);
		base.method_0(this.FrameWithoutFixedUpdatesBinMetricCollector);
		this.ReceivedPacketsCountBinMetricCollector = new GClass2624(metricsConfig.ReceivedPacketsCount);
		base.method_0(this.ReceivedPacketsCountBinMetricCollector);
		this.UnprocessedPacketsCountBinMetricCollector = new GClass2626(metricsConfig.UnprocessedPacketsCount);
		base.method_0(this.UnprocessedPacketsCountBinMetricCollector);
	}

	// Token: 0x04008D8C RID: 36236
	[CompilerGenerated]
	[NonSerialized]
	public GClass2625 Gclass2625_0;

	// Token: 0x04008D8D RID: 36237
	[CompilerGenerated]
	[NonSerialized]
	public GClass2617 Gclass2617_0;

	// Token: 0x04008D8E RID: 36238
	[CompilerGenerated]
	[NonSerialized]
	public GClass2623 Gclass2623_0;

	// Token: 0x04008D8F RID: 36239
	[CompilerGenerated]
	[NonSerialized]
	public GClass2620 Gclass2620_0;

	// Token: 0x04008D90 RID: 36240
	[CompilerGenerated]
	[NonSerialized]
	public GClass2618 Gclass2618_0;

	// Token: 0x04008D91 RID: 36241
	[CompilerGenerated]
	[NonSerialized]
	public GClass2619 Gclass2619_0;

	// Token: 0x04008D92 RID: 36242
	[CompilerGenerated]
	[NonSerialized]
	public GClass2621 Gclass2621_0;

	// Token: 0x04008D93 RID: 36243
	[CompilerGenerated]
	[NonSerialized]
	public GClass2622 Gclass2622_0;

	// Token: 0x04008D94 RID: 36244
	[CompilerGenerated]
	[NonSerialized]
	public GClass2614 Gclass2614_0;

	// Token: 0x04008D95 RID: 36245
	[CompilerGenerated]
	[NonSerialized]
	public GClass2616 Gclass2616_0;

	// Token: 0x04008D96 RID: 36246
	[CompilerGenerated]
	[NonSerialized]
	public GClass2624 Gclass2624_0;

	// Token: 0x04008D97 RID: 36247
	[CompilerGenerated]
	[NonSerialized]
	public GClass2626 Gclass2626_0;
}
