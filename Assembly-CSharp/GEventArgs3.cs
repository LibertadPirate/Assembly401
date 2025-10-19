using System;
using EFT.InventoryLogic;

// Token: 0x02001A4B RID: 6731
public class GEventArgs3 : GEventArgs1, GInterface417, GInterface418, GInterface419
{
	// Token: 0x170022FB RID: 8955
	// (get) Token: 0x0600CDB5 RID: 52661 RVA: 0x001FF6E5 File Offset: 0x001FD8E5
	public ItemAddress From
	{
		get
		{
			return this.Location;
		}
	}

	// Token: 0x0600CDB6 RID: 52662 RVA: 0x001FF6ED File Offset: 0x001FD8ED
	public GEventArgs3(Item item, ItemAddress from, CommandStatus status, IItemOwner owner) : base(item, status, owner, from)
	{
	}
}
