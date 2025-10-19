using System;
using Interpolation;
using JetBrains.Annotations;

// Token: 0x02000CC4 RID: 3268
public readonly struct TimeRangeInfoStruct
{
	// Token: 0x06006532 RID: 25906 RVA: 0x001BBA7B File Offset: 0x001B9C7B
	public TimeRangeInfoStruct(float timeStamp, EBoundType boundType)
	{
		this.TimeStamp = timeStamp;
		this.BoundType = boundType;
	}

	// Token: 0x06006533 RID: 25907 RVA: 0x00420954 File Offset: 0x0041EB54
	[Pure]
	public bool Equals(TimeRangeInfoStruct other)
	{
		return this.TimeStamp.Equals(other.TimeStamp) && this.BoundType == other.BoundType;
	}

	// Token: 0x06006534 RID: 25908 RVA: 0x001BBA8B File Offset: 0x001B9C8B
	public override bool Equals(object obj)
	{
		return obj != null && obj is TimeRangeInfoStruct && this.Equals((TimeRangeInfoStruct)obj);
	}

	// Token: 0x06006535 RID: 25909 RVA: 0x00420988 File Offset: 0x0041EB88
	public override int GetHashCode()
	{
		return this.TimeStamp.GetHashCode() * 397 ^ (int)this.BoundType;
	}

	// Token: 0x06006536 RID: 25910 RVA: 0x001BBAA8 File Offset: 0x001B9CA8
	public override string ToString()
	{
		return string.Format("T:[{1} {0:F7}]", this.TimeStamp, this.BoundType);
	}

	// Token: 0x06006537 RID: 25911 RVA: 0x004209B0 File Offset: 0x0041EBB0
	public static int Compare(TimeRangeInfoStruct lv, TimeRangeInfoStruct rv)
	{
		if (lv.TimeStamp < rv.TimeStamp)
		{
			return -1;
		}
		if (lv.TimeStamp > rv.TimeStamp)
		{
			return 1;
		}
		if (lv.BoundType == rv.BoundType)
		{
			return 0;
		}
		if (lv.BoundType < rv.BoundType)
		{
			return -1;
		}
		return 1;
	}

	// Token: 0x0400594C RID: 22860
	public readonly float TimeStamp;

	// Token: 0x0400594D RID: 22861
	public readonly EBoundType BoundType;
}
