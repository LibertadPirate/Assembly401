using System;
using EFT;
using EFT.Interactive;

// Token: 0x02001CAF RID: 7343
public class GClass3704 : GClass3703
{
	// Token: 0x0600E098 RID: 57496 RVA: 0x0020D6DA File Offset: 0x0020B8DA
	public override bool Met(Player player, ExfiltrationPoint point)
	{
		return player.InventoryController.Inventory.Equipment.GetSlot(this.RequiredSlot).ContainedItem == null;
	}
}
