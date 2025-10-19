using System;
using EFT.InventoryLogic;

// Token: 0x0200191D RID: 6429
public class GClass1557 : InventoryError
{
	// Token: 0x0600C7C8 RID: 51144 RVA: 0x001FBB85 File Offset: 0x001F9D85
	public GClass1557(Item item, Item targetItem)
	{
		this.Item = item;
		this.TargetItem = targetItem;
	}

	// Token: 0x0600C7C9 RID: 51145 RVA: 0x001FBB9B File Offset: 0x001F9D9B
	public override string ToString()
	{
		return string.Format("Cannot apply {0} to {1}", this.Item, this.TargetItem);
	}

	// Token: 0x0600C7CA RID: 51146 RVA: 0x001FBBB3 File Offset: 0x001F9DB3
	public override string GetLocalizedDescription()
	{
		return "Inventory Errors/Cannot apply item".Localized(null);
	}

	// Token: 0x04009C96 RID: 40086
	public readonly Item Item;

	// Token: 0x04009C97 RID: 40087
	public readonly Item TargetItem;
}
