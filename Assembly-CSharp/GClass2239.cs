using System;
using EFT;

// Token: 0x020011B8 RID: 4536
public abstract class GClass2239 : GClass2234
{
	// Token: 0x170015AD RID: 5549
	// (get) Token: 0x06008E9B RID: 36507 RVA: 0x001D78EA File Offset: 0x001D5AEA
	public override bool CanSearch
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06008E9C RID: 36508 RVA: 0x001D78ED File Offset: 0x001D5AED
	public GClass2239(bool searchResult)
	{
		this.Bool_0 = searchResult;
	}

	// Token: 0x06008E9D RID: 36509 RVA: 0x001D78FC File Offset: 0x001D5AFC
	public override bool IsSearched(SearchableItemItemClass item)
	{
		return this.Bool_0;
	}

	// Token: 0x06008E9E RID: 36510 RVA: 0x001D7904 File Offset: 0x001D5B04
	public override bool ContainsUnknownItems(SearchableItemItemClass item)
	{
		return !this.Bool_0;
	}

	// Token: 0x06008E9F RID: 36511 RVA: 0x001D790F File Offset: 0x001D5B0F
	public override bool CanStartNewSearchOperation()
	{
		return false;
	}

	// Token: 0x06008EA0 RID: 36512 RVA: 0x001D7912 File Offset: 0x001D5B12
	public override void StopSearching(MongoID itemId)
	{
	}

	// Token: 0x06008EA1 RID: 36513 RVA: 0x001D7914 File Offset: 0x001D5B14
	public override void SearchContents(SearchableItemItemClass searchableItem)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0400766B RID: 30315
	[NonSerialized]
	public bool Bool_0;
}
