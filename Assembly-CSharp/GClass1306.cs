using System;

// Token: 0x02000CB9 RID: 3257
public class GClass1306<T> : GInterface120<T>
{
	// Token: 0x06006501 RID: 25857 RVA: 0x001BB6F5 File Offset: 0x001B98F5
	public T Interpolate(in TimeRangeInfoStruct startTimeInfo, in TimeRangeInfoStruct endTimeInfo, in T startValue, in T endValue, float relativeTime)
	{
		return GClass1305.DiscreteInterpolationFunction<T>(startTimeInfo, endTimeInfo, startValue, endValue, relativeTime);
	}

	// Token: 0x06006503 RID: 25859 RVA: 0x001BB70B File Offset: 0x001B990B
	public T Interpolate_1(in TimeRangeInfoStruct startTimeInfo, in TimeRangeInfoStruct endTimeInfo, in T startValue, in T endValue, float relativeTime)
	{
		return this.Interpolate(startTimeInfo, endTimeInfo, startValue, endValue, relativeTime);
	}
}
