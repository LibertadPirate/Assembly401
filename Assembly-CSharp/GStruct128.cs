using System;
using Interpolation;

// Token: 0x02000CC0 RID: 3264
public readonly struct GStruct128<T, U, V> where U : GClass1301<T, U, V>
{
	// Token: 0x06006522 RID: 25890 RVA: 0x001BB8F8 File Offset: 0x001B9AF8
	public GStruct128(GStruct130 start, GStruct130 end, GClass1301<T, U, V> interpolator)
	{
		this.Start = start;
		this.End = end;
		this.Gclass1301_0 = interpolator;
	}

	// Token: 0x06006523 RID: 25891 RVA: 0x001BB90F File Offset: 0x001B9B0F
	public int GetValuesCount()
	{
		return this.End.Index - this.Start.Index + 1;
	}

	// Token: 0x06006524 RID: 25892 RVA: 0x001BB92A File Offset: 0x001B9B2A
	public float GetDeltaTime()
	{
		return this.End.TimeBound.TimeStamp - this.Start.TimeBound.TimeStamp;
	}

	// Token: 0x06006525 RID: 25893 RVA: 0x00420790 File Offset: 0x0041E990
	public override string ToString()
	{
		float timeStamp = this.Gclass1301_0.GetTimeStamp(this.Start.Index);
		float timeStamp2 = this.Gclass1301_0.GetTimeStamp(this.End.Index);
		return string.Format("Index[{0}:{1}] [t:{2}:{3}][dt:{6:F7}] [fdiff:{4:F7}:{5:F7}] [ft:{7:F7}:{8:F7}]", new object[]
		{
			this.Start.Index,
			this.End.Index,
			this.Start.TimeBound,
			this.End.TimeBound,
			this.Start.TimeBound.TimeStamp - timeStamp,
			this.End.TimeBound.TimeStamp - timeStamp2,
			this.GetDeltaTime(),
			timeStamp,
			timeStamp2
		});
	}

	// Token: 0x06006526 RID: 25894 RVA: 0x001BB94D File Offset: 0x001B9B4D
	public bool Equals(GStruct128<T, U, V> other)
	{
		return this.Start.Equals(other.Start) && this.End.Equals(other.End) && object.Equals(this.Gclass1301_0, other.Gclass1301_0);
	}

	// Token: 0x06006527 RID: 25895 RVA: 0x001BB988 File Offset: 0x001B9B88
	public override bool Equals(object obj)
	{
		return obj != null && obj is GStruct128<T, U, V> && this.Equals((GStruct128<T, U, V>)obj);
	}

	// Token: 0x06006528 RID: 25896 RVA: 0x0042087C File Offset: 0x0041EA7C
	public override int GetHashCode()
	{
		return (this.Start.GetHashCode() * 397 ^ this.End.GetHashCode()) * 397 ^ ((this.Gclass1301_0 != null) ? this.Gclass1301_0.GetHashCode() : 0);
	}

	// Token: 0x06006529 RID: 25897 RVA: 0x001BB9A5 File Offset: 0x001B9BA5
	public float GetTimeStamp(int index)
	{
		return this.Gclass1301_0.GetTimeStamp(this.Start.Index + index);
	}

	// Token: 0x0600652A RID: 25898 RVA: 0x001BB9BF File Offset: 0x001B9BBF
	public V GetValuesShortData(int index)
	{
		return this.Gclass1301_0.GetValueShortData(this.Start.Index + index);
	}

	// Token: 0x0600652B RID: 25899 RVA: 0x001BB9D9 File Offset: 0x001B9BD9
	public GStruct128<T, U, V> GetSubSpan(in GStruct130 start, in GStruct130 end)
	{
		return new GStruct128<T, U, V>(start, end, this.Gclass1301_0);
	}

	// Token: 0x0600652C RID: 25900 RVA: 0x001BB9F2 File Offset: 0x001B9BF2
	public int Interpolate(GClass1304<GStruct127<T>> result)
	{
		return this.Gclass1301_0.Interpolate(this.Start, this.End, result);
	}

	// Token: 0x0600652D RID: 25901 RVA: 0x001BBA0C File Offset: 0x001B9C0C
	public T InterpolateThroughRange()
	{
		return this.Gclass1301_0.InterpolateThroughRange(this.Start, this.End);
	}

	// Token: 0x0600652E RID: 25902 RVA: 0x004208D0 File Offset: 0x0041EAD0
	public GStruct128<T, U, V> GetSubSpanFromHeadUntil(in GStruct130 headBound)
	{
		if (this.End.Index == headBound.Index && this.End.TimeBound.TimeStamp.Equals(headBound.TimeBound.TimeStamp) && (this.End.TimeBound.BoundType & headBound.TimeBound.BoundType) > EBoundType.Unknown)
		{
			return GStruct128<T, U, V>.NOT_INITIALIZED_SPAN;
		}
		return new GStruct128<T, U, V>(headBound, this.End, this.Gclass1301_0);
	}

	// Token: 0x04005941 RID: 22849
	public static readonly GStruct128<T, U, V> NOT_INITIALIZED_SPAN = new GStruct128<T, U, V>(GClass1310.NOT_VALID_BOUND, GClass1310.NOT_VALID_BOUND, null);

	// Token: 0x04005942 RID: 22850
	public readonly GStruct130 Start;

	// Token: 0x04005943 RID: 22851
	public readonly GStruct130 End;

	// Token: 0x04005944 RID: 22852
	[NonSerialized]
	public GClass1301<T, U, V> Gclass1301_0;
}
