using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02000450 RID: 1104
public class GClass527 : BotRandomPlanItemDropper
{
	// Token: 0x060023DC RID: 9180 RVA: 0x0018ED74 File Offset: 0x0018CF74
	public GClass527(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060023DD RID: 9181 RVA: 0x0018ED7D File Offset: 0x0018CF7D
	public override Item FindItemToDropToBot()
	{
		return this.method_1();
	}

	// Token: 0x060023DE RID: 9182 RVA: 0x00306C70 File Offset: 0x00304E70
	public Item method_1()
	{
		Player getPlayer = this.BotOwner_0.GetPlayer;
		EquipmentSlot[] secureSlots = BotMedecine.secureSlots;
		this.CacheItemsList.Clear();
		getPlayer.InventoryController.GetAcceptableItemsNonAlloc<Item>(secureSlots, this.CacheItemsList, null, null);
		foreach (Item item in this.CacheItemsList)
		{
			if (item is MedKitItemClass && item.TemplateId == "590c678286f77426c9660122")
			{
				return item;
			}
		}
		return null;
	}

	// Token: 0x04001962 RID: 6498
	[NonSerialized]
	public const string String_0 = "590c678286f77426c9660122";
}
