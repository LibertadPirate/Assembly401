using System;
using EFT.InventoryLogic;

namespace EFT.ItemInHandSubsystem
{
	// Token: 0x0200167A RID: 5754
	public interface ILeftHandController
	{
		// Token: 0x17001CFA RID: 7418
		// (get) Token: 0x0600B678 RID: 46712
		bool IsUsing { get; }

		// Token: 0x17001CFB RID: 7419
		// (get) Token: 0x0600B679 RID: 46713
		bool InAction { get; }

		// Token: 0x0600B67A RID: 46714
		void ToggleHand(Item item);

		// Token: 0x0600B67B RID: 46715
		void RemoveItem(float speed = 1f);

		// Token: 0x0600B67C RID: 46716
		void Dispose();
	}
}
