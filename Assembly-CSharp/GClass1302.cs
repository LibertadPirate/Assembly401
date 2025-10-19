using System;
using Interpolation;
using UnityEngine;

// Token: 0x02000CBD RID: 3261
public abstract class GClass1302<T, U> : GClass1301<T, GClass1302<T, U>, U>
{
	// Token: 0x0600650E RID: 25870 RVA: 0x001BB7CA File Offset: 0x001B99CA
	public GClass1302(GInterface120<T> interpolationStrategy, int queueSize)
	{
		this.Gclass826_0 = new GClass826<GStruct131<T>>(queueSize);
		this.Ginterface120_0 = interpolationStrategy;
	}

	// Token: 0x0600650F RID: 25871 RVA: 0x001BB7E5 File Offset: 0x001B99E5
	public override int GetValuesCount()
	{
		return this.Gclass826_0.Size;
	}

	// Token: 0x06006510 RID: 25872 RVA: 0x001BB7F2 File Offset: 0x001B99F2
	public int GetReservedSize()
	{
		return this.Gclass826_0.ReservedSize;
	}

	// Token: 0x06006511 RID: 25873 RVA: 0x001BB7FF File Offset: 0x001B99FF
	public override float GetLeftTime(float currentTime)
	{
		if (this.GetValuesCount() == 0)
		{
			return 0f;
		}
		return this.Gclass826_0.PeekBack().TimeInfo.TimeStamp - currentTime;
	}

	// Token: 0x06006512 RID: 25874 RVA: 0x001BB826 File Offset: 0x001B9A26
	public GStruct131<T> PeekLastValue()
	{
		return this.Gclass826_0.PeekBack();
	}

	// Token: 0x06006513 RID: 25875 RVA: 0x004203B4 File Offset: 0x0041E5B4
	public void OverrideValue(int index, T value)
	{
		GStruct131<T> gstruct = this.Gclass826_0[index];
		this.Gclass826_0[index] = new GStruct131<T>(gstruct.TimeInfo, value);
	}

	// Token: 0x06006514 RID: 25876 RVA: 0x001BB833 File Offset: 0x001B9A33
	public override void RemoveValues(int count)
	{
		this.Gclass826_0.RemoveValues(count);
	}

	// Token: 0x06006515 RID: 25877 RVA: 0x004203E8 File Offset: 0x0041E5E8
	public override int Interpolate(GStruct130 start, GStruct130 end, GClass1304<GStruct127<T>> result)
	{
		float timeStamp = start.TimeBound.TimeStamp;
		float timeStamp2 = end.TimeBound.TimeStamp;
		GStruct131<T> gstruct = this.Gclass826_0[start.Index];
		if (timeStamp2 < gstruct.TimeInfo.TimeStamp)
		{
			Debug.LogErrorFormat("Wrong time interpolation, less than range, time {0}, minTIme {1}", new object[]
			{
				timeStamp2,
				gstruct.TimeInfo
			});
			result[0] = new GStruct127<T>
			{
				DeltaTime = 0f,
				Frame = gstruct.Value
			};
			return 1;
		}
		GStruct131<T> gstruct2 = this.Gclass826_0[end.Index];
		if (end.TimeBound.TimeStamp > timeStamp2)
		{
			Debug.LogErrorFormat("Wrong time interpolation, more than range, time {0}, maxTime {1}", new object[]
			{
				timeStamp2,
				gstruct2.TimeInfo
			});
			result[0] = new GStruct127<T>
			{
				DeltaTime = 0f,
				Frame = gstruct2.Value
			};
			return 1;
		}
		int num = end.Index - start.Index;
		for (int i = 0; i < num; i++)
		{
			GStruct131<T> gstruct3 = this.Gclass826_0[start.Index + i];
			GStruct131<T> gstruct4 = this.Gclass826_0[start.Index + i + 1];
			TimeRangeInfoStruct timeRangeInfoStruct = new TimeRangeInfoStruct(gstruct3.TimeInfo.TimeStamp, start.TimeBound.BoundType);
			TimeRangeInfoStruct timeRangeInfoStruct2 = new TimeRangeInfoStruct(gstruct4.TimeInfo.TimeStamp, end.TimeBound.BoundType);
			float num2 = (timeStamp2 - gstruct3.TimeInfo.TimeStamp) / (gstruct4.TimeInfo.TimeStamp - gstruct3.TimeInfo.TimeStamp);
			float deltaTime = Mathf.Min(timeStamp2, timeRangeInfoStruct2.TimeStamp) - Mathf.Max(timeStamp, timeRangeInfoStruct.TimeStamp);
			num2 = Mathf.Clamp(float.IsNaN(num2) ? 1f : num2, 0f, 1f);
			T frame = this.Ginterface120_0.Interpolate(timeRangeInfoStruct, timeRangeInfoStruct2, gstruct3.Value, gstruct4.Value, num2);
			result[i] = new GStruct127<T>
			{
				DeltaTime = deltaTime,
				Frame = frame
			};
		}
		return num;
	}

