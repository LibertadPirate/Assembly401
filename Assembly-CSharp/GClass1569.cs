using System;
using EFT.InventoryLogic;

// Token: 0x02001929 RID: 6441
public class GClass1569 : InventoryError
{
	// Token: 0x0600C7EA RID: 51178 RVA: 0x001FBDF4 File Offset: 0x001F9FF4
	public override string ToString()
	{
		return "Inventory is blocked";
	}

	// Token: 0x0600C7EB RID: 51179 RVA: 0x001FBDFB File Offset: 0x001F9FFB
	public override string GetLocalizedDescription()
	{
		return "InventoryError/InventoryBlocked".Localized(null);
	}
}
