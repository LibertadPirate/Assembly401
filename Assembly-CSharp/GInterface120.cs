using System;

// Token: 0x02000CC1 RID: 3265
public interface GInterface120<T>
{
	// Token: 0x06006530 RID: 25904
	T Interpolate(in TimeRangeInfoStruct startTimeInfo, in TimeRangeInfoStruct endTimeInfo, in T startValue, in T endValue, float relativeTime);
}