	// Token: 0x06006516 RID: 25878 RVA: 0x00420634 File Offset: 0x0041E834
	public override T InterpolateThroughRange(in GStruct130 start, in GStruct130 end)
	{
		ref TimeRangeInfoStruct timeBound = end.TimeBound;
		GStruct131<T> gstruct = this.Gclass826_0[start.Index];
		float timeStamp = timeBound.TimeStamp;
		TimeRangeInfoStruct timeInfo = gstruct.TimeInfo;
		float timeStamp2 = timeInfo.TimeStamp;
		if (timeStamp < timeStamp2)
		{
			Debug.LogErrorFormat("Wrong time interpolation, less than range, time {0}, minTIme {1}", new object[]
			{
				timeStamp,
				timeInfo
			});
			return gstruct.Value;
		}
		GStruct131<T> gstruct2 = this.Gclass826_0[end.Index];
		TimeRangeInfoStruct timeInfo2 = gstruct2.TimeInfo;
		float timeStamp3 = timeInfo2.TimeStamp;
		if (timeStamp > timeStamp3)
		{
			Debug.LogErrorFormat("Wrong time interpolation, more than range, time {0}, maxTime {1}", new object[]
			{
				timeStamp,
				timeInfo2
			});
			return gstruct2.Value;
		}
		TimeRangeInfoStruct timeRangeInfoStruct = new TimeRangeInfoStruct(timeStamp3, end.TimeBound.BoundType);
		TimeRangeInfoStruct timeRangeInfoStruct2 = new TimeRangeInfoStruct(timeStamp2, start.TimeBound.BoundType);
		float relativeTime = (timeStamp - timeStamp2) / (timeStamp3 - timeStamp2);
		return this.Ginterface120_0.Interpolate(timeRangeInfoStruct2, timeRangeInfoStruct, gstruct.Value, gstruct2.Value, relativeTime);
	}

	// Token: 0x06006517 RID: 25879 RVA: 0x00420740 File Offset: 0x0041E940
	public override void InternalAdd(float time, in T value)
	{
		if (this.Gclass826_0.Size + 1 > this.Gclass826_0.ReservedSize)
		{
			this.Gclass826_0.RemoveValues(1);
		}
		this.Gclass826_0.Enqueue(new GStruct131<T>(new TimeRangeInfoStruct(time, EBoundType.Equals), value));
	}

	// Token: 0x06006518 RID: 25880 RVA: 0x001BB841 File Offset: 0x001B9A41
	public override void Clear()
	{
		this.Gclass826_0.Clear();
	}

	// Token: 0x06006519 RID: 25881 RVA: 0x001BB84E File Offset: 0x001B9A4E
	public override GStruct131<T> GetTimeStampedValue(int index)
	{
		return this.Gclass826_0[index];
	}

	// Token: 0x0600651A RID: 25882 RVA: 0x001BB85C File Offset: 0x001B9A5C
	public override float GetTimeStamp(int index)
	{
		return this.GetTimeStampedValue(index).TimeInfo.TimeStamp;
	}

	// Token: 0x0600651B RID: 25883 RVA: 0x001BB86F File Offset: 0x001B9A6F
	public override void Dispose()
	{
		this.Gclass826_0.Dispose();
	}

	// Token: 0x0400593B RID: 22843
	[NonSerialized]
	public GInterface120<T> Ginterface120_0;

	// Token: 0x0400593C RID: 22844
	[NonSerialized]
	public GClass826<GStruct131<T>> Gclass826_0;
}
