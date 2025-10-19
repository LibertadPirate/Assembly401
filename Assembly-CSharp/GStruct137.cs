using System;
using BitPacking;

// Token: 0x02000D22 RID: 3362
public struct GStruct137
{
	// Token: 0x060068AE RID: 26798 RVA: 0x001BDB05 File Offset: 0x001BBD05
	public GStruct137(int min, int max, BitPackingTag tag)
	{
		this.Min = min;
		this.Max = max;
		this.Tag = tag;
	}

	// Token: 0x04005BAC RID: 23468
	public readonly int Min;

	// Token: 0x04005BAD RID: 23469
	public readonly int Max;

	// Token: 0x04005BAE RID: 23470
	public readonly BitPackingTag Tag;
}
