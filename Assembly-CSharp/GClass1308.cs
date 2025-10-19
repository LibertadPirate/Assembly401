using System;

// Token: 0x02000CBB RID: 3259
public class GClass1308<T> : GInterface120<!0>
{
	// Token: 0x06006508 RID: 25864 RVA: 0x001BB754 File Offset: 0x001B9954
	public GClass1308(GClass1308<T>.GDelegate43 linearInterpolationFunction)
	{
		this.Gdelegate43_0 = linearInterpolationFunction;
	}

	// Token: 0x06006509 RID: 25865 RVA: 0x001BB763 File Offset: 0x001B9963
	public T Interpolate(in TimeRangeInfoStruct startTimeInfo, in TimeRangeInfoStruct endTimeInfo, in T startValue, in T endValue, float relativeTime)
	{
		return this.Gdelegate43_0(startValue, endValue, relativeTime);
	}

	// Token: 0x0600650A RID: 25866 RVA: 0x001BB775 File Offset: 0x001B9975
	public T Interpolate_1(in TimeRangeInfoStruct startTimeInfo, in TimeRangeInfoStruct endTimeInfo, in T startValue, in T endValue, float relativeTime)
	{
		return this.Interpolate(startTimeInfo, endTimeInfo, startValue, endValue, relativeTime);
	}

	// Token: 0x0400593A RID: 22842
	[NonSerialized]
	public GClass1308<T>.GDelegate43 Gdelegate43_0;

	// Token: 0x02002761 RID: 10081
	// (Invoke) Token: 0x06011C2D RID: 72749
	public delegate T GDelegate43(in T startValue, in T endValue, float relativeTime);
}
