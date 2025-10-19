using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;

// Token: 0x020011B9 RID: 4537
public class BotSearchControllerClass : IPlayerSearchController, ISearchController
{
	// Token: 0x14000217 RID: 535
	// (add) Token: 0x06008EA2 RID: 36514 RVA: 0x004A57E8 File Offset: 0x004A39E8
	// (remove) Token: 0x06008EA3 RID: 36515 RVA: 0x004A5820 File Offset: 0x004A3A20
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

	// Token: 0x14000218 RID: 536
	// (add) Token: 0x06008EA4 RID: 36516 RVA: 0x004A5858 File Offset: 0x004A3A58
	// (remove) Token: 0x06008EA5 RID: 36517 RVA: 0x004A5890 File Offset: 0x004A3A90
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

	// Token: 0x14000219 RID: 537
	// (add) Token: 0x06008EA6 RID: 36518 RVA: 0x004A58C8 File Offset: 0x004A3AC8
	// (remove) Token: 0x06008EA7 RID: 36519 RVA: 0x004A5900 File Offset: 0x004A3B00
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

	// Token: 0x170015AE RID: 5550
	// (get) Token: 0x06008EA8 RID: 36520 RVA: 0x001D791B File Offset: 0x001D5B1B
	public MongoID ProfileId { get; }

	// Token: 0x170015AF RID: 5551
	// (get) Token: 0x06008EA9 RID: 36521 RVA: 0x001D7923 File Offset: 0x001D5B23
	public bool CanSearch
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170015B0 RID: 5552
	// (get) Token: 0x06008EAA RID: 36522 RVA: 0x001D7926 File Offset: 0x001D5B26
	public GInterface155<SearchContentOperation> SearchOperations { get; } = new GClass1628<SearchContentOperation>();

	// Token: 0x06008EAB RID: 36523 RVA: 0x001D792E File Offset: 0x001D5B2E
	public BotSearchControllerClass(Profile profile)
	{
		this.ProfileId = profile.ProfileId;
	}

	// Token: 0x06008EAC RID: 36524 RVA: 0x001D7952 File Offset: 0x001D5B52
	public void SetItemAsSearched<TItem>(TItem item) where TItem : SearchableItemItemClass, GInterface171
	{
	}

	// Token: 0x06008EAD RID: 36525 RVA: 0x001D7954 File Offset: 0x001D5B54
	public void SetItemAsKnown(Item item, bool raiseEvents)
	{
	}

	// Token: 0x06008EAE RID: 36526 RVA: 0x001D7956 File Offset: 0x001D5B56
	public bool IsSearched(SearchableItemItemClass item)
	{
		return true;
	}

	// Token: 0x06008EAF RID: 36527 RVA: 0x001D7959 File Offset: 0x001D5B59
	public bool ContainsUnknownItems(SearchableItemItemClass item)
	{
		return false;
	}

	// Token: 0x06008EB0 RID: 36528 RVA: 0x001D795C File Offset: 0x001D5B5C
	public bool CanStartNewSearchOperation()
	{
		return false;
	}

	// Token: 0x06008EB1 RID: 36529 RVA: 0x001D795F File Offset: 0x001D5B5F
	public void StopSearching(MongoID itemId)
	{
	}

	// Token: 0x06008EB2 RID: 36530 RVA: 0x001D7961 File Offset: 0x001D5B61
	public void SearchContents(SearchableItemItemClass searchableItem)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06008EB3 RID: 36531 RVA: 0x001D7968 File Offset: 0x001D5B68
	public void OnItemFullySearched()
	{
		Action action = this.action_2;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06008EB4 RID: 36532 RVA: 0x001D797A File Offset: 0x001D5B7A
	public bool IsItemKnown(Item item, ItemAddress itemAddress = null)
	{
		return true;
	}

	// Token: 0x06008EB5 RID: 36533 RVA: 0x001D797D File Offset: 0x001D5B7D
	public bool TryFindChangedContainer(ItemAddress address, out GClass1802 changedContainer)
	{
		changedContainer = null;
		return false;
	}

	// Token: 0x06008EB6 RID: 36534 RVA: 0x001D7983 File Offset: 0x001D5B83
	public EObserverItemState GetObserverItemState(Item item, ItemAddress address)
	{
		return EObserverItemState.Known;
	}

	// Token: 0x0400766C RID: 30316
	[CompilerGenerated]
	private Action<Item> action_0;

	// Token: 0x0400766D RID: 30317
	[CompilerGenerated]
	private Action<SearchableItemItemClass> action_1;

	// Token: 0x0400766E RID: 30318
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x0400766F RID: 30319
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x04007670 RID: 30320
	[CompilerGenerated]
	[NonSerialized]
	public GInterface155<SearchContentOperation> Ginterface155_0;
}
