using System;
using EFT.InventoryLogic;

// Token: 0x02001921 RID: 6433
public class GClass1561 : InventoryError
{
	// Token: 0x0600C7D1 RID: 51153 RVA: 0x001FBC5D File Offset: 0x001F9E5D
	public GClass1561(Item item, Item targetItem)
	{
		this.Item_0 = item;
		this.Item_1 = targetItem;
	}

	// Token: 0x0600C7D2 RID: 51154 RVA: 0x001FBC73 File Offset: 0x001F9E73
	public override string ToString()
	{
		return string.Format("Cannot apply {0} because {1} is currently being modified", this.Item_0, this.Item_1);
	}

	// Token: 0x0600C7D3 RID: 51155 RVA: 0x001FBC8B File Offset: 0x001F9E8B
	public override string GetLocalizedDescription()
	{
		return "Inventory/PlayerIsBusy".Localized(null);
	}

	// Token: 0x04009C9C RID: 40092
	[NonSerialized]
	public Item Item_0;

	// Token: 0x04009C9D RID: 40093
	[NonSerialized]
	public Item Item_1;
}
