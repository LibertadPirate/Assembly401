using System;
using EFT.InventoryLogic;

// Token: 0x02001A81 RID: 6785
public abstract class GClass3396
{
	// Token: 0x0600CFAD RID: 53165 RVA: 0x005687E0 File Offset: 0x005669E0
	public static bool CanSwap(Item item, Slot toSlot)
	{
		EFT.InventoryLogic.IContainer container = item.Parent.Container;
		Slot slot = container as Slot;
		if (slot != null)
		{
			return GClass3396.smethod_0(slot, toSlot);
		}
		StashGridClass stashGridClass = container as StashGridClass;
		if (stashGridClass == null)
		{
			throw new ArgumentOutOfRangeException();
		}
		return GClass3396.smethod_1(item, stashGridClass, toSlot);
	}

	// Token: 0x0600CFAE RID: 53166 RVA: 0x00568824 File Offset: 0x00566A24
	public static bool smethod_0(Slot fromSlot, Slot toSlot)
	{
		Item containedItem = fromSlot.ContainedItem;
		Item containedItem2 = toSlot.ContainedItem;
		return containedItem != containedItem2 && fromSlot.CanReplace(containedItem2) && toSlot.CanReplace(containedItem);
	}

	// Token: 0x0600CFAF RID: 53167 RVA: 0x00568858 File Offset: 0x00566A58
	public static bool smethod_1(Item item, StashGridClass fromGrid, Slot toSlot)
	{
		Item containedItem = toSlot.ContainedItem;
		return item != containedItem && toSlot.CanReplace(item) && fromGrid.CanReplace(item, containedItem);
	}
}
