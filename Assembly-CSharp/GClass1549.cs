using System;
using EFT.InventoryLogic;

// Token: 0x02001915 RID: 6421
public class GClass1549 : InventoryError
{
	// Token: 0x0600C7B0 RID: 51120 RVA: 0x001FBA0B File Offset: 0x001F9C0B
	public GClass1549(Item item)
	{
		this.Item = item;
	}

	// Token: 0x0600C7B1 RID: 51121 RVA: 0x001FBA1A File Offset: 0x001F9C1A
	public override string ToString()
	{
		return "No free room for that item";
	}

	// Token: 0x0600C7B2 RID: 51122 RVA: 0x001FBA21 File Offset: 0x001F9C21
	public override string GetLocalizedDescription()
	{
		return this.ToString().Localized(null);
	}

	// Token: 0x04009C8D RID: 40077
	public readonly Item Item;
}
