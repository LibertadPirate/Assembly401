using System;
using JetBrains.Annotations;

// Token: 0x02000CC5 RID: 3269
public readonly struct GStruct130
{
	// Token: 0x06006538 RID: 25912 RVA: 0x001BBACA File Offset: 0x001B9CCA
	public GStruct130(int index, TimeRangeInfoStruct timeBound)
	{
		this.Index = index;
		this.TimeBound = timeBound;
	}

	// Token: 0x06006539 RID: 25913 RVA: 0x001BBADA File Offset: 0x001B9CDA
	[Pure]
	public bool Equals(GStruct130 other)
	{
		return this.Index == other.Index && this.TimeBound.Equals(other.TimeBound);
	}

	// Token: 0x0600653A RID: 25914 RVA: 0x001BBAFD File Offset: 0x001B9CFD
	public override bool Equals(object obj)
	{
		return obj != null && obj is GStruct130 && this.Equals((GStruct130)obj);
	}

	// Token: 0x0600653B RID: 25915 RVA: 0x001BBB1A File Offset: 0x001B9D1A
	public override int GetHashCode()
	{
		return this.Index * 397 ^ this.TimeBound.GetHashCode();
	}

	// Token: 0x0600653C RID: 25916 RVA: 0x001BBB3A File Offset: 0x001B9D3A
	public override string ToString()
	{
		return string.Format("Id:{1} ts:{0}, ", this.TimeBound, this.Index);
	}

	// Token: 0x0400594E RID: 22862
	public readonly TimeRangeInfoStruct TimeBound;

	// Token: 0x0400594F RID: 22863
	public readonly int Index;
}
