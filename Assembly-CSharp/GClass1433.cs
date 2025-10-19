using System;
using EFT.InventoryLogic;

// Token: 0x02000D57 RID: 3415
public class GClass1433
{
	// Token: 0x0600690E RID: 26894 RVA: 0x001BDF7F File Offset: 0x001BC17F
	public GClass1433(string itemId, int count)
	{
		this.id = itemId;
		this.count = count;
	}

	// Token: 0x0600690F RID: 26895 RVA: 0x001BDF95 File Offset: 0x001BC195
	public GClass1433(Item item, int count)
	{
		this.id = item.Id;
		this.count = count;
	}

	// Token: 0x04005C9F RID: 23711
	public string id;

	// Token: 0x04005CA0 RID: 23712
	public int count;
}
