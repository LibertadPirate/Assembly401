using System;
using Interpolation;

// Token: 0x02000CBF RID: 3263
public abstract class GClass1310
{
	// Token: 0x0600651E RID: 25886 RVA: 0x001BB894 File Offset: 0x001B9A94
	public static bool IsValid(this TimeRangeInfoStruct timeBound)
	{
		return !timeBound.Equals(GClass1310.NOT_VALID_TIME_BOUND);
	}

	// Token: 0x0600651F RID: 25887 RVA: 0x001BB8A5 File Offset: 0x001B9AA5
	public static bool IsValid(this GStruct130 spanBound)
	{
		return !spanBound.Equals(GClass1310.NOT_VALID_BOUND);
	}

	// Token: 0x06006520 RID: 25888 RVA: 0x001BB8B6 File Offset: 0x001B9AB6
	public static bool IsValid<TValue, TInterpolator, TValueShortData>(this GStruct128<TValue, TInterpolator, TValueShortData> interpolatorSpan) where TInterpolator : GClass1301<TValue, TInterpolator, TValueShortData>
	{
		return interpolatorSpan.Start.IsValid() && interpolatorSpan.End.IsValid();
	}

	// Token: 0x0400593D RID: 22845
	public const int NOT_VALID_INT = -2147483648;

	// Token: 0x0400593E RID: 22846
	public const float NOT_VALID_FLOAT = float.NaN;

	// Token: 0x0400593F RID: 22847
	public static readonly TimeRangeInfoStruct NOT_VALID_TIME_BOUND = new TimeRangeInfoStruct(float.NaN, EBoundType.Unknown);

	// Token: 0x04005940 RID: 22848
	public static readonly GStruct130 NOT_VALID_BOUND = new GStruct130(int.MinValue, GClass1310.NOT_VALID_TIME_BOUND);
}
