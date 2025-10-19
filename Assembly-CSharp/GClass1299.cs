using System;
using System.Runtime.CompilerServices;

// Token: 0x02000CB1 RID: 3249
public abstract class GClass1299
{
	// Token: 0x060064CC RID: 25804 RVA: 0x001BB3B1 File Offset: 0x001B95B1
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double Clamp01(double value)
	{
		if (value < 0.0)
		{
			return 0.0;
		}
		if (value <= 1.0)
		{
			return value;
		}
		return 1.0;
	}

	// Token: 0x060064CD RID: 25805 RVA: 0x001BB3E0 File Offset: 0x001B95E0
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double InverseLerp(double a, double b, double value)
	{
		if (a == b)
		{
			return 0.0;
		}
		return GClass1299.Clamp01((value - a) / (b - a));
	}

	// Token: 0x060064CE RID: 25806 RVA: 0x001BB3FC File Offset: 0x001B95FC
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double LerpUnclamped(double a, double b, double t)
	{
		return a + (b - a) * t;
	}
}
