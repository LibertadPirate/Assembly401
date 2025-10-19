using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200158D RID: 5517
public abstract class MetricsCollectorAbstractClass : GInterface274
{
	// Token: 0x0600AEB4 RID: 44724 RVA: 0x001EC46F File Offset: 0x001EA66F
	public MetricsCollectorAbstractClass(ICurrentRaidNumber raidCounter)
	{
		this.ICurrentRaidNumber = raidCounter;
		this.Stopped = true;
	}

	// Token: 0x0600AEB5 RID: 44725 RVA: 0x0050D674 File Offset: 0x0050B874
	public void method_0(GInterface274 metricsCollector)
	{
		this.List_0.Add(metricsCollector);
		GClass2613 gclass = metricsCollector as GClass2613;
		if (gclass != null)
		{
			this.List_1.Add(gclass);
		}
	}

	// Token: 0x17001AB2 RID: 6834
	// (get) Token: 0x0600AEB6 RID: 44726 RVA: 0x001EC49B File Offset: 0x001EA69B
	// (set) Token: 0x0600AEB7 RID: 44727 RVA: 0x001EC4A3 File Offset: 0x001EA6A3
	public GClass2615 FrameBinMetricCollector { get; set; }

	// Token: 0x17001AB3 RID: 6835
	// (get) Token: 0x0600AEB8 RID: 44728 RVA: 0x001EC4AC File Offset: 0x001EA6AC
	// (set) Token: 0x0600AEB9 RID: 44729 RVA: 0x001EC4B4 File Offset: 0x001EA6B4
	public GClass2627 MemoryMetricCollector { get; set; }

	// Token: 0x17001AB4 RID: 6836
	// (get) Token: 0x0600AEBA RID: 44730 RVA: 0x001EC4BD File Offset: 0x001EA6BD
	// (set) Token: 0x0600AEBB RID: 44731 RVA: 0x001EC4C5 File Offset: 0x001EA6C5
	public GClass2611 Metrics { get; set; }

	// Token: 0x17001AB5 RID: 6837
	// (get) Token: 0x0600AEBC RID: 44732 RVA: 0x001EC4CE File Offset: 0x001EA6CE
	// (set) Token: 0x0600AEBD RID: 44733 RVA: 0x001EC4D6 File Offset: 0x001EA6D6
	public bool Stopped { get; set; }

	// Token: 0x0600AEBE RID: 44734 RVA: 0x0050D6A4 File Offset: 0x0050B8A4
	public void Start()
	{
		if (!this.Stopped)
		{
			return;
		}
		this.Stopped = false;
		this.Metrics = null;
		this.Float_0 = Time.realtimeSinceStartup;
		foreach (GInterface274 ginterface in this.List_0)
		{
			ginterface.Start();
		}
	}

	// Token: 0x0600AEBF RID: 44735 RVA: 0x0050D718 File Offset: 0x0050B918
	public virtual void Stop()
	{
		if (this.Stopped)
		{
			return;
		}
		this.Float_1 = Time.realtimeSinceStartup - this.Float_0;
		this.Stopped = true;
		foreach (GInterface274 ginterface in this.List_0)
		{
			ginterface.Stop();
		}
		Dictionary<string, GClass2611.GClass2612[]> dictionary = new Dictionary<string, GClass2611.GClass2612[]>();
		foreach (GClass2613 gclass in this.List_1)
		{
			if (gclass.Timings != null)
			{
				dictionary[gclass.Name] = gclass.Timings;
			}
		}
		GClass2611 gclass2 = new GClass2611();
		gclass2.TimeSpan = this.Float_1;
		gclass2.Memory = this.MemoryMetricCollector.Memory;
		gclass2.Timings = this.FrameBinMetricCollector.Timings;
		gclass2.BinTimings = dictionary;
		ICurrentRaidNumber icurrentRaidNumber = this.ICurrentRaidNumber;
		gclass2.RaidNum = ((icurrentRaidNumber != null) ? icurrentRaidNumber.CurrentRaidNum : -1);
		this.Metrics = gclass2;
	}

	// Token: 0x0600AEC0 RID: 44736 RVA: 0x0050D840 File Offset: 0x0050BA40
	public void LateUpdate()
	{
		if (this.Stopped)
		{
			return;
		}
		for (int i = 0; i < this.List_0.Count; i++)
		{
			this.List_0[i].LateUpdate();
		}
	}

	// Token: 0x04008D72 RID: 36210
	[NonSerialized]
	public List<GInterface274> List_0 = new List<GInterface274>();

	// Token: 0x04008D73 RID: 36211
	[NonSerialized]
	public List<GClass2613> List_1 = new List<GClass2613>();

	// Token: 0x04008D74 RID: 36212
	[NonSerialized]
	public ICurrentRaidNumber ICurrentRaidNumber;

	// Token: 0x04008D75 RID: 36213
	[NonSerialized]
	public float Float_0;

	// Token: 0x04008D76 RID: 36214
	[NonSerialized]
	public float Float_1;

	// Token: 0x04008D77 RID: 36215
	[CompilerGenerated]
	[NonSerialized]
	public GClass2615 Gclass2615_0;

	// Token: 0x04008D78 RID: 36216
	[CompilerGenerated]
	[NonSerialized]
	public GClass2627 Gclass2627_0;

	// Token: 0x04008D79 RID: 36217
	[CompilerGenerated]
	[NonSerialized]
	public GClass2611 Gclass2611_0;

	// Token: 0x04008D7A RID: 36218
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
