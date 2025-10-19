using System;
using EFT;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001449 RID: 5193
public interface GInterface258 : GInterface489, IDisposable
{
	// Token: 0x0600A68B RID: 42635
	void Show(ItemUiContext itemUiContext, InventoryController inventoryController, Requirement requirement, EAreaType areaType, bool ignoreFulfillment);
}
