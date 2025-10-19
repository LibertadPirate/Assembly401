using System;
using System.Collections.Generic;

// Token: 0x02000BC5 RID: 3013
public readonly ref struct GStruct109
{
	// Token: 0x06005DF5 RID: 24053 RVA: 0x001B6CB4 File Offset: 0x001B4EB4
	public GStruct109(IReadOnlyList<ushort> Indices, IReadOnlyList<int> Pixels)
	{
		this.Indices = Indices;
		this.Pixels = Pixels;
	}

	// Token: 0x0400533D RID: 21309
	public readonly IReadOnlyList<ushort> Indices;

	// Token: 0x0400533E RID: 21310
	public readonly IReadOnlyList<int> Pixels;

	// Token: 0x0400533F RID: 21311
	public static readonly IReadOnlyList<int> Empty;
}
