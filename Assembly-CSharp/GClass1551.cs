using System;
using EFT.InventoryLogic;

// Token: 0x02001917 RID: 6423
public class GClass1551 : InventoryError
{
	// Token: 0x0600C7B6 RID: 51126 RVA: 0x001FBA53 File Offset: 0x001F9C53
	public GClass1551(Item item)
	{
		this.Item = item;
	}

	// Token: 0x0600C7B7 RID: 51127 RVA: 0x001FBA62 File Offset: 0x001F9C62
	public override string ToString()
	{
		return string.Format("Cannot add {0} since it's not examined", this.Item);
	}

	// Token: 0x0600C7B8 RID: 51128 RVA: 0x001FBA74 File Offset: 0x001F9C74
	public override string GetLocalizedDescription()
	{
		return "Inventory Errors/Not examined install".Localized(null);
	}

	// Token: 0x04009C8F RID: 40079
	public readonly Item Item;
}
