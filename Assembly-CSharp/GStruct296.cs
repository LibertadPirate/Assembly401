using System;

// Token: 0x020013DD RID: 5085
public struct GStruct296
{
	// Token: 0x1700183F RID: 6207
	// (get) Token: 0x0600A37C RID: 41852 RVA: 0x001E48E9 File Offset: 0x001E2AE9
	public bool Any
	{
		get
		{
			return this.Max > 0;
		}
	}

	// Token: 0x0600A37D RID: 41853 RVA: 0x004EC2B4 File Offset: 0x004EA4B4
	public GStruct296 Extend(GStruct296 other)
	{
		if (!this.Any)
		{
			return other;
		}
		if (!other.Any)
		{
			return this;
		}
		return new GStruct296
		{
			Min = this.Min + other.Min,
			Max = this.Max + other.Max
		};
	}

	// Token: 0x040084BE RID: 33982
	public int Min;

	// Token: 0x040084BF RID: 33983
	public int Max;
}
