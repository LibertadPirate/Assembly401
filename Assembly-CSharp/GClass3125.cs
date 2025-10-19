using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020005CB RID: 1483
public class GClass3125 : Slot
{
	// Token: 0x06003085 RID: 12421 RVA: 0x00196CB8 File Offset: 0x00194EB8
	public GClass3125(Slot slot, CompoundItem parentItem) : base(slot, parentItem)
	{
	}

	// Token: 0x06003086 RID: 12422 RVA: 0x00196CC2 File Offset: 0x00194EC2
	public GClass3125(string id, ItemFilter[] filters, bool required, EParentMergeType mergeSlotWithChildren) : base(id, filters, required, mergeSlotWithChildren)
	{
	}

	// Token: 0x06003087 RID: 12423 RVA: 0x00333E48 File Offset: 0x00332048
	public override bool CanAcceptRaid(out InventoryError error)
	{
		error = null;
		if (!Singleton<AbstractGame>.Instantiated)
		{
			return true;
		}
		if (!Singleton<AbstractGame>.Instance.InRaid)
		{
			return true;
		}
		InventoryController inventoryController = this.ParentItem.Owner as InventoryController;
		if (inventoryController == null)
		{
			return true;
		}
		if (!inventoryController.IsItemEquipped(this.ParentItem))
		{
			return true;
		}
		error = new Slot.GClass1570();
		return false;
	}
}
