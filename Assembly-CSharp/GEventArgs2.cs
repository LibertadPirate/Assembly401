using System;
using EFT.InventoryLogic;

// Token: 0x02001A4A RID: 6730
public class GEventArgs2 : GEventArgs1, GInterface417, GInterface418, GInterface419
{
	// Token: 0x170022FA RID: 8954
	// (get) Token: 0x0600CDB3 RID: 52659 RVA: 0x001FF6D0 File Offset: 0x001FD8D0
	public ItemAddress To
	{
		get
		{
			return this.Location;
		}
	}

	// Token: 0x0600CDB4 RID: 52660 RVA: 0x001FF6D8 File Offset: 0x001FD8D8
	public GEventArgs2(Item item, ItemAddress to, CommandStatus status, IItemOwner owner) : base(item, status, owner, to)
	{
	}
}
