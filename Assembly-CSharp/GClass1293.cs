using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x02000CA5 RID: 3237
public abstract class GClass1293
{
	// Token: 0x06006473 RID: 25715 RVA: 0x001BAD82 File Offset: 0x001B8F82
	public static double Timescale(double drift, double catchupSpeed, double slowdownSpeed, double catchupNegativeThreshold, double catchupPositiveThreshold)
	{
		if (drift > catchupPositiveThreshold)
		{
			return 1.0 + catchupSpeed;
		}
		if (drift < catchupNegativeThreshold)
		{
			return 1.0 - slowdownSpeed;
		}
		return 1.0;
	}

	// Token: 0x06006474 RID: 25716 RVA: 0x001BADAE File Offset: 0x001B8FAE
	public static double DynamicAdjustment(double sendInterval, double jitterStandardDeviation, double dynamicAdjustmentTolerance)
	{
		return (sendInterval + jitterStandardDeviation) / sendInterval + dynamicAdjustmentTolerance;
	}

	// Token: 0x06006475 RID: 25717 RVA: 0x0041EFD0 File Offset: 0x0041D1D0
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool InsertIfNotExists<T>(SortedList<double, T> buffer, T snapshot) where T : GInterface119
	{
		int count = buffer.Count;
		buffer[snapshot.remoteTime] = snapshot;
		return buffer.Count > count;
	}

	// Token: 0x06006476 RID: 25718 RVA: 0x0041F004 File Offset: 0x0041D204
	public static void InsertAndAdjust<T>(SortedList<double, T> buffer, T snapshot, ref double localTimeline, ref double localTimescale, float sendInterval, double bufferTime, double catchupSpeed, double slowdownSpeed, ref GStruct124 driftEma, float catchupNegativeThreshold, float catchupPositiveThreshold, ref GStruct124 deliveryTimeEma) where T : GInterface119
	{
		if (buffer.Count == 0)
		{
			localTimeline = snapshot.remoteTime - bufferTime;
		}
		if (GClass1293.InsertIfNotExists<T>(buffer, snapshot))
		{
			if (buffer.Count >= 2)
			{
				T t = buffer.Values[buffer.Count - 2];
				double localTime = t.localTime;
				t = buffer.Values[buffer.Count - 1];
				double newValue = t.localTime - localTime;
				deliveryTimeEma.Add(newValue);
			}
			double newValue2 = snapshot.remoteTime - localTimeline;
			driftEma.Add(newValue2);
			double drift = driftEma.Value - bufferTime;
			double catchupNegativeThreshold2 = (double)(sendInterval * catchupNegativeThreshold);
			double catchupPositiveThreshold2 = (double)(sendInterval * catchupPositiveThreshold);
			localTimescale = GClass1293.Timescale(drift, catchupSpeed, slowdownSpeed, catchupNegativeThreshold2, catchupPositiveThreshold2);
		}
	}

	// Token: 0x06006477 RID: 25719 RVA: 0x0041F0D4 File Offset: 0x0041D2D4
	public static void Sample<T>(SortedList<double, T> buffer, double localTimeline, out int from, out int to, out double t) where T : GInterface119
	{
		from = -1;
		to = -1;
		t = 0.0;
		for (int i = 0; i < buffer.Count - 1; i++)
		{
			T t2 = buffer.Values[i];
			T t3 = buffer.Values[i + 1];
			if (localTimeline >= t2.remoteTime && localTimeline <= t3.remoteTime)
			{
				from = i;
				to = i + 1;
				t = GClass1299.InverseLerp(t2.remoteTime, t3.remoteTime, localTimeline);
				return;
			}
		}
		T t4 = buffer.Values[0];
		if (t4.remoteTime > localTimeline)
		{
			to = 0;
			from = 0;
			t = 0.0;
			return;
		}
		from = (to = buffer.Count - 1);
		t = 0.0;
	}

	// Token: 0x06006478 RID: 25720 RVA: 0x001BADB7 File Offset: 0x001B8FB7
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void StepTime(double deltaTime, ref double localTimeline, double localTimescale)
	{
		localTimeline += deltaTime * localTimescale;
	}

	// Token: 0x06006479 RID: 25721 RVA: 0x0041F1C0 File Offset: 0x0041D3C0
	public static void StepInterpolation<T>(SortedList<double, T> buffer, double localTimeline, out T fromSnapshot, out T toSnapshot, out double t) where T : GInterface119
	{
		int num;
		int index;
		GClass1293.Sample<T>(buffer, localTimeline, out num, out index, out t);
		fromSnapshot = buffer.Values[num];
		toSnapshot = buffer.Values[index];
		buffer.RemoveRange(num);
	}

	// Token: 0x0600647A RID: 25722 RVA: 0x001BADC1 File Offset: 0x001B8FC1
	public static void Step<T>(SortedList<double, T> buffer, double deltaTime, ref double localTimeline, double localTimescale, out T fromSnapshot, out T toSnapshot, out double t) where T : GInterface119
	{
		GClass1293.StepTime(deltaTime, ref localTimeline, localTimescale);
		GClass1293.StepInterpolation<T>(buffer, localTimeline, out fromSnapshot, out toSnapshot, out t);
	}
}
