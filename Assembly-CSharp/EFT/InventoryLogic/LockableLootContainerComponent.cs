using System;
using EFT.Interactive;

namespace EFT.InventoryLogic
{
	// Token: 0x020018DF RID: 6367
	public class LockableLootContainerComponent : GClass3379
	{
		// Token: 0x17001FFA RID: 8186
		// (get) Token: 0x0600C691 RID: 50833 RVA: 0x001FB11D File Offset: 0x001F931D
		public bool IsLocked
		{
			get
			{
				return this.LootableContainer_0.DoorState == EDoorState.Locked;
			}
		}

		// Token: 0x17001FFB RID: 8187
		// (get) Token: 0x0600C692 RID: 50834 RVA: 0x001FB12D File Offset: 0x001F932D
		public override bool Serialized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600C693 RID: 50835 RVA: 0x001FB130 File Offset: 0x001F9330
		public LockableLootContainerComponent(Item item, LootableContainer lootableContainer) : base(item)
		{
			this.LootableContainer_0 = lootableContainer;
		}

		// Token: 0x04009C32 RID: 39986
		[NonSerialized]
		public LootableContainer LootableContainer_0;
	}
}
