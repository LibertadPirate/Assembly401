using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;

// Token: 0x020011B5 RID: 4533
public abstract class GClass2235 : GClass2234, IPlayerSearchController, ISearchController
{
	// Token: 0x170015AA RID: 5546
	// (get) Token: 0x06008E85 RID: 36485 RVA: 0x001D780B File Offset: 0x001D5A0B
	public GInterface155<SearchContentOperation> SearchOperations
	{
		get
		{
			return this.Gclass1628_0;
		}
	}

	// Token: 0x170015AB RID: 5547
	// (get) Token: 0x06008E86 RID: 36486 RVA: 0x001D7813 File Offset: 0x001D5A13
	public MongoID ProfileId
	{
		get
		{
			return this.Profile_0.Id;
		}
	}

	// Token: 0x170015AC RID: 5548
	// (get) Token: 0x06008E87 RID: 36487 RVA: 0x001D7825 File Offset: 0x001D5A25
	public override bool CanSearch
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06008E88 RID: 36488 RVA: 0x001D7828 File Offset: 0x001D5A28
	public GClass2235(Profile profile, Player.PlayerInventoryController inventoryController)
	{
		this.Profile_0 = profile;
		this.PlayerInventoryController_0 = inventoryController;
	}

	// Token: 0x06008E89 RID: 36489 RVA: 0x004A566C File Offset: 0x004A386C
	public override void SearchContents(SearchableItemItemClass searchableItem)
	{
		GClass2235.Class1423 @class = new GClass2235.Class1423();
		@class.gclass2235_0 = this;
		@class.searchContentOperation = this.PlayerInventoryController_0.vmethod_2(searchableItem);
		this.Gclass1628_0.Add(@class.searchContentOperation);
		this.PlayerInventoryController_0.vmethod_1(@class.searchContentOperation, new Callback(@class.method_0));
	}

	// Token: 0x06008E8A RID: 36490 RVA: 0x004A56C8 File Offset: 0x004A38C8
	public override void StopSearching(MongoID itemId)
	{
		GClass2235.Class1424 @class = new GClass2235.Class1424();
		@class.itemId = itemId;
		SearchContentOperation searchContentOperation = this.Gclass1628_0.FirstOrDefault(new Func<SearchContentOperation, bool>(@class.method_0));
		if (searchContentOperation != null)
		{
			this.StopSearchOperation(searchContentOperation);
		}
	}

	// Token: 0x06008E8B RID: 36491 RVA: 0x004A5704 File Offset: 0x004A3904
	public override bool CanStartNewSearchOperation()
	{
		if (this.Profile_0.SkillsInfo == null || !this.Profile_0.SkillsInfo.IsSearchDouble)
		{
			return this.Gclass1628_0.Count < 1;
		}
		return this.Gclass1628_0.Count < 2;
	}

	// Token: 0x06008E8C RID: 36492 RVA: 0x001D785B File Offset: 0x001D5A5B
	public virtual void SetItemAsSearched<TItem>(TItem item) where TItem : SearchableItemItemClass, GInterface171
	{
		if (this.HashSet_0.Add(item))
		{
			base.method_2(item);
		}
	}

	// Token: 0x06008E8D RID: 36493 RVA: 0x001D787C File Offset: 0x001D5A7C
	public override bool IsSearched(SearchableItemItemClass item)
	{
		return this.HashSet_0.Contains(item);
	}

	// Token: 0x06008E8E RID: 36494 RVA: 0x001D788A File Offset: 0x001D5A8A
	public virtual void UncoverItem<TItem>(TItem item) where TItem : SearchableItemItemClass, GInterface171
	{
		this.HashSet_0.Add(item);
	}

	// Token: 0x06008E8F RID: 36495 RVA: 0x001D789E File Offset: 0x001D5A9E
	public virtual void StopSearchOperation(SearchContentOperation operation)
	{
		operation.Terminate();
	}

	// Token: 0x06008E90 RID: 36496 RVA: 0x004A5750 File Offset: 0x004A3950
	public override bool ContainsUnknownItems(SearchableItemItemClass item)
	{
		foreach (EFT.InventoryLogic.IContainer container in item.Containers)
		{
			GInterface215 ginterface = container as GInterface215;
			if (ginterface != null)
			{
				foreach (Item item2 in ginterface.Items)
				{
					if (!this.IsItemKnown(item2, null))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06008E91 RID: 36497
	public abstract void SetItemAsKnown(Item item, bool raiseEvents);

	// Token: 0x04007665 RID: 30309
	[NonSerialized]
	public Profile Profile_0;

	// Token: 0x04007666 RID: 30310
	[NonSerialized]
	public Player.PlayerInventoryController PlayerInventoryController_0;

	// Token: 0x04007667 RID: 30311
	[NonSerialized]
	public HashSet<SearchableItemItemClass> HashSet_0 = new HashSet<SearchableItemItemClass>();

	// Token: 0x04007668 RID: 30312
	[NonSerialized]
	public GClass1628<SearchContentOperation> Gclass1628_0 = new GClass1628<SearchContentOperation>
	{
		IsExceptionSafe = true
	};

	// Token: 0x02002A48 RID: 10824
	[CompilerGenerated]
	public class Class1423
	{
		// Token: 0x0601297F RID: 76159 RVA: 0x00242502 File Offset: 0x00240702
		public void method_0(IResult error)
		{
			this.gclass2235_0.Gclass1628_0.Remove(this.searchContentOperation);
		}

		// Token: 0x0400F076 RID: 61558
		public GClass2235 gclass2235_0;

		// Token: 0x0400F077 RID: 61559
		public SearchContentOperation searchContentOperation;
	}

	// Token: 0x02002A49 RID: 10825
	[CompilerGenerated]
	public class Class1424
	{
		// Token: 0x06012981 RID: 76161 RVA: 0x00242523 File Offset: 0x00240723
		public bool method_0(SearchContentOperation x)
		{
			return x.Item.Id == this.itemId;
		}

		// Token: 0x0400F078 RID: 61560
		public MongoID itemId;
	}
}
