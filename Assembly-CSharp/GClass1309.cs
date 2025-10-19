using System;
using UnityEngine;

// Token: 0x02000CBC RID: 3260
public class GClass1309 : GInterface120<Vector2>
{
	// Token: 0x0600650B RID: 25867 RVA: 0x001BB784 File Offset: 0x001B9984
	public Vector2 Interpolate(in TimeRangeInfoStruct startTimeInfo, in TimeRangeInfoStruct endTimeInfo, in Vector2 startValue, in Vector2 endValue, float relativeTime)
	{
		return new Vector2(Mathf.LerpAngle(startValue.x, endValue.x, relativeTime), Mathf.LerpAngle(startValue.y, endValue.y, relativeTime));
	}

	// Token: 0x0600650D RID: 25869 RVA: 0x001BB7BB File Offset: 0x001B99BB
	public Vector2 Interpolate_1(in TimeRangeInfoStruct startTimeInfo, in TimeRangeInfoStruct endTimeInfo, in Vector2 startValue, in Vector2 endValue, float relativeTime)
	{
		return this.Interpolate(startTimeInfo, endTimeInfo, startValue, endValue, relativeTime);
	}
}
