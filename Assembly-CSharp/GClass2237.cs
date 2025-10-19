using System;
using EFT;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;

// Token: 0x020011BB RID: 4539
public class GClass2237 : GClass2235
{
	// Token: 0x06008EBF RID: 36543 RVA: 0x001D7A0F File Offset: 0x001D5C0F
	public GClass2237(Profile profile, ClientPlayer.Class2443 inventoryController) : base(profile, inventoryController)
	{
		this.Class2443_0 = inventoryController;
	}

	// Token: 0x06008EC0 RID: 36544 RVA: 0x001D7A20 File Offset: 0x001D5C20
	public override bool IsItemKnown(Item item, ItemAddress itemAddress = null)
	{
		return !(item is GClass3367);
	}

	// Token: 0x06008EC1 RID: 36545 RVA: 0x001D7A2E File Offset: 0x001D5C2E
	public override bool IsSearched(SearchableItemItemClass item)
	{
		return item.IsSearched;
	}

	// Token: 0x06008EC2 RID: 36546 RVA: 0x001D7A36 File Offset: 0x001D5C36
	public override void SetItemAsSearched<TItem>(TItem item)
	{
		item.SetItemInfo(null);
		base.SetItemAsSearched<TItem>(item);
	}

	// Token: 0x06008EC3 RID: 36547 RVA: 0x001D7A4B File Offset: 0x001D5C4B
	public override void SetItemAsKnown(Item item, bool raiseEvents)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06008EC4 RID: 36548 RVA: 0x001D7A52 File Offset: 0x001D5C52
	public override void StopSearchOperation(SearchContentOperation operation)
	{
		this.Class2443_0.method_42(operation);
	}

	// Token: 0x06008EC5 RID: 36549 RVA: 0x001D7A60 File Offset: 0x001D5C60
	public override EObserverItemState GetObserverItemState(Item item, ItemAddress address)
	{
		if (!(item is GClass3367))
		{
			return EObserverItemState.Known;
		}
		return EObserverItemState.Unknown;
	}

	// Token: 0x04007674 RID: 30324
	[NonSerialized]
	public ClientPlayer.Class2443 Class2443_0;
}
