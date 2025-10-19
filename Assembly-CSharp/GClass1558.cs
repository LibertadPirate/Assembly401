using System;
using EFT.InventoryLogic;

// Token: 0x0200191E RID: 6430
public class GClass1558 : InventoryError
{
	// Token: 0x0600C7CB RID: 51147 RVA: 0x001FBBC0 File Offset: 0x001F9DC0
	public GClass1558(Item item)
	{
		this.Item = item;
	}

	// Token: 0x0600C7CC RID: 51148 RVA: 0x001FBBCF File Offset: 0x001F9DCF
	public override string ToString()
	{
		return string.Format("{0} is not appropriate for sorting", this.Item);
	}

	// Token: 0x04009C98 RID: 40088
	public readonly Item Item;
}
