using System;
using BitPacking;

// Token: 0x02000D21 RID: 3361
public struct GStruct136
{
	// Token: 0x060068AD RID: 26797 RVA: 0x001BDAE6 File Offset: 0x001BBCE6
	public GStruct136(float min, float max, float resolution, BitPackingTag tag)
	{
		this.Min = min;
		this.Max = max;
		this.Resolution = resolution;
		this.Tag = tag;
	}

	// Token: 0x04005BA8 RID: 23464
	public readonly float Min;

	// Token: 0x04005BA9 RID: 23465
	public readonly float Max;

	// Token: 0x04005BAA RID: 23466
	public readonly float Resolution;

	// Token: 0x04005BAB RID: 23467
	public readonly BitPackingTag Tag;
}
