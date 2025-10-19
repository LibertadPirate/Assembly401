using System;
using System.Collections.Generic;

// Token: 0x02001889 RID: 6281
public class GClass3075<T> where T : GInterface119
{
	// Token: 0x17001F5C RID: 8028
	// (get) Token: 0x0600C496 RID: 50326 RVA: 0x001F9C4C File Offset: 0x001F7E4C
	public double BufferTime
	{
		get
		{
			return (double)this.Float_0 * this.Double_2;
		}
	}

	// Token: 0x17001F5D RID: 8029
	// (get) Token: 0x0600C497 RID: 50327 RVA: 0x001F9C5C File Offset: 0x001F7E5C
	public double BufferMax
	{
		get
		{
			return this.Double_2 * 2.0;
		}
	}

	// Token: 0x17001F5E RID: 8030
	// (get) Token: 0x0600C498 RID: 50328 RVA: 0x001F9C6E File Offset: 0x001F7E6E
	public double BufferTimeMultiplier
	{
		get
		{
			return this.Double_2;
		}
	}

	// Token: 0x0600C499 RID: 50329 RVA: 0x00549A7C File Offset: 0x00547C7C
	public GClass3075(int remoteFramerate, GClass3074.GStruct417 options)
	{
		this.SetRemoteFramerate(remoteFramerate);
		this.Gstruct417_0 = options;
		this.Gstruct124_1 = new GStruct124(remoteFramerate * this.Int_1);
		this.Gstruct124_0 = new GStruct124(remoteFramerate * this.Gstruct417_0.DeliveryTimeEmaDuration);
	}

	// Token: 0x0600C49A RID: 50330 RVA: 0x00549AF8 File Offset: 0x00547CF8
	public void SetRemoteFramerate(int framerate)
	{
		if (this.Int_0 == framerate)
		{
			return;
		}
		this.Int_0 = framerate;
		this.Float_0 = 1f / (float)framerate;
		this.Gstruct124_1.SetAlpha(this.Int_0 * this.Int_1);
		this.Gstruct124_0.SetAlpha(this.Int_0 * this.Int_1);
	}

	// Token: 0x0600C49B RID: 50331 RVA: 0x00549B54 File Offset: 0x00547D54
	public void Add(T message)
	{
		if ((double)this.snapshots.Count > this.BufferMax || this.Double_0 > message.remoteTime)
		{
			this.snapshots.Clear();
		}
		this.Double_2 = GClass1293.DynamicAdjustment((double)this.Float_0, this.Gstruct124_0.StandardDeviation, (double)this.Gstruct417_0.DynamicAdjustmentTolerance);
		GClass1293.InsertAndAdjust<T>(this.snapshots, message, ref this.Double_0, ref this.Double_1, this.Float_0, this.BufferTime, this.Gstruct417_0.CatchupSpeed, this.Gstruct417_0.SlowdownSpeed, ref this.Gstruct124_1, this.Gstruct417_0.CatchupNegativeThreshold, this.Gstruct417_0.CatchupPositiveThreshold, ref this.Gstruct124_0);
	}

	// Token: 0x0600C49C RID: 50332 RVA: 0x00549C1C File Offset: 0x00547E1C
	public T Interpolate(float deltaTime, Func<T, T, float, T> interpolateFunc)
	{
		if (this.snapshots.Count == 0)
		{
			return default(T);
		}
		T arg;
		T arg2;
		double num;
		GClass1293.Step<T>(this.snapshots, (double)deltaTime, ref this.Double_0, this.Double_1, out arg, out arg2, out num);
		return interpolateFunc(arg, arg2, (float)num);
	}

	// Token: 0x0600C49D RID: 50333 RVA: 0x00549C6C File Offset: 0x00547E6C
	public bool TryInterpolate(float deltaTime, Func<T, T, float, T> interpolateFunc, out T snapshot)
	{
		snapshot = default(T);
		if (this.snapshots.Count < 2)
		{
			return false;
		}
		T arg;
		T arg2;
		double num;
		GClass1293.Step<T>(this.snapshots, (double)deltaTime, ref this.Double_0, this.Double_1, out arg, out arg2, out num);
		snapshot = interpolateFunc(arg, arg2, (float)num);
		return true;
	}

	// Token: 0x0600C49E RID: 50334 RVA: 0x001F9C76 File Offset: 0x001F7E76
	public void Reset()
	{
		this.Double_0 = 0.0;
		this.snapshots = new SortedList<double, T>();
	}

	// Token: 0x04009B22 RID: 39714
	[NonSerialized]
	public GClass3074.GStruct417 Gstruct417_0;

	// Token: 0x04009B23 RID: 39715
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009B24 RID: 39716
	[NonSerialized]
	public float Float_0;

	// Token: 0x04009B25 RID: 39717
	[NonSerialized]
	public int Int_1 = 1;

	// Token: 0x04009B26 RID: 39718
	[NonSerialized]
	public GStruct124 Gstruct124_0;

	// Token: 0x04009B27 RID: 39719
	[NonSerialized]
	public GStruct124 Gstruct124_1;

	// Token: 0x04009B28 RID: 39720
	[NonSerialized]
	public double Double_0;

	// Token: 0x04009B29 RID: 39721
	[NonSerialized]
	public double Double_1 = 1.0;

	// Token: 0x04009B2A RID: 39722
	[NonSerialized]
	public double Double_2 = 2.0;

	// Token: 0x04009B2B RID: 39723
	public SortedList<double, T> snapshots = new SortedList<double, T>();
}
