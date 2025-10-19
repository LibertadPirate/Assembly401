using System;
using EFT.InventoryLogic;

// Token: 0x020011B7 RID: 4535
public class GClass2241 : GClass2239
{
	// Token: 0x06008E97 RID: 36503 RVA: 0x001D78C7 File Offset: 0x001D5AC7
	public GClass2241() : base(true)
	{
	}

	// Token: 0x06008E98 RID: 36504 RVA: 0x001D78D0 File Offset: 0x001D5AD0
	public override bool IsItemKnown(Item item, ItemAddress itemAddress = null)
	{
		return true;
	}

	// Token: 0x06008E99 RID: 36505 RVA: 0x001D78D3 File Offset: 0x001D5AD3
	public override bool IsSearched(SearchableItemItemClass item)
	{
		return !item.HideEntrails;
	}

	// Token: 0x0400766A RID: 30314
	public static readonly GClass2241 Instance = new GClass2241();
}
