using System;

// Token: 0x020017F2 RID: 6130
public struct GStruct372
{
	// Token: 0x0600C1AB RID: 49579 RVA: 0x001F8703 File Offset: 0x001F6903
	public GStruct372(bool enableInventory, bool inventoryStatus)
	{
		this.EnableInventory = enableInventory;
		this.InventoryStatus = inventoryStatus;
	}

	// Token: 0x0600C1AC RID: 49580 RVA: 0x001F8713 File Offset: 0x001F6913
	public override string ToString()
	{
		return string.Format("EnableInventory: {0}, InventoryStatus: {1}", this.EnableInventory, this.InventoryStatus);
	}

	// Token: 0x0400995C RID: 39260
	public bool EnableInventory;

	// Token: 0x0400995D RID: 39261
	public bool InventoryStatus;
}
