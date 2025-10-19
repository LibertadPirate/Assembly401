using System;
using UnityEngine;

// Token: 0x02000877 RID: 2167
public class GClass961<T> where T : class
{
	// Token: 0x06004603 RID: 17923 RVA: 0x001A644C File Offset: 0x001A464C
	public GClass961(T node, Rect bounds)
	{
		this.Gparam_0 = node;
		this.Rect_0 = bounds;
	}

	// Token: 0x17000A97 RID: 2711
	// (get) Token: 0x06004604 RID: 17924 RVA: 0x001A6462 File Offset: 0x001A4662
	// (set) Token: 0x06004605 RID: 17925 RVA: 0x001A646A File Offset: 0x001A466A
	public T Node
	{
		get
		{
			return this.Gparam_0;
		}
		set
		{
			this.Gparam_0 = value;
		}
	}

	// Token: 0x17000A98 RID: 2712
	// (get) Token: 0x06004606 RID: 17926 RVA: 0x001A6473 File Offset: 0x001A4673
	public Rect Bounds
	{
		get
		{
			return this.Rect_0;
		}
	}

	// Token: 0x04003A7F RID: 14975
	[NonSerialized]
	public Rect Rect_0;

	// Token: 0x04003A80 RID: 14976
	[NonSerialized]
	public T Gparam_0;
}
