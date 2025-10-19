using System;
using Interpolation;
using UnityEngine;

// Token: 0x02000CB8 RID: 3256
public abstract class GClass1305
{
	// Token: 0x060064FD RID: 25853 RVA: 0x00420344 File Offset: 0x0041E544
	public static TValue DiscreteInterpolationFunction<TValue>(in TimeRangeInfoStruct startTimeInfo, in TimeRangeInfoStruct endTimeInfo, in TValue startValue, in TValue endValue, float relativeTime)
	{
		GClass1305.ERangeType discreteBounds = GClass1305.GetDiscreteBounds(startTimeInfo, endTimeInfo, relativeTime);
		if (discreteBounds == GClass1305.ERangeType.Start)
		{
			return startValue;
		}
		if (discreteBounds != GClass1305.ERangeType.End)
		{
			throw new ArgumentOutOfRangeException();
		}
		return endValue;
	}

	// Token: 0x060064FE RID: 25854 RVA: 0x001BB6A3 File Offset: 0x001B98A3
	public static GClass1305.ERangeType GetDiscreteBounds(in TimeRangeInfoStruct startTimeInfo, in TimeRangeInfoStruct endTimeInfo, float relativeTime)
	{
		if ((endTimeInfo.BoundType & EBoundType.GreaterOrEqual) > EBoundType.Unknown && relativeTime >= 1f - Mathf.Epsilon)
		{
			return GClass1305.ERangeType.End;
		}
		return GClass1305.ERangeType.Start;
	}

	// Token: 0x060064FF RID: 25855 RVA: 0x00420378 File Offset: 0x0041E578
	public static TValue ImpulseInterpolationFunction<TValue>(in TimeRangeInfoStruct startTimeInfo, in TimeRangeInfoStruct endTimeInfo, in TValue startValue, in TValue endValue, float relativeTime, TValue valueBetweenIndexes)
	{
		switch (GClass1305.GetImpulseBounds(startTimeInfo, endTimeInfo, relativeTime))
		{
		case GClass1305.ERangeType.Start:
			return startValue;
		case GClass1305.ERangeType.End:
			return endValue;
		case GClass1305.ERangeType.Between:
			return valueBetweenIndexes;
		default:
			return valueBetweenIndexes;
		}
	}

	// Token: 0x06006500 RID: 25856 RVA: 0x001BB6C2 File Offset: 0x001B98C2
	public static GClass1305.ERangeType GetImpulseBounds(in TimeRangeInfoStruct startTimeInfo, in TimeRangeInfoStruct endTimeInfo, float relativeTime)
	{
		if ((startTimeInfo.BoundType & EBoundType.Equals) > EBoundType.Unknown && relativeTime <= Mathf.Epsilon)
		{
			return GClass1305.ERangeType.Start;
		}
		if ((endTimeInfo.BoundType & EBoundType.Equals) > EBoundType.Unknown && relativeTime >= 1f - Mathf.Epsilon)
		{
			return GClass1305.ERangeType.End;
		}
		return GClass1305.ERangeType.Between;
	}

	// Token: 0x02002760 RID: 10080
	public enum ERangeType
	{
		// Token: 0x0400E47E RID: 58494
		Start,
		// Token: 0x0400E47F RID: 58495
		End,
		// Token: 0x0400E480 RID: 58496
		Between
	}
}
