using System;
using EFT.InventoryLogic;

// Token: 0x02001924 RID: 6436
public class GClass1564 : InventoryError
{
	// Token: 0x0600C7DA RID: 51162 RVA: 0x001FBCD2 File Offset: 0x001F9ED2
	public override string ToString()
	{
		return "UI/Trader/TransferLocked";
	}

	// Token: 0x0600C7DB RID: 51163 RVA: 0x001FBCD9 File Offset: 0x001F9ED9
	public override string GetLocalizedDescription()
	{
		return this.ToString().Localized(null);
	}

	// Token: 0x04009CA0 RID: 40096
	public const string TRANSFER_LOCKED_KEY = "UI/Trader/TransferLocked";
}
