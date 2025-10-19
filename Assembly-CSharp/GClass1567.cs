using System;
using EFT.InventoryLogic;

// Token: 0x02001927 RID: 6439
public class GClass1567 : InventoryError
{
	// Token: 0x0600C7E3 RID: 51171 RVA: 0x001FBD73 File Offset: 0x001F9F73
	public GClass1567(Item item)
	{
		this.Item = item;
	}

	// Token: 0x0600C7E4 RID: 51172 RVA: 0x001FBD82 File Offset: 0x001F9F82
	public override string ToString()
	{
		return "Cannot interact with " + this.Item.ShortName.Localized(null) + " because it is currently being modified";
	}

	// Token: 0x0600C7E5 RID: 51173 RVA: 0x001FBDA4 File Offset: 0x001F9FA4
	public override string GetLocalizedDescription()
	{
		return "InventoryError/ItemIsBusy".Localized(null);
	}

	// Token: 0x04009CA6 RID: 40102
	public const string ITEM_BUSY = "InventoryError/ItemIsBusy";

	// Token: 0x04009CA7 RID: 40103
	public readonly Item Item;
}
