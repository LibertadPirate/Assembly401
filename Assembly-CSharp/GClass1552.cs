using System;
using EFT.InventoryLogic;

// Token: 0x02001918 RID: 6424
public class GClass1552 : InventoryError
{
	// Token: 0x0600C7B9 RID: 51129 RVA: 0x001FBA81 File Offset: 0x001F9C81
	public GClass1552(Item targetItem)
	{
		this.TargetItem = targetItem;
	}

	// Token: 0x0600C7BA RID: 51130 RVA: 0x001FBA90 File Offset: 0x001F9C90
	public override string ToString()
	{
		return string.Format("Cannot add to {0} since it's not examined", this.TargetItem);
	}

	// Token: 0x0600C7BB RID: 51131 RVA: 0x001FBAA2 File Offset: 0x001F9CA2
	public override string GetLocalizedDescription()
	{
		return "Inventory Errors/Not examined target install".Localized(null);
	}

	// Token: 0x04009C90 RID: 40080
	public readonly Item TargetItem;
}
