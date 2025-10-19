using System;
using EFT.InventoryLogic;

// Token: 0x0200191A RID: 6426
public class GClass1554 : InventoryError
{
	// Token: 0x0600C7BF RID: 51135 RVA: 0x001FBAEA File Offset: 0x001F9CEA
	public GClass1554(Item item)
	{
		this.Item = item;
	}

	// Token: 0x0600C7C0 RID: 51136 RVA: 0x001FBAF9 File Offset: 0x001F9CF9
	public override string ToString()
	{
		return string.Format("Cannot mod {0} in raid", this.Item);
	}

	// Token: 0x0600C7C1 RID: 51137 RVA: 0x001FBB0B File Offset: 0x001F9D0B
	public override string GetLocalizedDescription()
	{
		return "Inventory Errors/Not moddable in raid".Localized(null);
	}

	// Token: 0x04009C93 RID: 40083
	public readonly Item Item;
}
