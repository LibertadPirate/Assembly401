using System;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001A49 RID: 6729
public class GEventArgs1 : EventArgs
{
	// Token: 0x0600CDB2 RID: 52658 RVA: 0x001FF693 File Offset: 0x001FD893
	public GEventArgs1(Item item, CommandStatus status, IItemOwner itemOwner, ItemAddress location = null)
	{
		this.Item = item;
		this.Location = location;
		this.Status = status;
		this.EventId = GEventArgs1.Int_0++;
		this.OwnerId = itemOwner.ID;
	}

	// Token: 0x0400A02A RID: 41002
	[NonSerialized]
	public static int Int_0;

	// Token: 0x0400A02B RID: 41003
	public readonly Item Item;

	// Token: 0x0400A02C RID: 41004
	[CanBeNull]
	public readonly ItemAddress Location;

	// Token: 0x0400A02D RID: 41005
	public readonly CommandStatus Status;

	// Token: 0x0400A02E RID: 41006
	public readonly int EventId;

	// Token: 0x0400A02F RID: 41007
	public readonly string OwnerId;
}
