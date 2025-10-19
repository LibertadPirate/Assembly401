using System;
using EFT.InventoryLogic;

// Token: 0x0200191F RID: 6431
public class GClass1559 : InventoryError
{
	// Token: 0x0600C7CD RID: 51149 RVA: 0x001FBBE1 File Offset: 0x001F9DE1
	public GClass1559(Item item)
	{
		this.Item_0 = item;
	}

	// Token: 0x0600C7CE RID: 51150 RVA: 0x001FBBF0 File Offset: 0x001F9DF0
	public override string GetLocalizedDescription()
	{
		return string.Format("Failed to sort item in {0}".Localized(null), this.Item_0.ShortName.Localized(null));
	}

	// Token: 0x04009C99 RID: 40089
	[NonSerialized]
	public Item Item_0;
}
