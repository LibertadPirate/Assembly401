using System;
using EFT.InventoryLogic;

// Token: 0x020013F5 RID: 5109
public interface GInterface255
{
	// Token: 0x14000279 RID: 633
	// (add) Token: 0x0600A454 RID: 42068
	// (remove) Token: 0x0600A455 RID: 42069
	event Action<Item, int> OnItemInSlotChanged;

	// Token: 0x17001876 RID: 6262
	// (get) Token: 0x0600A456 RID: 42070
	Item[] UsingItems { get; }

	// Token: 0x17001877 RID: 6263
	// (get) Token: 0x0600A457 RID: 42071
	bool Changeable { get; }

	// Token: 0x17001878 RID: 6264
	// (get) Token: 0x0600A458 RID: 42072
	GClass1838 Slots { get; }

	// Token: 0x0600A459 RID: 42073
	void InstallConsumableItems(Item[] installedSupplies);

	// Token: 0x0600A45A RID: 42074
	bool CanAcceptItem(Item item);
}
