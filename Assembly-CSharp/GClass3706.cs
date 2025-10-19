using System;
using System.Linq;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;

// Token: 0x02001CB2 RID: 7346
public class GClass3706 : GClass3703
{
	// Token: 0x0600E09F RID: 57503 RVA: 0x0020D71E File Offset: 0x0020B91E
	public override bool Met(Player player, ExfiltrationPoint point)
	{
		return player.Profile.Inventory.GetAllItemByTemplate(this.Id).Any<Item>();
	}
}
