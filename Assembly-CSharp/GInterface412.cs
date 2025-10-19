using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020019EE RID: 6638
public interface GInterface412
{
	// Token: 0x170021EA RID: 8682
	// (get) Token: 0x0600CB3D RID: 52029
	RecodableComponent RecodableComponent { get; }

	// Token: 0x0600CB3E RID: 52030
	bool IsEncoded();

	// Token: 0x0600CB3F RID: 52031
	bool IsInitializedHandler();

	// Token: 0x0600CB40 RID: 52032
	void InitializeHandler(Player player);

	// Token: 0x0600CB41 RID: 52033
	void OnAddRecodableItem(Player player);

	// Token: 0x0600CB42 RID: 52034
	void OnRemoveRecodableItem();
}
