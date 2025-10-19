using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x02001DFE RID: 7678
public class GClass3751 : IComparer<Item>
{
	// Token: 0x0600EB63 RID: 60259 RVA: 0x005BE5D4 File Offset: 0x005BC7D4
	public int Compare(Item x, Item y)
	{
		if (x == null && y == null)
		{
			return 0;
		}
		if (y == null)
		{
			return this.Int_0;
		}
		if (x == null)
		{
			return -this.Int_0;
		}
		if (x.MarkedAsSpawnedInSession == y.MarkedAsSpawnedInSession)
		{
			return 0;
		}
		if (x.MarkedAsSpawnedInSession)
		{
			return this.Int_0;
		}
		if (y.MarkedAsSpawnedInSession)
		{
			return -this.Int_0;
		}
		return 0;
	}

	// Token: 0x0600EB64 RID: 60260 RVA: 0x002154B5 File Offset: 0x002136B5
	public GClass3751(int direction = 0)
	{
		this.Int_0 = ((direction < 0) ? -1 : 1);
	}

	// Token: 0x0400B335 RID: 45877
	[NonSerialized]
	public int Int_0;
}
