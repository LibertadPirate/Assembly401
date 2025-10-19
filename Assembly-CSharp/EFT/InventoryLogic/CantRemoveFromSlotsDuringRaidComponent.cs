using System;

namespace EFT.InventoryLogic
{
	// Token: 0x020018BD RID: 6333
	public class CantRemoveFromSlotsDuringRaidComponent : GClass3379
	{
		// Token: 0x0600C60A RID: 50698 RVA: 0x001FAD09 File Offset: 0x001F8F09
		public CantRemoveFromSlotsDuringRaidComponent(Item item, CompoundItemTemplateClass template) : base(item)
		{
			this.CompoundItemTemplateClass = template;
		}

		// Token: 0x0600C60B RID: 50699 RVA: 0x0054E1B0 File Offset: 0x0054C3B0
		public bool CanRemoveFromSlotDuringRaid(string equipmentSlotId)
		{
			if (!GClass2340.InRaid)
			{
				return true;
			}
			for (int i = 0; i < this.CompoundItemTemplateClass.CantRemoveFromSlotsDuringRaid.Length; i++)
			{
				EquipmentSlot equipmentSlot = this.CompoundItemTemplateClass.CantRemoveFromSlotsDuringRaid[i];
				if (equipmentSlotId == equipmentSlot.ToString())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04009BF1 RID: 39921
		[NonSerialized]
		public CompoundItemTemplateClass CompoundItemTemplateClass;
	}
}
