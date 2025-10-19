using System;
using EFT.InventoryLogic;

// Token: 0x02001A4F RID: 6735
public class GEventArgs7 : GEventArgs1, GInterface419
{
	// Token: 0x0600CDBA RID: 52666 RVA: 0x001FF726 File Offset: 0x001FD926
	public GEventArgs7(Item item, Item targetItem, int loadCount, float loadTime, CommandStatus status, IItemOwner owner) : base(item, status, owner, null)
	{
		this.TargetItem = targetItem;
		this.LoadTime = loadTime;
		this.LoadCount = loadCount;
	}

	// Token: 0x0400A031 RID: 41009
	public readonly Item TargetItem;

	// Token: 0x0400A032 RID: 41010
	public readonly float LoadTime;

	// Token: 0x0400A033 RID: 41011
	public readonly int LoadCount;
}
