using System;
using EFT.InventoryLogic;

// Token: 0x02001AD9 RID: 6873
public interface GInterface436
{
	// Token: 0x170023B5 RID: 9141
	// (get) Token: 0x0600D15F RID: 53599
	GClass2181 FavoriteItems { get; }

	// Token: 0x170023B6 RID: 9142
	// (get) Token: 0x0600D160 RID: 53600
	bool AddingToFavoriteAvailable { get; }

	// Token: 0x0600D161 RID: 53601
	bool ShouldSetFavoriteIcon(Item item, out bool isFavorite);
}
