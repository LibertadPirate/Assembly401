using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using NLog;

// Token: 0x020020B1 RID: 8369
public class InsuranceCompanyClass : IOnItemAdded, GInterface179
{
	// Token: 0x17002B3C RID: 11068
	// (get) Token: 0x06010564 RID: 66916 RVA: 0x00229C0F File Offset: 0x00227E0F
	public GClass1630<ItemClass> ItemsToInsure { get; }

	// Token: 0x17002B3D RID: 11069
	// (get) Token: 0x06010565 RID: 66917 RVA: 0x00229C17 File Offset: 0x00227E17
	public GClass1630<ItemClass> InsuredItems { get; }

	// Token: 0x17002B3E RID: 11070
	// (get) Token: 0x06010566 RID: 66918 RVA: 0x00229C1F File Offset: 0x00227E1F
	public IEnumerable<TraderClass> Insurers
	{
		get
		{
			return this.ITraderInteractions.Insurers;
		}
	}

	// Token: 0x17002B3F RID: 11071
	// (get) Token: 0x06010567 RID: 66919 RVA: 0x00229C2C File Offset: 0x00227E2C
	public TraderClass SelectedInsurer
	{
		get
		{
			return this.ITraderInteractions.GetTrader(this.SelectedInsurerId);
		}
	}

	// Token: 0x17002B40 RID: 11072
	// (get) Token: 0x06010568 RID: 66920 RVA: 0x00625B00 File Offset: 0x00623D00
	public InsuranceCompanyClass.GStruct452 OverallPrice
	{
		get
		{
			List<ItemClass> allItemsToInsure = this.AllItemsToInsure;
			if (allItemsToInsure.Count <= 0)
			{
				return new InsuranceCompanyClass.GStruct452(0, new InsuranceCompanyClass.EInsuranceError?(InsuranceCompanyClass.EInsuranceError.NothingToInsure));
			}
			if (!this.InsureSummary.ContainsKey(this.SelectedInsurerId))
			{
				return new InsuranceCompanyClass.GStruct452(0, new InsuranceCompanyClass.EInsuranceError?(InsuranceCompanyClass.EInsuranceError.InvalidItem));
			}
			int num = 0;
			foreach (KeyValuePair<ItemClass, GClass3948> keyValuePair in this.InsureSummary[this.SelectedInsurerId])
			{
				ItemClass itemClass;
				GClass3948 gclass;
				keyValuePair.Deconstruct(out itemClass, out gclass);
				ItemClass item = itemClass;
				GClass3948 gclass2 = gclass;
				if (allItemsToInsure.Contains(item) && gclass2.Loaded)
				{
					num += gclass2.Amount;
				}
			}
			return new InsuranceCompanyClass.GStruct452(num, (num > 0) ? null : new InsuranceCompanyClass.EInsuranceError?(InsuranceCompanyClass.EInsuranceError.InvalidItem));
		}
	}

	// Token: 0x17002B41 RID: 11073
	// (get) Token: 0x06010569 RID: 66921 RVA: 0x00229C3F File Offset: 0x00227E3F
	public List<ItemClass> AllItemsToInsure
	{
		get
		{
			return this.ItemsToInsure.Flatten(new Func<ItemClass, IEnumerable<ItemClass>>(InsuranceCompanyClass.Class3467.class3467_0.method_0)).ToList<ItemClass>();
		}
	}

	// Token: 0x0601056A RID: 66922 RVA: 0x00229C70 File Offset: 0x00227E70
	public void ClearInsuredItems()
	{
		this.InsuredItems.Clear();
	}

