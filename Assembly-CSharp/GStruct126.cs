using System;
using System.Runtime.CompilerServices;

// Token: 0x02000CB4 RID: 3252
public struct GStruct126
{
	// Token: 0x060064D6 RID: 25814 RVA: 0x001BB447 File Offset: 0x001B9647
	public GStruct126(long x, long y, long z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	// Token: 0x060064D7 RID: 25815 RVA: 0x001BB45E File Offset: 0x001B965E
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static GStruct126 operator +(GStruct126 a, GStruct126 b)
	{
		return new GStruct126(a.x + b.x, a.y + b.y, a.z + b.z);
	}

	// Token: 0x060064D8 RID: 25816 RVA: 0x001BB48C File Offset: 0x001B968C
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static GStruct126 operator -(GStruct126 a, GStruct126 b)
	{
		return new GStruct126(a.x - b.x, a.y - b.y, a.z - b.z);
	}

	// Token: 0x060064D9 RID: 25817 RVA: 0x001BB4BA File Offset: 0x001B96BA
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static GStruct126 operator -(GStruct126 v)
	{
		return new GStruct126(-v.x, -v.y, -v.z);
	}

	// Token: 0x060064DA RID: 25818 RVA: 0x001BB4D6 File Offset: 0x001B96D6
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static GStruct126 operator *(GStruct126 a, long n)
	{
		return new GStruct126(a.x * n, a.y * n, a.z * n);
	}

	// Token: 0x060064DB RID: 25819 RVA: 0x001BB4F5 File Offset: 0x001B96F5
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static GStruct126 operator *(long n, GStruct126 a)
	{
		return new GStruct126(a.x * n, a.y * n, a.z * n);
	}

	// Token: 0x060064DC RID: 25820 RVA: 0x001BB514 File Offset: 0x001B9714
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GStruct126 a, GStruct126 b)
	{
		return a.x == b.x && a.y == b.y && a.z == b.z;
	}

	// Token: 0x060064DD RID: 25821 RVA: 0x001BB542 File Offset: 0x001B9742
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GStruct126 a, GStruct126 b)
	{
		return !(a == b);
	}

	// Token: 0x17000E26 RID: 3622
	public long this[int index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			switch (index)
			{
			case 0:
				return this.x;
			case 1:
				return this.y;
			case 2:
				return this.z;
			default:
				throw new IndexOutOfRangeException(string.Format("Vector3Long[{0}] out of range.", index));
			}
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		set
		{
			switch (index)
			{
			case 0:
				this.x = value;
				return;
			case 1:
				this.y = value;
				return;
			case 2:
				this.z = value;
				return;
			default:
				throw new IndexOutOfRangeException(string.Format("Vector3Long[{0}] out of range.", index));
			}
		}
	}

	// Token: 0x060064E0 RID: 25824 RVA: 0x001BB58C File Offset: 0x001B978C
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override string ToString()
	{
		return string.Format("({0} {1} {2})", this.x, this.y, this.z);
	}

	// Token: 0x060064E1 RID: 25825 RVA: 0x001BB5B9 File Offset: 0x001B97B9
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(GStruct126 other)
	{
		return this.x == other.x && this.y == other.y && this.z == other.z;
	}

	// Token: 0x060064E2 RID: 25826 RVA: 0x0041FF88 File Offset: 0x0041E188
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override bool Equals(object other)
	{
		if (other is GStruct126)
		{
			GStruct126 other2 = (GStruct126)other;
			return this.Equals(other2);
		}
		return false;
	}

	// Token: 0x060064E3 RID: 25827 RVA: 0x001BB5E7 File Offset: 0x001B97E7
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override int GetHashCode()
	{
		return HashCode.Combine<long, long, long>(this.x, this.y, this.z);
	}

	// Token: 0x0400592A RID: 22826
	public long x;

	// Token: 0x0400592B RID: 22827
	public long y;

	// Token: 0x0400592C RID: 22828
	public long z;

	// Token: 0x0400592D RID: 22829
	public static readonly GStruct126 zero = new GStruct126(0L, 0L, 0L);

	// Token: 0x0400592E RID: 22830
	public static readonly GStruct126 one = new GStruct126(1L, 1L, 1L);

	// Token: 0x0400592F RID: 22831
	public static readonly GStruct126 forward = new GStruct126(0L, 0L, 1L);

	// Token: 0x04005930 RID: 22832
	public static readonly GStruct126 back = new GStruct126(0L, 0L, -1L);

	// Token: 0x04005931 RID: 22833
	public static readonly GStruct126 left = new GStruct126(-1L, 0L, 0L);

	// Token: 0x04005932 RID: 22834
	public static readonly GStruct126 right = new GStruct126(1L, 0L, 0L);

	// Token: 0x04005933 RID: 22835
	public static readonly GStruct126 up = new GStruct126(0L, 1L, 0L);

	// Token: 0x04005934 RID: 22836
	public static readonly GStruct126 down = new GStruct126(0L, -1L, 0L);
}
