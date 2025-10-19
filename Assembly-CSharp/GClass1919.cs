using System;
using System.Collections.Generic;

// Token: 0x0200103F RID: 4159
[GAttribute29]
public class GClass1919
{
	// Token: 0x06008075 RID: 32885 RVA: 0x001CD764 File Offset: 0x001CB964
	public GClass1919()
	{
	}

	// Token: 0x06008076 RID: 32886 RVA: 0x001CD76C File Offset: 0x001CB96C
	public GClass1919(byte gridNumber, List<GClass1918> containedItems)
	{
		this.GridNumber = gridNumber;
		this.ContainedItems = containedItems;
	}

	// Token: 0x04006C76 RID: 27766
	public byte GridNumber;

	// Token: 0x04006C77 RID: 27767
	public List<GClass1918> ContainedItems;
}