	// Token: 0x0601056B RID: 66923 RVA: 0x00625BE4 File Offset: 0x00623DE4
	public void RegisterInsuredItems(IEnumerable<InsuredItemClass> insuredItems, IEnumerable<Item> playerItems)
	{
		if (!insuredItems.Any<InsuredItemClass>())
		{
			return;
		}
		this.List_0 = insuredItems.ToList<InsuredItemClass>();
		this.Logger.LogInfo("<b>Insurance.</b> ({0}) items are going to be insured (items in memory).", new object[]
		{
			insuredItems.Count<InsuredItemClass>()
		});
		using (IEnumerator<InsuredItemClass> enumerator = insuredItems.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				InsuranceCompanyClass.Class3468 @class = new InsuranceCompanyClass.Class3468();
				@class.item = enumerator.Current;
				Item item = playerItems.FirstOrDefault(new Func<Item, bool>(@class.method_0));
				if (item == null)
				{
					this.Logger.LogError("<b>Insurance.</b> Insured item with id {0} is null!", new object[]
					{
						@class.item.ItemId
					});
				}
				else
				{
					this.List_0.Remove(@class.item);
					this.method_0(@class.item, item);
				}
			}
		}
	}

	// Token: 0x0601056C RID: 66924 RVA: 0x00625CC8 File Offset: 0x00623EC8
	public ItemClass method_0(InsuredItemClass preinsuredItem, Item actualItem)
	{
		ItemClass itemClass = ItemClass.FindOrCreate(actualItem);
		itemClass.InsurerId = preinsuredItem.TraderId;
		if (this.ItemTypeAvailableForInsurance(itemClass) && !this.InsuredItems.Contains(itemClass))
		{
			this.InsuredItems.Add(itemClass);
			return itemClass;
		}
		GClass3391 gclass = actualItem.CurrentAddress as GClass3391;
		if (gclass == null || !gclass.Slot.Locked)
		{
			this.Logger.LogError("Error insuring item: ({0})", new object[]
			{
				itemClass.Name.Localized(null)
			});
		}
		return null;
	}

	// Token: 0x0601056D RID: 66925 RVA: 0x00625D50 File Offset: 0x00623F50
	public int ItemsPrice(List<ItemClass> items)
	{
		InsuranceCompanyClass.Class3469 @class = new InsuranceCompanyClass.Class3469();
		@class.selectedSummary = this.InsureSummary[this.SelectedInsurerId];
		return items.Where(new Func<ItemClass, bool>(@class.method_0)).Sum(new Func<ItemClass, int>(@class.method_1));
	}

	// Token: 0x0601056E RID: 66926 RVA: 0x00625DA0 File Offset: 0x00623FA0
	public InsuranceCompanyClass(ITraderInteractions session, Profile profile)
	{
		this.ITraderInteractions = session;
		this.Profile_0 = profile;
		this.ItemsToInsure = new GClass1630<ItemClass>();
		this.InsuredItems = new GClass1630<ItemClass>();
	}

	// Token: 0x0601056F RID: 66927 RVA: 0x00625EAC File Offset: 0x006240AC
	public List<Item> GetItemChildren(Item item)
	{
		List<Item> result = new List<Item>();
		Weapon weapon = item as Weapon;
		if (weapon == null)
		{
			GClass3248 gclass = item as GClass3248;
			if (gclass != null)
			{
				result = gclass.Containers.SelectMany(new Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>>(InsuranceCompanyClass.Class3467.class3467_0.method_2)).ToList<Item>();
			}
		}
		else
		{
			result = weapon.Mods.Select(new Func<Mod, Item>(InsuranceCompanyClass.Class3467.class3467_0.method_1)).ToList<Item>();
		}
		return result;
	}

	// Token: 0x06010570 RID: 66928 RVA: 0x00229C7D File Offset: 0x00227E7D
	public bool Examined(Item item)
	{
		return item.ExaminedByDefault || this.Profile_0.Examined(item.TemplateId);
	}

	// Token: 0x06010571 RID: 66929 RVA: 0x00625F38 File Offset: 0x00624138
	public List<ItemClass> GetItemChildren(ItemClass insuredItem)
	{
		Item item = insuredItem.Item;
		List<ItemClass> list = new List<ItemClass>();
		Weapon weapon = item as Weapon;
		if (weapon == null)
		{
			GClass3248 gclass = item as GClass3248;
			if (gclass != null)
			{
				list = gclass.Containers.SelectMany(new Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>>(InsuranceCompanyClass.Class3467.class3467_0.method_4)).Select(new Func<Item, ItemClass>(ItemClass.FindOrCreate)).ToList<ItemClass>();
			}
		}
		else
		{
			list = weapon.Slots.Select(new Func<Slot, Item>(InsuranceCompanyClass.Class3467.class3467_0.method_3)).OfType<Mod>().Select(new Func<Mod, ItemClass>(ItemClass.FindOrCreate)).ToList<ItemClass>();
		}
		foreach (ItemClass itemClass in list)
		{
			itemClass.SetParent(insuredItem);
		}
		return new List<ItemClass>(list);
	}

	// Token: 0x06010572 RID: 66930 RVA: 0x0062603C File Offset: 0x0062423C
	public List<ItemClass> GetFlattenChildren(ItemClass item)
	{
		InsuranceCompanyClass.Class3470 @class = new InsuranceCompanyClass.Class3470();
		@class.item = item;
		@class.InsuranceCompanyClass = this;
		return this.GetItemChildren(@class.item).Flatten(new Func<ItemClass, IEnumerable<ItemClass>>(this.GetItemChildren)).Where(new Func<ItemClass, bool>(@class.method_0)).ToList<ItemClass>();
	}

	// Token: 0x06010573 RID: 66931 RVA: 0x00626090 File Offset: 0x00624290
	public void InsureItems(List<ItemClass> items, Callback callback)
	{
		InsuranceCompanyClass.Class3471 @class = new InsuranceCompanyClass.Class3471();
		@class.InsuranceCompanyClass = this;
		@class.callback = callback;
		@class.appropriateItems = items.Where(new Func<ItemClass, bool>(this.ItemTypeAvailableForInsurance)).Where(new Func<ItemClass, bool>(@class.method_0)).Where(new Func<ItemClass, bool>(@class.method_1)).ToArray<ItemClass>();
		if (@class.appropriateItems.Length == 0)
		{
			this.Logger.LogError("No appropriate items to insure!", Array.Empty<object>());
			return;
		}
		@class.insurer = this.SelectedInsurer;
		@class.insurer.InsureItems(@class.appropriateItems.Select(new Func<ItemClass, string>(InsuranceCompanyClass.Class3467.class3467_0.method_5)).ToArray<string>(), new Callback(@class.method_2));
	}

	// Token: 0x06010574 RID: 66932 RVA: 0x00229C9A File Offset: 0x00227E9A
	public void AddItemToInsuranceQueue(Item item, bool addChildren, bool playSound)
	{
		this.AddItemToInsuranceQueue(ItemClass.FindOrCreate(item), addChildren, playSound);
	}

	// Token: 0x06010575 RID: 66933 RVA: 0x00626164 File Offset: 0x00624364
	public void AddItemToInsuranceQueue(ItemClass item, bool addChildren = true, bool playSound = true)
	{
		if (!this.method_3(item))
		{
			return;
		}
		if (playSound)
		{
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.InsuranceItemOnInsure);
		}
		if (this.Logger.IsEnabled(LogLevel.Debug))
		{
			this.Logger.LogDebug(string.Concat(new string[]
			{
				"<color=green><b>++Add</b></color> to queue: ",
				item.Name.Localized(null),
				", and parent : ",
				(item.Parent != null) ? item.Parent.Name.Localized(null) : "(none)",
				" hash: ",
				item.GetHashCode().ToString()
			}), Array.Empty<object>());
		}
		this.ItemsToInsure.Add(item);
		this.OnItemCovered.Invoke(item);
		if (addChildren)
		{
			this.method_1(item);
		}
	}

	// Token: 0x06010576 RID: 66934 RVA: 0x00626234 File Offset: 0x00624434
	public void method_1(ItemClass item)
	{
		foreach (ItemClass itemClass in this.GetItemChildren(item))
		{
			if (this.method_3(itemClass) && !item.ChildrenToInsure.Contains(itemClass))
			{
				item.ChildrenToInsure.Add(itemClass);
				this.method_1(itemClass);
				if (this.Logger.IsEnabled(LogLevel.Debug))
				{
					this.Logger.LogDebug("<color=green>++Also add</color> to queue: {0}", new object[]
					{
						itemClass.Name.Localized(null)
					});
				}
				this.OnItemCovered.Invoke(itemClass);
			}
		}
	}

	// Token: 0x06010577 RID: 66935 RVA: 0x00229CAA File Offset: 0x00227EAA
	public void RemoveItemFromInsuranceQueue(Item item, bool removeChildren = true)
	{
		this.RemoveItemFromInsuranceQueue(ItemClass.FindOrCreate(item), removeChildren);
	}

	// Token: 0x06010578 RID: 66936 RVA: 0x006262F0 File Offset: 0x006244F0
	public void RemoveItemFromInsuranceQueue(ItemClass item, bool removeChildren = true)
	{
		if (this.Logger.IsEnabled(LogLevel.Debug))
		{
			this.Logger.LogDebug("<color=red><b>--Remove</b></color> from queue: " + item.Name.Localized(null) + " hash: " + item.GetHashCode().ToString(), Array.Empty<object>());
		}
		List<ItemClass> list = removeChildren ? this.GetFlattenChildren(item) : null;
		if (removeChildren)
		{
			for (int i = list.Count - 1; i >= 0; i--)
			{
				ItemClass itemClass = list[i];
				if (this.Logger.IsEnabled(LogLevel.Debug))
				{
					this.Logger.LogDebug("<color=red>--Also remove</color> from queue: " + itemClass.Name.Localized(null) + ", a child of " + item.Name.Localized(null), Array.Empty<object>());
				}
				item.ChildrenToInsure.Remove(itemClass);
				itemClass.ChildrenToInsure.Clear();
			}
		}
		if (item.Parent != null)
		{
			if (!item.Parent.ChildrenToInsure.Contains(item))
			{
				if (!this.ItemsToInsure.Contains(item))
				{
					this.Logger.LogWarn("Items to insure does not contain: {0}", new object[]
					{
						item.Name.Localized(null)
					});
					return;
				}
				this.ItemsToInsure.Remove(item);
			}
			else
			{
				item.Parent.ChildrenToInsure.Remove(item);
			}
		}
		else
		{
			if (!this.ItemsToInsure.Contains(item))
			{
				this.Logger.LogWarn("Items to insure does not contain: {0}", new object[]
				{
					item.Name.Localized(null)
				});
				return;
			}
			this.ItemsToInsure.Remove(item);
		}
		if (list != null)
		{
			foreach (ItemClass arg in list)
			{
				this.OnItemUncovered.Invoke(arg);
			}
		}
		this.OnItemUncovered.Invoke(item);
	}

	// Token: 0x06010579 RID: 66937 RVA: 0x00229CB9 File Offset: 0x00227EB9
	public void UpdateInsuranceItemsPrices(IEnumerable<ItemClass> items, Action<ItemClass[]> callback)
	{
		if (!items.Any<ItemClass>())
		{
			return;
		}
		this.GetInsurePriceAsync(items, callback);
	}

	// Token: 0x0601057A RID: 66938 RVA: 0x006264E4 File Offset: 0x006246E4
	public int GetParentsCount(ItemClass item, int count)
	{
		List<ItemClass> allItemsToInsure = this.AllItemsToInsure;
		while (item.Parent != null && allItemsToInsure.Contains(item.Parent))
		{
			count++;
			item = item.Parent;
		}
		return count;
	}

	// Token: 0x0601057B RID: 66939 RVA: 0x00626524 File Offset: 0x00624724
	public bool ItemTypeAvailableForInsurance(Item item)
	{
		return !item.Template.InsuranceDisabled && (item.Template.IsAlwaysAvailableForInsurance || (this.method_2(item.GetType()) && item.DiscardLimit == null));
	}

	// Token: 0x0601057C RID: 66940 RVA: 0x00626570 File Offset: 0x00624770
	public bool ItemTypeAvailableForInsurance(ItemClass item)
	{
		GClass3391 gclass = item.Item.CurrentAddress as GClass3391;
		return (gclass == null || !gclass.Slot.Locked) && !item.Item.Template.InsuranceDisabled && (item.Item.Template.IsAlwaysAvailableForInsurance || (this.method_2(item.Type) && item.Item.DiscardLimit == null));
	}

	// Token: 0x0601057D RID: 66941 RVA: 0x006265F0 File Offset: 0x006247F0
	public bool method_2(Type itemType)
	{
		InsuranceCompanyClass.Class3472 @class = new InsuranceCompanyClass.Class3472();
		@class.itemType = itemType;
		return this.Type_0.All(new Func<Type, bool>(@class.method_0));
	}

	// Token: 0x0601057E RID: 66942 RVA: 0x00229CCC File Offset: 0x00227ECC
	public bool method_3(ItemClass item)
	{
		return this.ItemTypeAvailableForInsurance(item) && !this.AllItemsToInsure.Contains(item) && !this.InsuredItems.Contains(item);
	}

	// Token: 0x0601057F RID: 66943 RVA: 0x00626624 File Offset: 0x00624824
	public bool Insured(string itemId)
	{
		InsuranceCompanyClass.Class3473 @class = new InsuranceCompanyClass.Class3473();
		@class.itemId = itemId;
		return this.InsuredItems.Any(new Func<ItemClass, bool>(@class.method_0));
	}

	// Token: 0x06010580 RID: 66944 RVA: 0x00626658 File Offset: 0x00624858
	public bool InInsuranceQueue(string itemId)
	{
		InsuranceCompanyClass.Class3474 @class = new InsuranceCompanyClass.Class3474();
		@class.itemId = itemId;
		return this.AllItemsToInsure.Any(new Func<ItemClass, bool>(@class.method_0));
	}

	// Token: 0x06010581 RID: 66945 RVA: 0x0062668C File Offset: 0x0062488C
	public void ClearInsuranceQueue()
	{
		for (int i = this.ItemsToInsure.Count - 1; i >= 0; i--)
		{
			ItemClass item = this.ItemsToInsure[i];
			this.RemoveItemFromInsuranceQueue(item, true);
		}
		this.ItemsToInsure.Clear();
	}

	// Token: 0x06010582 RID: 66946 RVA: 0x006266D4 File Offset: 0x006248D4
	public void GetInsurePriceAsync(IEnumerable<ItemClass> items, Action<ItemClass[]> callback)
	{
		InsuranceCompanyClass.Class3475 @class = new InsuranceCompanyClass.Class3475();
		@class.InsuranceCompanyClass = this;
		@class.callback = callback;
		@class.newItems = new List<ItemClass>();
		List<ItemClass> list = new List<ItemClass>();
		foreach (ItemClass itemClass in items)
		{
			GClass3948 gclass = null;
			foreach (TraderClass traderClass in this.Insurers)
			{
				string id = traderClass.Id;
				GClass3949 gclass2;
				if (!this.InsureSummary.TryGetValue(id, out gclass2))
				{
					gclass2 = new GClass3949();
					this.InsureSummary[id] = gclass2;
				}
				gclass = this.InsureSummary.GetInsurePrice(itemClass, id);
				if (gclass == null)
				{
					gclass2[itemClass] = this.InsureSummary.AddToItemCache(itemClass, id);
				}
			}
			if (gclass == null)
			{
				@class.newItems.Add(itemClass);
			}
			else
			{
				list.Add(itemClass);
			}
		}
		if (@class.newItems.Count <= 0 && list.Count > 0)
		{
			@class.callback(list.ToArray());
			return;
		}
		this.Logger.LogDebug("Starting to get <color=cyan>insure price</color> async at ({0}) items.", new object[]
		{
			@class.newItems.Count
		});
		this.ITraderInteractions.GetInsurancePrice(this.Insurers.Select(new Func<TraderClass, string>(InsuranceCompanyClass.Class3467.class3467_0.method_6)).ToArray<string>(), @class.newItems.Select(new Func<ItemClass, string>(InsuranceCompanyClass.Class3467.class3467_0.method_7)).ToArray<string>(), new Callback<Dictionary<string, Dictionary<string, int>>>(@class.method_0));
	}

	// Token: 0x06010583 RID: 66947 RVA: 0x006268B8 File Offset: 0x00624AB8
	public void method_4(Dictionary<string, Dictionary<string, int>> traderToPrices, ItemClass item)
	{
		using (Dictionary<string, GClass3949>.Enumerator enumerator = this.InsureSummary.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				InsuranceCompanyClass.Class3476 @class = new InsuranceCompanyClass.Class3476();
				KeyValuePair<string, GClass3949> keyValuePair = enumerator.Current;
				string traderId;
				GClass3949 gclass;
				keyValuePair.Deconstruct(out traderId, out gclass);
				@class.traderId = traderId;
				GClass3948 gclass2;
				if (!gclass.TryGetValue(item, out gclass2))
				{
					this.Logger.LogError("Trader price does not contain ({0})", new object[]
					{
						item.Name.Localized(null)
					});
				}
				else if (!gclass2.Loaded || gclass2.Amount <= 0)
				{
					int amount;
					if (!traderToPrices[@class.traderId].TryGetValue(item.TemplateId, out amount))
					{
						amount = -1;
					}
					gclass2.Loaded = true;
					gclass2.Amount = amount;
					this.InsureSummary[@class.traderId][item] = gclass2;
					if (this.Logger.IsEnabled(LogLevel.Debug))
					{
						this.Logger.LogDebug(string.Concat(new string[]
						{
							"Received new price for <color=#4732B4FF><b>[",
							this.Insurers.First(new Func<TraderClass, bool>(@class.method_0)).Settings.Nickname.Localized(null),
							"</b> / ",
							item.ShortName.Localized(null),
							"]</color>. Amount: <b>",
							gclass2.Amount.ToString(),
							"</b>"
						}), Array.Empty<object>());
					}
				}
			}
		}
	}

	// Token: 0x06010584 RID: 66948 RVA: 0x00626A5C File Offset: 0x00624C5C
	public void OnItemAdded(GEventArgs2 arg)
	{
		if (arg.Status != CommandStatus.Succeed)
		{
			return;
		}
		if (this.List_0 != null && this.List_0.Any<InsuredItemClass>())
		{
			using (List<Item>.Enumerator enumerator = arg.Item.GetAllItems().ToList<Item>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					InsuranceCompanyClass.Class3477 @class = new InsuranceCompanyClass.Class3477();
					@class.item = enumerator.Current;
					InsuredItemClass insuredItemClass = this.List_0.FirstOrDefault(new Func<InsuredItemClass, bool>(@class.method_0));
					if (insuredItemClass != null)
					{
						this.List_0.Remove(insuredItemClass);
						ItemClass itemClass = this.method_0(insuredItemClass, @class.item);
						if (itemClass != null)
						{
							this.OnItemInsured.Invoke(itemClass);
						}
					}
				}
			}
			return;
		}
	}

	// Token: 0x0400C958 RID: 51544
	public const string ITEM_CAN_NOT_BE_INSURED = "Item is not available for insurance";

	// Token: 0x0400C959 RID: 51545
	public readonly InsuranceCompanyClass.GClass729 Logger = new InsuranceCompanyClass.GClass729();

	// Token: 0x0400C95A RID: 51546
	public static readonly Dictionary<string, ItemClass> AllInsuredItemsTemplates = new Dictionary<string, ItemClass>();

	// Token: 0x0400C95B RID: 51547
	[CompilerGenerated]
	[NonSerialized]
	public GClass1630<ItemClass> Gclass1630_0;

	// Token: 0x0400C95C RID: 51548
	[CompilerGenerated]
	[NonSerialized]
	public GClass1630<ItemClass> Gclass1630_1;

	// Token: 0x0400C95D RID: 51549
	[NonSerialized]
	public Type[] Type_0 = new Type[]
	{
		typeof(ThrowWeapItemClass),
		typeof(MedsItemClass),
		typeof(FoodDrinkItemClass),
		typeof(StackableItemItemClass),
		typeof(SpecItemItemClass),
		typeof(KnifeItemClass),
		typeof(ArmBandItemClass),
		typeof(CompassItemClass),
		typeof(RadioTransmitterItemClass),
		typeof(MobContainerItemClass),
		typeof(RepairKitsItemClass)
	};

	// Token: 0x0400C95E RID: 51550
	[NonSerialized]
	public readonly OnEventClass<ItemClass> OnItemCovered = new OnEventClass<ItemClass>();

	// Token: 0x0400C95F RID: 51551
	[NonSerialized]
	public readonly OnEventClass<ItemClass> OnItemUncovered = new OnEventClass<ItemClass>();

	// Token: 0x0400C960 RID: 51552
	[NonSerialized]
	public readonly OnEventClass<ItemClass> OnItemInsured = new OnEventClass<ItemClass>();

	// Token: 0x0400C961 RID: 51553
	public string SelectedInsurerId;

	// Token: 0x0400C962 RID: 51554
	[NonSerialized]
	public ITraderInteractions ITraderInteractions;

	// Token: 0x0400C963 RID: 51555
	[NonSerialized]
	public Profile Profile_0;

	// Token: 0x0400C964 RID: 51556
	public readonly GClass3950 InsureSummary = new GClass3950();

	// Token: 0x0400C965 RID: 51557
	[NonSerialized]
	public List<InsuredItemClass> List_0;

	// Token: 0x0200380D RID: 14349
	public enum EInsuranceError
	{
		// Token: 0x040122AA RID: 74410
		NothingToInsure,
		// Token: 0x040122AB RID: 74411
		NotEnoughMoney,
		// Token: 0x040122AC RID: 74412
		InvalidItem
	}

	// Token: 0x0200380E RID: 14350
	public struct GStruct452
	{
		// Token: 0x060156B9 RID: 87737 RVA: 0x00261105 File Offset: 0x0025F305
		public GStruct452(int price, InsuranceCompanyClass.EInsuranceError? error)
		{
			this.Price = price;
			this.Error = error;
		}

		// Token: 0x040122AD RID: 74413
		public int Price;

		// Token: 0x040122AE RID: 74414
		public InsuranceCompanyClass.EInsuranceError? Error;
	}

	// Token: 0x0200380F RID: 14351
	public class GClass729 : LoggerClass
	{
		// Token: 0x060156BA RID: 87738 RVA: 0x00261115 File Offset: 0x0025F315
		public GClass729() : base("insurance", LoggerMode.Add, false)
		{
		}
	}

	// Token: 0x02003810 RID: 14352
	[CompilerGenerated]
	[Serializable]
	public class Class3467
	{
		// Token: 0x060156BD RID: 87741 RVA: 0x00261138 File Offset: 0x0025F338
		public IEnumerable<ItemClass> method_0(ItemClass x)
		{
			return x.ChildrenToInsure;
		}

		// Token: 0x060156BE RID: 87742 RVA: 0x00261140 File Offset: 0x0025F340
		public Item method_1(Mod x)
		{
			return x;
		}

		// Token: 0x060156BF RID: 87743 RVA: 0x00261143 File Offset: 0x0025F343
		public IEnumerable<Item> method_2(EFT.InventoryLogic.IContainer x)
		{
			return x.Items;
		}

		// Token: 0x060156C0 RID: 87744 RVA: 0x0026114B File Offset: 0x0025F34B
		public Item method_3(Slot x)
		{
			return x.ContainedItem;
		}

		// Token: 0x060156C1 RID: 87745 RVA: 0x00261153 File Offset: 0x0025F353
		public IEnumerable<Item> method_4(EFT.InventoryLogic.IContainer x)
		{
			return x.Items;
		}

		// Token: 0x060156C2 RID: 87746 RVA: 0x0026115B File Offset: 0x0025F35B
		public string method_5(ItemClass x)
		{
			return x.Id;
		}

		// Token: 0x060156C3 RID: 87747 RVA: 0x00261163 File Offset: 0x0025F363
		public string method_6(TraderClass x)
		{
			return x.Id;
		}

		// Token: 0x060156C4 RID: 87748 RVA: 0x0026116B File Offset: 0x0025F36B
		public string method_7(ItemClass x)
		{
			return x.Id;
		}

		// Token: 0x040122AF RID: 74415
		public static readonly InsuranceCompanyClass.Class3467 class3467_0 = new InsuranceCompanyClass.Class3467();

		// Token: 0x040122B0 RID: 74416
		public static Func<ItemClass, IEnumerable<ItemClass>> func_0;

		// Token: 0x040122B1 RID: 74417
		public static Func<Mod, Item> func_1;

		// Token: 0x040122B2 RID: 74418
		public static Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>> func_2;

		// Token: 0x040122B3 RID: 74419
		public static Func<Slot, Item> func_3;

		// Token: 0x040122B4 RID: 74420
		public static Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>> func_4;

		// Token: 0x040122B5 RID: 74421
		public static Func<ItemClass, string> func_5;

		// Token: 0x040122B6 RID: 74422
		public static Func<TraderClass, string> func_6;

		// Token: 0x040122B7 RID: 74423
		public static Func<ItemClass, string> func_7;
	}

	// Token: 0x02003811 RID: 14353
	[CompilerGenerated]
	public class Class3468
	{
		// Token: 0x060156C6 RID: 87750 RVA: 0x0026117B File Offset: 0x0025F37B
		public bool method_0(Item x)
		{
			return x.Id == this.item.ItemId;
		}

		// Token: 0x040122B8 RID: 74424
		public InsuredItemClass item;
	}

	// Token: 0x02003812 RID: 14354
	[CompilerGenerated]
	public class Class3469
	{
		// Token: 0x060156C8 RID: 87752 RVA: 0x0026119B File Offset: 0x0025F39B
		public bool method_0(ItemClass item)
		{
			return this.selectedSummary.ContainsKey(item);
		}

		// Token: 0x060156C9 RID: 87753 RVA: 0x002611A9 File Offset: 0x0025F3A9
		public int method_1(ItemClass item)
		{
			return this.selectedSummary[item].Amount;
		}

		// Token: 0x040122B9 RID: 74425
		public GClass3949 selectedSummary;
	}

	// Token: 0x02003813 RID: 14355
	[CompilerGenerated]
	public class Class3470
	{
		// Token: 0x060156CB RID: 87755 RVA: 0x00715618 File Offset: 0x00713818
		public bool method_0(ItemClass x)
		{
			return x != this.item && this.InsuranceCompanyClass.InInsuranceQueue(x.Id) && this.InsuranceCompanyClass.InsureSummary[this.InsuranceCompanyClass.SelectedInsurerId].ContainsKey(x);
		}

		// Token: 0x040122BA RID: 74426
		public ItemClass item;

		// Token: 0x040122BB RID: 74427
		public InsuranceCompanyClass InsuranceCompanyClass;
	}

	// Token: 0x02003814 RID: 14356
	[CompilerGenerated]
	public class Class3471
	{
		// Token: 0x060156CD RID: 87757 RVA: 0x002611CC File Offset: 0x0025F3CC
		public bool method_0(ItemClass x)
		{
			return !this.InsuranceCompanyClass.InsuredItems.Contains(x);
		}

		// Token: 0x060156CE RID: 87758 RVA: 0x002611E2 File Offset: 0x0025F3E2
		public bool method_1(ItemClass x)
		{
			return this.InsuranceCompanyClass.InsureSummary[this.InsuranceCompanyClass.SelectedInsurerId][x].Amount > 0;
		}

		// Token: 0x060156CF RID: 87759 RVA: 0x00715664 File Offset: 0x00713864
		public void method_2(IResult result)
		{
			if (!result.Succeed)
			{
				this.InsuranceCompanyClass.Logger.LogError("Critical error insuring items!", Array.Empty<object>());
				return;
			}
			foreach (ItemClass itemClass in this.appropriateItems)
			{
				if (this.InsuranceCompanyClass.Logger.IsEnabled(LogLevel.Info))
				{
					this.InsuranceCompanyClass.Logger.LogInfo("{0} has been insured.", new object[]
					{
						itemClass.Name.Localized(null)
					});
				}
				itemClass.InsurerId = this.insurer.Id;
				this.InsuranceCompanyClass.InsuredItems.Add(itemClass);
				this.InsuranceCompanyClass.RemoveItemFromInsuranceQueue(itemClass, false);
				this.InsuranceCompanyClass.OnItemInsured.Invoke(itemClass);
			}
			this.callback(result);
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.InsuranceInsured);
		}

		// Token: 0x040122BC RID: 74428
		public InsuranceCompanyClass InsuranceCompanyClass;

		// Token: 0x040122BD RID: 74429
		public ItemClass[] appropriateItems;

		// Token: 0x040122BE RID: 74430
		public TraderClass insurer;

		// Token: 0x040122BF RID: 74431
		public Callback callback;
	}

	// Token: 0x02003815 RID: 14357
	[CompilerGenerated]
	public class Class3472
	{
		// Token: 0x060156D1 RID: 87761 RVA: 0x00261215 File Offset: 0x0025F415
		public bool method_0(Type type)
		{
			return !this.itemType.IsSubclassOf(type) && this.itemType != type;
		}

		// Token: 0x040122C0 RID: 74432
		public Type itemType;
	}

	// Token: 0x02003816 RID: 14358
	[CompilerGenerated]
	public class Class3473
	{
		// Token: 0x060156D3 RID: 87763 RVA: 0x0026123B File Offset: 0x0025F43B
		public bool method_0(ItemClass x)
		{
			return x.Id == this.itemId;
		}

		// Token: 0x040122C1 RID: 74433
		public string itemId;
	}

	// Token: 0x02003817 RID: 14359
	[CompilerGenerated]
	public class Class3474
	{
		// Token: 0x060156D5 RID: 87765 RVA: 0x00261256 File Offset: 0x0025F456
		public bool method_0(ItemClass x)
		{
			return x.Id == this.itemId;
		}

		// Token: 0x040122C2 RID: 74434
		public string itemId;
	}

	// Token: 0x02003818 RID: 14360
	[CompilerGenerated]
	public class Class3475
	{
		// Token: 0x060156D7 RID: 87767 RVA: 0x0071574C File Offset: 0x0071394C
		public void method_0(Result<Dictionary<string, Dictionary<string, int>>> result)
		{
			if (result.Succeed)
			{
				foreach (ItemClass item in this.newItems)
				{
					this.InsuranceCompanyClass.method_4(result.Value, item);
				}
			}
			this.callback(this.newItems.ToArray());
		}

		// Token: 0x040122C3 RID: 74435
		public List<ItemClass> newItems;

		// Token: 0x040122C4 RID: 74436
		public InsuranceCompanyClass InsuranceCompanyClass;

		// Token: 0x040122C5 RID: 74437
		public Action<ItemClass[]> callback;
	}

	// Token: 0x02003819 RID: 14361
	[CompilerGenerated]
	public class Class3476
	{
		// Token: 0x060156D9 RID: 87769 RVA: 0x00261279 File Offset: 0x0025F479
		public bool method_0(TraderClass trader)
		{
			return trader.Id == this.traderId;
		}

		// Token: 0x040122C6 RID: 74438
		public string traderId;
	}

	// Token: 0x0200381A RID: 14362
	[CompilerGenerated]
	public class Class3477
	{
		// Token: 0x060156DB RID: 87771 RVA: 0x00261294 File Offset: 0x0025F494
		public bool method_0(InsuredItemClass x)
		{
			return x.ItemId == this.item.Id;
		}

		// Token: 0x040122C7 RID: 74439
		public Item item;
	}
}
