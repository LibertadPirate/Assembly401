using System;
using System.Runtime.CompilerServices;

// Token: 0x02000CA7 RID: 3239
public abstract class GClass1294
{
	// Token: 0x06006480 RID: 25728 RVA: 0x0041F208 File Offset: 0x0041D408
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool Elapsed(double time, double interval, ref double lastTime)
	{
		if (time >= lastTime + interval)
		{
			long num = (long)(time / interval);
			lastTime = (double)num * interval;
			return true;
		}
		return false;
	}
}
