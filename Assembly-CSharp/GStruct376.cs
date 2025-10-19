using System;

// Token: 0x020017F6 RID: 6134
public struct GStruct376
{
	// Token: 0x0600C1B0 RID: 49584 RVA: 0x001F8735 File Offset: 0x001F6935
	public GStruct376(bool hideWeapon, bool fastDrop, string nextControllerItemId)
	{
		this.HideWeapon = hideWeapon;
		this.FastDrop = fastDrop;
		this.ItemId = nextControllerItemId;
	}

	// Token: 0x0600C1B1 RID: 49585 RVA: 0x001F874C File Offset: 0x001F694C
	public override string ToString()
	{
		return string.Format("HideWeapon: {0}, InventoryStatus: {1}, NextControllerItemId {2}", this.HideWeapon, this.FastDrop, this.ItemId);
	}

	// Token: 0x04009976 RID: 39286
	public bool HideWeapon;

	// Token: 0x04009977 RID: 39287
	public bool FastDrop;

	// Token: 0x04009978 RID: 39288
	public string ItemId;
}
