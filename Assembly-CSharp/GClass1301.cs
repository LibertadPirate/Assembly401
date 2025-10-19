using System;
using Interpolation;

// Token: 0x02000CB5 RID: 3253
public abstract class GClass1301<T, U, V> : IDisposable where U : GClass1301<T, U, V>
{
	// Token: 0x060064E5 RID: 25829
	public abstract void Clear();

	// Token: 0x060064E6 RID: 25830 RVA: 0x001BB600 File Offset: 0x001B9800
	public void Add(float time, T value)
	{
		this.InternalAdd(time, value);
	}

	// Token: 0x060064E7 RID: 25831
	public abstract void InternalAdd(float time, in T value1);

	// Token: 0x060064E8 RID: 25832
	public abstract GStruct131<T> GetTimeStampedValue(int index);

	// Token: 0x060064E9 RID: 25833
	public abstract float GetTimeStamp(int index);

	// Token: 0x060064EA RID: 25834
	public abstract int Interpolate(GStruct130 start, GStruct130 end, GClass1304<GStruct127<T>> result);

	// Token: 0x060064EB RID: 25835
	public abstract T InterpolateThroughRange(in GStruct130 start, in GStruct130 end);

	// Token: 0x060064EC RID: 25836
	public abstract int GetValuesCount();

	// Token: 0x060064ED RID: 25837
	public abstract float GetLeftTime(float currentTime);

	// Token: 0x060064EE RID: 25838
	public abstract V GetValueShortData(int index);

	// Token: 0x060064EF RID: 25839
	public abstract void RemoveValues(int count);

	// Token: 0x060064F0 RID: 25840 RVA: 0x004200E8 File Offset: 0x0041E2E8
	public void RemoveDataUntil(in TimeRangeInfoStruct startRangeTime)
	{
		GStruct130 gstruct;
		GStruct130 gstruct2;
		this.method_0(startRangeTime, startRangeTime, out gstruct, out gstruct2);
		this.RemoveValues(gstruct.Index);
	}

	// Token: 0x060064F1 RID: 25841 RVA: 0x00420110 File Offset: 0x0041E310
	public bool GetInterpolatorSpan(in TimeRangeInfoStruct start, in TimeRangeInfoStruct end, out GStruct128<T, U, V> interpolatorSpan)
	{
		if (start.TimeStamp >= end.TimeStamp)
		{
			interpolatorSpan = GStruct128<T, U, V>.NOT_INITIALIZED_SPAN;
			return false;
		}
		GStruct130 start2;
		GStruct130 end2;
		bool flag = this.method_0(start, end, out start2, out end2);
		if (flag)
		{
			interpolatorSpan = new GStruct128<T, U, V>(start2, end2, this);
			return flag;
		}
		interpolatorSpan = GStruct128<T, U, V>.NOT_INITIALIZED_SPAN;
		return flag;
	}

	// Token: 0x060064F2 RID: 25842 RVA: 0x00420164 File Offset: 0x0041E364
	public bool method_0(in TimeRangeInfoStruct start, in TimeRangeInfoStruct end, out GStruct130 resultStartBound, out GStruct130 resultEndBound)
	{
		int valuesCount = this.GetValuesCount();
		float timeStamp = this.GetTimeStamp(0);
		float timeStamp2 = this.GetTimeStamp(valuesCount - 1);
		resultStartBound = GClass1310.NOT_VALID_BOUND;
		resultEndBound = GClass1310.NOT_VALID_BOUND;
		bool result = false;
		if (start.TimeStamp <= end.TimeStamp && timeStamp <= end.TimeStamp && end.TimeStamp <= timeStamp2 && timeStamp <= start.TimeStamp && start.TimeStamp <= timeStamp2)
		{
			bool flag = start.TimeStamp - timeStamp < timeStamp2 - end.TimeStamp;
			int num = flag ? 0 : (valuesCount - 1);
			int num2 = flag ? 1 : -1;
			num -= num2;
			TimeRangeInfoStruct leftSideValue = flag ? start : GClass1310.NOT_VALID_TIME_BOUND;
			TimeRangeInfoStruct rightSideValue = flag ? GClass1310.NOT_VALID_TIME_BOUND : end;
			this.method_1(num, num2, rightSideValue, leftSideValue, ref resultStartBound, ref resultEndBound, false);
			leftSideValue = (flag ? end : GClass1310.NOT_VALID_TIME_BOUND);
			rightSideValue = (flag ? GClass1310.NOT_VALID_TIME_BOUND : start);
			this.method_1(num, num2, rightSideValue, leftSideValue, ref resultEndBound, ref resultStartBound, true);
			result = true;
		}
		return result;
	}

	// Token: 0x060064F3 RID: 25843 RVA: 0x00420280 File Offset: 0x0041E480
	public void method_1(int index, int increment, TimeRangeInfoStruct rightSideValue, TimeRangeInfoStruct leftSideValue, ref GStruct130 resultStartIndex, ref GStruct130 resultEndIndex, bool incrementIndexInCaseOfLess)
	{
		int num = this.GetValuesCount() + 10;
		bool flag = false;
		while (!flag && --num > 0)
		{
			int num2 = index + increment;
			if (increment > 0)
			{
				rightSideValue = new TimeRangeInfoStruct(this.GetTimeStamp(num2), EBoundType.GreaterOrEqual);
			}
			else
			{
				leftSideValue = new TimeRangeInfoStruct(this.GetTimeStamp(num2), EBoundType.GreaterOrEqual);
			}
			flag = (leftSideValue.TimeStamp <= rightSideValue.TimeStamp);
			if (leftSideValue.TimeStamp > rightSideValue.TimeStamp)
			{
				index = num2;
			}
			else if (leftSideValue.TimeStamp < rightSideValue.TimeStamp)
			{
				if (incrementIndexInCaseOfLess)
				{
					index = num2;
				}
				flag = true;
			}
			else
			{
				index = num2;
				flag = true;
			}
		}
		if (increment > 0)
		{
			resultStartIndex = new GStruct130(index, leftSideValue);
			return;
		}
		resultEndIndex = new GStruct130(index, rightSideValue);
	}

	// Token: 0x060064F4 RID: 25844
	public abstract void Dispose();

	// Token: 0x17000E27 RID: 3623
	// (get) Token: 0x060064F5 RID: 25845 RVA: 0x001BB60B File Offset: 0x001B980B
	public bool IsEmpty
	{
		get
		{
			return this.GetValuesCount() < 2;
		}
	}

	// Token: 0x060064F6 RID: 25846 RVA: 0x001BB616 File Offset: 0x001B9816
	public GClass1301()
	{
	}
}
