using System;
using EFT.InventoryLogic;

// Token: 0x02001928 RID: 6440
public class GClass1568 : InventoryError
{
	// Token: 0x0600C7E6 RID: 51174 RVA: 0x001FBDB1 File Offset: 0x001F9FB1
	public GClass1568(Item item, ItemAddress address)
	{
		this.Item_0 = item;
		this.ItemAddress_0 = address;
	}

	// Token: 0x0600C7E7 RID: 51175 RVA: 0x001FBDC7 File Offset: 0x001F9FC7
	public override string ToString()
	{
		return string.Format("Item {0} has restrictions at address {1}", this.Item_0, this.ItemAddress_0);
	}

	// Token: 0x0600C7E8 RID: 51176 RVA: 0x001FBDDF File Offset: 0x001F9FDF
	public override string GetLocalizedDescription()
	{
		return "InventoryError/ItemHasRestrictions".Localized(null);
	}

	// Token: 0x04009CA8 RID: 40104
	[NonSerialized]
	public Item Item_0;

	// Token: 0x04009CA9 RID: 40105
	[NonSerialized]
	public ItemAddress ItemAddress_0;
}
