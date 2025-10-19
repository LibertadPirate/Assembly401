using System;
using EFT.InventoryLogic;

// Token: 0x02001920 RID: 6432
public class GClass1560 : InventoryError
{
	// Token: 0x0600C7CF RID: 51151 RVA: 0x001FBC13 File Offset: 0x001F9E13
	public GClass1560(Item item, Item nonFilteredItem)
	{
		this.Item = item;
		this.NonFilteredItem = nonFilteredItem;
	}

	// Token: 0x0600C7D0 RID: 51152 RVA: 0x001FBC29 File Offset: 0x001F9E29
	public override string GetLocalizedDescription()
	{
		return string.Format("Failed to sort item in {0}. Remove item {1} from the container".Localized(null), this.Item.ShortName.Localized(null), this.NonFilteredItem.ShortName.Localized(null));
	}

	// Token: 0x04009C9A RID: 40090
	public readonly Item Item;

	// Token: 0x04009C9B RID: 40091
	public readonly Item NonFilteredItem;
}
