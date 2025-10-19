using System;
using EFT.InventoryLogic;

// Token: 0x02001919 RID: 6425
public class GClass1553 : InventoryError
{
	// Token: 0x0600C7BC RID: 51132 RVA: 0x001FBAAF File Offset: 0x001F9CAF
	public GClass1553(Item item, Item targetItem)
	{
		this.Item = item;
		this.TargetItem = targetItem;
	}

	// Token: 0x0600C7BD RID: 51133 RVA: 0x001FBAC5 File Offset: 0x001F9CC5
	public override string ToString()
	{
		return string.Format("Cannot add {0} because {1} is not applicable", this.Item, this.TargetItem);
	}

	// Token: 0x0600C7BE RID: 51134 RVA: 0x001FBADD File Offset: 0x001F9CDD
	public override string GetLocalizedDescription()
	{
		return "Inventory Errors/Item not applicable".Localized(null);
	}

	// Token: 0x04009C91 RID: 40081
	public readonly Item Item;

	// Token: 0x04009C92 RID: 40082
	public readonly Item TargetItem;
}
