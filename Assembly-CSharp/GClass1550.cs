using System;
using EFT.InventoryLogic;

// Token: 0x02001916 RID: 6422
public class GClass1550 : InventoryError
{
	// Token: 0x0600C7B3 RID: 51123 RVA: 0x001FBA2F File Offset: 0x001F9C2F
	public GClass1550(Item item)
	{
		this.Item = item;
	}

	// Token: 0x0600C7B4 RID: 51124 RVA: 0x001FBA3E File Offset: 0x001F9C3E
	public override string ToString()
	{
		return "InventoryError/NoPossibleActions";
	}

	// Token: 0x0600C7B5 RID: 51125 RVA: 0x001FBA45 File Offset: 0x001F9C45
	public override string GetLocalizedDescription()
	{
		return this.ToString().Localized(null);
	}

	// Token: 0x04009C8E RID: 40078
	public readonly Item Item;
}
