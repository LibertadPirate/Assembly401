using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200158B RID: 5515
public class GClass2627 : GInterface274
{
	// Token: 0x0600AEAA RID: 44714 RVA: 0x0050D564 File Offset: 0x0050B764
	public GClass2627(float? memoryMeasureInterval = null, float minimalMemoryMeasureInterval = 30f)
	{
		this.Stopped = true;
		if (memoryMeasureInterval != null)
		{
			float? num = memoryMeasureInterval;
			if (num.GetValueOrDefault() < minimalMemoryMeasureInterval & num != null)
			{
				memoryMeasureInterval = new float?(minimalMemoryMeasureInterval);
			}
		}
		this.Nullable_0 = memoryMeasureInterval;
	}

	// Token: 0x17001AAE RID: 6830
	// (get) Token: 0x0600AEAB RID: 44715 RVA: 0x001EC416 File Offset: 0x001EA616
	// (set) Token: 0x0600AEAC RID: 44716 RVA: 0x001EC41E File Offset: 0x001EA61E
	public ulong[] Memory { get; set; }

	// Token: 0x17001AAF RID: 6831
	// (get) Token: 0x0600AEAD RID: 44717 RVA: 0x001EC427 File Offset: 0x001EA627
	// (set) Token: 0x0600AEAE RID: 44718 RVA: 0x001EC42F File Offset: 0x001EA62F
	public bool Stopped { get; set; }

	// Token: 0x0600AEAF RID: 44719 RVA: 0x0050D5B0 File Offset: 0x0050B7B0
	public void Start()
	{
		if (!this.Stopped)
		{
			return;
		}
		if (this.Nullable_0 != null)
		{
			this.Float_0 = 0f;
			this.List_0 = new List<ulong>(150);
		}
		this.Stopped = (this.Nullable_0 == null);
	}

	// Token: 0x0600AEB0 RID: 44720 RVA: 0x001EC438 File Offset: 0x001EA638
	public void Stop()
	{
		if (this.Stopped)
		{
			return;
		}
		if (this.Nullable_0 != null)
		{
			this.Memory = this.List_0.ToArray();
			this.List_0 = null;
		}
		this.Stopped = true;
	}

	// Token: 0x0600AEB1 RID: 44721 RVA: 0x0050D604 File Offset: 0x0050B804
	public void LateUpdate()
	{
		if (this.Stopped)
		{
			return;
		}
		if (this.Nullable_0 == null)
		{
			return;
		}
		float num = Time.realtimeSinceStartup - this.Float_0;
		float? nullable_ = this.Nullable_0;
		if (num < nullable_.GetValueOrDefault() & nullable_ != null)
		{
			return;
		}
		GClass827.GStruct50 counters = GClass827.GetCounters();
		this.List_0.Add(counters.WorkingSetSize);
		this.Float_0 = Time.realtimeSinceStartup;
	}

	// Token: 0x04008D6D RID: 36205
	[NonSerialized]
	public float? Nullable_0;

	// Token: 0x04008D6E RID: 36206
	[NonSerialized]
	public float Float_0;

	// Token: 0x04008D6F RID: 36207
	[NonSerialized]
	public List<ulong> List_0;

	// Token: 0x04008D70 RID: 36208
	[CompilerGenerated]
	[NonSerialized]
	public ulong[] Ulong_0;

	// Token: 0x04008D71 RID: 36209
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
