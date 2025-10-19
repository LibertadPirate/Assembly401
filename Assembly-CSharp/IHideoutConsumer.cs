using System;
using EFT.InventoryLogic;

// Token: 0x020013BD RID: 5053
public interface IHideoutConsumer
{
	// Token: 0x14000262 RID: 610
	// (add) Token: 0x0600A1D8 RID: 41432
	// (remove) Token: 0x0600A1D9 RID: 41433
	event Action<Item, int> OnConsumableItemChanged;

	// Token: 0x170017E2 RID: 6114
	// (get) Token: 0x0600A1DA RID: 41434
	BarterItemItemClass[] UsingItems { get; }

	// Token: 0x170017E3 RID: 6115
	// (get) Token: 0x0600A1DB RID: 41435
	GClass1838 Slots { get; }

	// Token: 0x170017E4 RID: 6116
	// (get) Token: 0x0600A1DC RID: 41436
	bool Changeable { get; }

	// Token: 0x170017E5 RID: 6117
	// (get) Token: 0x0600A1DD RID: 41437
	float Consumption { get; }

	// Token: 0x170017E6 RID: 6118
	// (get) Token: 0x0600A1DE RID: 41438
	float ConsumptionReduction { get; }

	// Token: 0x0600A1DF RID: 41439
	void InstallConsumableItems(BarterItemItemClass[] installedSupplies);
}
