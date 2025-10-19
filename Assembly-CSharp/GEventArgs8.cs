using System;
using EFT.InventoryLogic;

// Token: 0x02001A50 RID: 6736
public class GEventArgs8 : GEventArgs1, GInterface419
{
	// Token: 0x0600CDBB RID: 52667 RVA: 0x001FF74A File Offset: 0x001FD94A
	public GEventArgs8(Item item, Item targetItem, MagazineItemClass fromItem, int startCount, int unloadCount, float unloadTime, CommandStatus status, IItemOwner owner) : base(item, status, owner, null)
	{
		this.TargetItem = targetItem;
		this.FromItem = fromItem;
		this.UnloadTime = unloadTime;
		this.StartCount = startCount;
		this.UnloadCount = unloadCount;
	}

	// Token: 0x0400A034 RID: 41012
	public readonly Item TargetItem;

	// Token: 0x0400A035 RID: 41013
	public readonly MagazineItemClass FromItem;

	// Token: 0x0400A036 RID: 41014
	public readonly float UnloadTime;

	// Token: 0x0400A037 RID: 41015
	public readonly int UnloadCount;

	// Token: 0x0400A038 RID: 41016
	public readonly int StartCount;
}
