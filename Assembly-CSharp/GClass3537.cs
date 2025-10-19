using System;
using System.Runtime.CompilerServices;
using EFT.HandBook;

// Token: 0x02001B46 RID: 6982
public class GClass3537<T> where T : BaseHandbookData
{
	// Token: 0x0600D3CD RID: 54221 RVA: 0x00204249 File Offset: 0x00202449
	public GClass3537(T[] categories, T[] items)
	{
		this.Categories = categories;
		this.Items = items;
	}

	// Token: 0x17002436 RID: 9270
	// (get) Token: 0x0600D3CE RID: 54222 RVA: 0x0020425F File Offset: 0x0020245F
	public T[] Categories { get; }

	// Token: 0x17002437 RID: 9271
	// (get) Token: 0x0600D3CF RID: 54223 RVA: 0x00204267 File Offset: 0x00202467
	public T[] Items { get; }

	// Token: 0x0400A389 RID: 41865
	[CompilerGenerated]
	[NonSerialized]
	public T[] Gparam_0;

	// Token: 0x0400A38A RID: 41866
	[CompilerGenerated]
	[NonSerialized]
	public T[] Gparam_1;
}
