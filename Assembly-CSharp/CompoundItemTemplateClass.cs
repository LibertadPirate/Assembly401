using System;
using EFT.InventoryLogic;

// Token: 0x0200197E RID: 6526
public class CompoundItemTemplateClass : ItemTemplate
{
	// Token: 0x04009D98 RID: 40344
	public StashGridClass[] Grids = new StashGridClass[0];

	// Token: 0x04009D99 RID: 40345
	public Slot[] Slots = new Slot[0];

	// Token: 0x04009D9A RID: 40346
	public bool CanPutIntoDuringTheRaid;

	// Token: 0x04009D9B RID: 40347
	public EquipmentSlot[] CantRemoveFromSlotsDuringRaid;

	// Token: 0x04009D9C RID: 40348
	public bool ForbidMissingVitalParts;

	// Token: 0x04009D9D RID: 40349
	public bool ForbidNonEmptyContainers;
}
