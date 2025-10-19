using System;
using EFT.InventoryLogic;

// Token: 0x02001A72 RID: 6770
public class GClass3379 : IItemComponent
{
	// Token: 0x17002314 RID: 8980
	// (get) Token: 0x0600CE3C RID: 52796 RVA: 0x001FFD61 File Offset: 0x001FDF61
	public virtual bool Serialized
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600CE3D RID: 52797 RVA: 0x001FFD64 File Offset: 0x001FDF64
	public GClass3379(Item item)
	{
		this.Item = item;
	}

	// Token: 0x0400A113 RID: 41235
	public readonly Item Item;
}
