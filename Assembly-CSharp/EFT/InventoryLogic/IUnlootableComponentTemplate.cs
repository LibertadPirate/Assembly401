using System;

namespace EFT.InventoryLogic
{
	// Token: 0x020018FF RID: 6399
	public interface IUnlootableComponentTemplate
	{
		// Token: 0x1700204F RID: 8271
		// (get) Token: 0x0600C72E RID: 50990
		string SlotName { get; }

		// Token: 0x17002050 RID: 8272
		// (get) Token: 0x0600C72F RID: 50991
		EPlayerSideMask Side { get; }
	}
}
