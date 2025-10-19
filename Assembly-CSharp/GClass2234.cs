using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x020011B2 RID: 4530
public abstract class GClass2234 : ISearchController
{
	// Token: 0x14000211 RID: 529
	// (add) Token: 0x06008E5D RID: 36445 RVA: 0x004A53E8 File Offset: 0x004A35E8
	// (remove) Token: 0x06008E5E RID: 36446 RVA: 0x004A5420 File Offset: 0x004A3620
	public event Action<Item> OnItemFound
	{
		[CompilerGenerated]
		add
		{
			Action<Item> action = this.action_0;
			Action<Item> action2;
			do
			{
				action2 = action;
				Action<Item> value2 = (Action<Item>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Item>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Item> action = this.action_0;
			Action<Item> action2;
			do
			{
				action2 = action;
				Action<Item> value2 = (Action<Item>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Item>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000212 RID: 530
	// (add) Token: 0x06008E5F RID: 36447 RVA: 0x004A5458 File Offset: 0x004A3658
	// (remove) Token: 0x06008E60 RID: 36448 RVA: 0x004A5490 File Offset: 0x004A3690
	public event Action<SearchableItemItemClass> OnItemSearched
	{
		[CompilerGenerated]
		add
		{
			Action<SearchableItemItemClass> action = this.action_1;
			Action<SearchableItemItemClass> action2;
			do
			{
				action2 = action;
				Action<SearchableItemItemClass> value2 = (Action<SearchableItemItemClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<SearchableItemItemClass>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<SearchableItemItemClass> action = this.action_1;
			Action<SearchableItemItemClass> action2;
			do
			{
				action2 = action;
				Action<SearchableItemItemClass> value2 = (Action<SearchableItemItemClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<SearchableItemItemClass>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000213 RID: 531
	// (add) Token: 0x06008E61 RID: 36449 RVA: 0x004A54C8 File Offset: 0x004A36C8
	// (remove) Token: 0x06008E62 RID: 36450 RVA: 0x004A5500 File Offset: 0x004A3700
	public event Action OnItemFullySearchedEvent
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170015A6 RID: 5542
	// (get) Token: 0x06008E63 RID: 36451
	public abstract bool CanSearch { get; }

	// Token: 0x06008E64 RID: 36452
	public abstract bool IsItemKnown(Item item, ItemAddress itemAddress = null);

	// Token: 0x06008E65 RID: 36453
	public abstract bool CanStartNewSearchOperation();

	// Token: 0x06008E66 RID: 36454
	public abstract void SearchContents(SearchableItemItemClass searchableItem);

	// Token: 0x06008E67 RID: 36455
	public abstract void StopSearching(MongoID itemId);

	// Token: 0x06008E68 RID: 36456
	public abstract bool IsSearched(SearchableItemItemClass item);

	// Token: 0x06008E69 RID: 36457
	public abstract bool ContainsUnknownItems(SearchableItemItemClass item);

	// Token: 0x06008E6A RID: 36458 RVA: 0x004A5538 File Offset: 0x004A3738
	public virtual EObserverItemState GetObserverItemState(Item item, ItemAddress address)
	{
		if (address == null)
		{
			return EObserverItemState.NonExistent;
		}
		GClass1802 gclass;
		if (this.TryFindChangedContainer(address, out gclass))
		{
			return EObserverItemState.NonExistent;
		}
		if (!this.IsItemKnown(item, address))
		{
			return EObserverItemState.Unknown;
		}
		return EObserverItemState.Known;
	}

	// Token: 0x06008E6B RID: 36459 RVA: 0x004A5564 File Offset: 0x004A3764
	public virtual bool TryFindChangedContainer(ItemAddress address, [CanBeNull] out GClass1802 changedContainer)
	{
		if (this.method_0(address))
		{
			changedContainer = null;
			return true;
		}
		foreach (ItemAddress itemAddress in address.GetAllParentLocations(false).Reverse<ItemAddress>())
		{
			if (!(itemAddress is GClass3390))
			{
				EFT.InventoryLogic.IContainer container = itemAddress.Container;
				Item parentItem = container.ParentItem;
				if (!this.IsItemKnown(parentItem, null))
				{
					changedContainer = parentItem.GetInfo();
					return true;
				}
				if (container is GInterface215)
				{
					SearchableItemItemClass searchableItemItemClass = parentItem as SearchableItemItemClass;
					if (searchableItemItemClass != null && !this.IsSearched(searchableItemItemClass))
					{
						changedContainer = searchableItemItemClass.GetSearchableInfo();
						return true;
					}
				}
			}
		}
		changedContainer = null;
		return false;
	}

	// Token: 0x06008E6C RID: 36460 RVA: 0x004A5620 File Offset: 0x004A3820
	public bool method_0(ItemAddress address)
	{
		if (this.CanSearch)
		{
			Player.PlayerInventoryController playerInventoryController = address.GetOwnerOrNull() as Player.PlayerInventoryController;
			if (playerInventoryController != null && playerInventoryController.Player_0.HealthController.IsAlive)
			{
				return playerInventoryController.Player_0.SearchController != this;
			}
		}
		return false;
	}

	// Token: 0x06008E6D RID: 36461 RVA: 0x001D77CB File Offset: 0x001D59CB
	public void method_1(Item item)
	{
		Action<Item> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(item);
	}

	// Token: 0x06008E6E RID: 36462 RVA: 0x001D77DE File Offset: 0x001D59DE
	public void method_2(SearchableItemItemClass item)
	{
		Action<SearchableItemItemClass> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(item);
	}

	// Token: 0x06008E6F RID: 36463 RVA: 0x001D77F1 File Offset: 0x001D59F1
	public void OnItemFullySearched()
	{
		Action action = this.action_2;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06008E70 RID: 36464 RVA: 0x001D7803 File Offset: 0x001D5A03
	public GClass2234()
	{
	}

	// Token: 0x04007662 RID: 30306
	[CompilerGenerated]
	private Action<Item> action_0;

	// Token: 0x04007663 RID: 30307
	[CompilerGenerated]
	private Action<SearchableItemItemClass> action_1;

	// Token: 0x04007664 RID: 30308
	[CompilerGenerated]
	private Action action_2;
}
