using System;

// Token: 0x02000CBA RID: 3258
public class GClass1307<T> : GInterface120<!0>
{
	// Token: 0x17000E2A RID: 3626
	// (get) Token: 0x06006504 RID: 25860 RVA: 0x001BB71A File Offset: 0x001B991A
	public T ValueBetweenImpulses
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x06006505 RID: 25861 RVA: 0x001BB722 File Offset: 0x001B9922
	public GClass1307(T valueBetweenImpulses)
	{
		this.Gparam_0 = valueBetweenImpulses;
	}

	// Token: 0x06006506 RID: 25862 RVA: 0x001BB731 File Offset: 0x001B9931
	public T Interpolate(in TimeRangeInfoStruct startTimeInfo, in TimeRangeInfoStruct endTimeInfo, in T startValue, in T endValue, float relativeTime)
	{
		return GClass1305.ImpulseInterpolationFunction<T>(startTimeInfo, endTimeInfo, startValue, endValue, relativeTime, this.Gparam_0);
	}

	// Token: 0x06006507 RID: 25863 RVA: 0x001BB745 File Offset: 0x001B9945
	public T Interpolate_1(in TimeRangeInfoStruct startTimeInfo, in TimeRangeInfoStruct endTimeInfo, in T startValue, in T endValue, float relativeTime)
	{
		return this.Interpolate(startTimeInfo, endTimeInfo, startValue, endValue, relativeTime);
	}

	// Token: 0x04005939 RID: 22841
	[NonSerialized]
	public T Gparam_0;
}
