using System;
using EFT.InventoryLogic;

// Token: 0x02001925 RID: 6437
public class GClass1565 : InventoryError
{
	// Token: 0x0600C7DD RID: 51165 RVA: 0x001FBCEF File Offset: 0x001F9EEF
	public GClass1565(ItemAddress address)
	{
		this.ItemAddress_0 = address;
	}

	// Token: 0x0600C7DE RID: 51166 RVA: 0x001FBCFE File Offset: 0x001F9EFE
	public override string ToString()
	{
		return string.Format("({0}) Cannot transfer to unknown address.\r\nAddress: {1}", base.GetType().Name, this.ItemAddress_0);
	}

	// Token: 0x0600C7DF RID: 51167 RVA: 0x001FBD1B File Offset: 0x001F9F1B
	public override string GetLocalizedDescription()
	{
		return "InventoryError/TransferToUnknownLocation".Localized(null);
	}

	// Token: 0x04009CA1 RID: 40097
	[NonSerialized]
	public const string String_0 = "InventoryError/TransferToUnknownLocation";

	// Token: 0x04009CA2 RID: 40098
	[NonSerialized]
	public ItemAddress ItemAddress_0;
}
