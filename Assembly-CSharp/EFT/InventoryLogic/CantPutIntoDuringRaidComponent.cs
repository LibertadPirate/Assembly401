using System;

namespace EFT.InventoryLogic
{
	// Token: 0x020018BC RID: 6332
	public class CantPutIntoDuringRaidComponent : GClass3379
	{
		// Token: 0x0600C608 RID: 50696 RVA: 0x001FACF6 File Offset: 0x001F8EF6
		public CantPutIntoDuringRaidComponent(Item item) : base(item)
		{
		}

		// Token: 0x0600C609 RID: 50697 RVA: 0x001FACFF File Offset: 0x001F8EFF
		public bool CanPutInto()
		{
			return !GClass2340.InRaid;
		}
	}
}
