using System;
using JetBrains.Annotations;

// Token: 0x020005D0 RID: 1488
[Serializable]
public class LocationInGrid
{
	// Token: 0x060030A2 RID: 12450 RVA: 0x00196EC5 File Offset: 0x001950C5
	public LocationInGrid()
	{
	}

	// Token: 0x060030A3 RID: 12451 RVA: 0x00196ECD File Offset: 0x001950CD
	public LocationInGrid(int x, int y, ItemRotation r)
	{
		this.x = x;
		this.y = y;
		this.r = r;
	}

	// Token: 0x060030A4 RID: 12452 RVA: 0x00196EEA File Offset: 0x001950EA
	public LocationInGrid Clone()
	{
		return new LocationInGrid(this.x, this.y, this.r);
	}

	// Token: 0x060030A5 RID: 12453 RVA: 0x00196F03 File Offset: 0x00195103
	public static bool operator ==([CanBeNull] LocationInGrid from, [CanBeNull] LocationInGrid to)
	{
		return from == to || (from != null && to != null && (from.x == to.x && from.y == to.y) && from.r == to.r);
	}

	// Token: 0x060030A6 RID: 12454 RVA: 0x00196F3F File Offset: 0x0019513F
	public static bool operator !=(LocationInGrid from, LocationInGrid to)
	{
		return !(from == to);
	}

	// Token: 0x060030A7 RID: 12455 RVA: 0x00196F4B File Offset: 0x0019514B
	public bool method_0([CanBeNull] LocationInGrid other)
	{
		return other != null && this.x == other.x && this.y == other.y && this.r == other.r;
	}

	// Token: 0x060030A8 RID: 12456 RVA: 0x00196F7C File Offset: 0x0019517C
	public override bool Equals([CanBeNull] object obj)
	{
		return obj != null && (this == obj || (obj.GetType() == base.GetType() && this.method_0((LocationInGrid)obj)));
	}

	// Token: 0x060030A9 RID: 12457 RVA: 0x00196FAA File Offset: 0x001951AA
	public override int GetHashCode()
	{
		return (int)((this.x * 397 + this.y) * 397 + this.r);
	}

	// Token: 0x060030AA RID: 12458 RVA: 0x00334110 File Offset: 0x00332310
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"(x: ",
			this.x.ToString(),
			", y: ",
			this.y.ToString(),
			", r: ",
			this.r.ToString(),
			")"
		});
	}

	// Token: 0x0400265E RID: 9822
	public int x;

	// Token: 0x0400265F RID: 9823
	public int y;

	// Token: 0x04002660 RID: 9824
	public ItemRotation r;
}
