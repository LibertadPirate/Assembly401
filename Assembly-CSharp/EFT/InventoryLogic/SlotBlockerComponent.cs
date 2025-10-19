using System;
using System.Collections.Generic;

namespace EFT.InventoryLogic
{
	// Token: 0x020018FA RID: 6394
	public class SlotBlockerComponent : GClass3379
	{
		// Token: 0x0600C711 RID: 50961 RVA: 0x0055006C File Offset: 0x0054E26C
		public SlotBlockerComponent(Item item, GInterface405 template) : base(item)
		{
			this.Template = template;
			List<string> list = new List<string>();
			if (template.BlocksEarpiece)
			{
				list.Add(EquipmentSlot.Earpiece.ToString());
			}
			if (template.BlocksEyewear)
			{
				list.Add(EquipmentSlot.Eyewear.ToString());
			}
			if (template.BlocksFaceCover)
			{
				list.Add(EquipmentSlot.FaceCover.ToString());
			}
			if (template.BlocksHeadwear)
			{
				list.Add(EquipmentSlot.Headwear.ToString());
			}
			if (template.BlocksArmorVest)
			{
				list.Add(EquipmentSlot.ArmorVest.ToString());
			}
			this.ConflictingSlotNames = list.ToArray();
		}

		// Token: 0x04009C65 RID: 40037
		public readonly GInterface405 Template;

		// Token: 0x04009C66 RID: 40038
		public readonly string[] ConflictingSlotNames;
	}
}
