using System;

namespace EFT.InventoryLogic
{
	// Token: 0x0200193E RID: 6462
	[Serializable]
	public class AmmoBoxTemplate : ItemTemplate
	{
		// Token: 0x04009D58 RID: 40280
		public int magAnimationIndex;

		// Token: 0x04009D59 RID: 40281
		public StackSlot[] StackSlots = new StackSlot[0];
	}
}
