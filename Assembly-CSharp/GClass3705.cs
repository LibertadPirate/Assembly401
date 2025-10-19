using System;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;

// Token: 0x02001CB1 RID: 7345
public class GClass3705 : GClass3703
{
	// Token: 0x0600E09D RID: 57501 RVA: 0x00597C3C File Offset: 0x00595E3C
	public override bool Met(Player player, ExfiltrationPoint point)
	{
		Item containedItem = player.InventoryController.Inventory.Equipment.GetSlot(this.RequiredSlot).ContainedItem;
		return containedItem == null || (containedItem.Width <= 4 && containedItem.Height <= 4);
	}
}
