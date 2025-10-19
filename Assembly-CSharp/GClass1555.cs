using System;
using EFT.InventoryLogic;

// Token: 0x0200191B RID: 6427
public class GClass1555 : InventoryError
{
	// Token: 0x0600C7C2 RID: 51138 RVA: 0x001FBB18 File Offset: 0x001F9D18
	public GClass1555(Item item)
	{
		this.Item = item;
	}

	// Token: 0x0600C7C3 RID: 51139 RVA: 0x001FBB27 File Offset: 0x001F9D27
	public override string ToString()
	{
		return string.Format("Cannot mod {0} in raid without multitool", this.Item);
	}

	// Token: 0x0600C7C4 RID: 51140 RVA: 0x001FBB39 File Offset: 0x001F9D39
	public override string GetLocalizedDescription()
	{
		return "Inventory Errors/Not moddable without multitool".Localized(null);
	}

	// Token: 0x04009C94 RID: 40084
	public readonly Item Item;
}
