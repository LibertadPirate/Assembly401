using System;
using EFT;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;

// Token: 0x020011BC RID: 4540
public class AISearchControllerClass : GClass2235
{
	// Token: 0x170015B1 RID: 5553
	// (get) Token: 0x06008EC6 RID: 36550 RVA: 0x001D7A6D File Offset: 0x001D5C6D
	public override bool CanSearch
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06008EC7 RID: 36551 RVA: 0x001D7A70 File Offset: 0x001D5C70
	public AISearchControllerClass() : base(null, null)
	{
	}

	// Token: 0x06008EC8 RID: 36552 RVA: 0x001D7A7A File Offset: 0x001D5C7A
	public override bool CanStartNewSearchOperation()
	{
		return false;
	}

	// Token: 0x06008EC9 RID: 36553 RVA: 0x001D7A7D File Offset: 0x001D5C7D
	public override bool IsSearched(SearchableItemItemClass item)
	{
		return true;
	}

	// Token: 0x06008ECA RID: 36554 RVA: 0x001D7A80 File Offset: 0x001D5C80
	public override bool IsItemKnown(Item item, ItemAddress itemAddress = null)
	{
		return true;
	}

	// Token: 0x06008ECB RID: 36555 RVA: 0x001D7A83 File Offset: 0x001D5C83
	public override bool ContainsUnknownItems(SearchableItemItemClass item)
	{
		return false;
	}

	// Token: 0x06008ECC RID: 36556 RVA: 0x001D7A86 File Offset: 0x001D5C86
	public override EObserverItemState GetObserverItemState(Item item, ItemAddress address)
	{
		return EObserverItemState.Known;
	}

	// Token: 0x06008ECD RID: 36557 RVA: 0x001D7A89 File Offset: 0x001D5C89
	public override bool TryFindChangedContainer(ItemAddress address, out GClass1802 changedContainer)
	{
		changedContainer = null;
		return false;
	}

	// Token: 0x06008ECE RID: 36558 RVA: 0x001D7A8F File Offset: 0x001D5C8F
	public override void SearchContents(SearchableItemItemClass searchableItem)
	{
	}

	// Token: 0x06008ECF RID: 36559 RVA: 0x001D7A91 File Offset: 0x001D5C91
	public override void StopSearching(MongoID itemId)
	{
	}

	// Token: 0x06008ED0 RID: 36560 RVA: 0x001D7A93 File Offset: 0x001D5C93
	public override void SetItemAsSearched<TItem>(TItem item)
	{
	}

	// Token: 0x06008ED1 RID: 36561 RVA: 0x001D7A95 File Offset: 0x001D5C95
	public override void SetItemAsKnown(Item item, bool raiseEvents)
	{
	}

	// Token: 0x06008ED2 RID: 36562 RVA: 0x001D7A97 File Offset: 0x001D5C97
	public override void StopSearchOperation(SearchContentOperation operation)
	{
	}
}
