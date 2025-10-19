using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using Newtonsoft.Json;

// Token: 0x0200103A RID: 4154
[GAttribute29]
public class EFTInventoryClass
{
	// Token: 0x1700130C RID: 4876
	// (get) Token: 0x0600805B RID: 32859 RVA: 0x001CD625 File Offset: 0x001CB825
	// (set) Token: 0x0600805C RID: 32860 RVA: 0x001CD633 File Offset: 0x001CB833
	[JsonIgnore]
	public InventoryDescriptorClass Equipment
	{
		get
		{
			this.method_0();
			return this.InventoryDescriptorClass;
		}
		set
		{
			this.InventoryDescriptorClass = value;
		}
	}

	// Token: 0x1700130D RID: 4877
	// (get) Token: 0x0600805D RID: 32861 RVA: 0x001CD63C File Offset: 0x001CB83C
	// (set) Token: 0x0600805E RID: 32862 RVA: 0x001CD64A File Offset: 0x001CB84A
	[JsonIgnore]
	[GAttribute30]
	[CanBeNull]
	public InventoryDescriptorClass Stash
	{
		get
		{
			this.method_0();
			return this.InventoryDescriptorClass_1;
		}
		set
		{
			this.InventoryDescriptorClass_1 = value;
		}
	}

	// Token: 0x1700130E RID: 4878
	// (get) Token: 0x0600805F RID: 32863 RVA: 0x001CD653 File Offset: 0x001CB853
	// (set) Token: 0x06008060 RID: 32864 RVA: 0x001CD661 File Offset: 0x001CB861
	[JsonIgnore]
	[GAttribute30]
	[CanBeNull]
	public InventoryDescriptorClass QuestRaidItems
	{
		get
		{
			this.method_0();
			return this.InventoryDescriptorClass_2;
		}
		set
		{
			this.InventoryDescriptorClass_2 = value;
		}
	}

	// Token: 0x1700130F RID: 4879
	// (get) Token: 0x06008061 RID: 32865 RVA: 0x001CD66A File Offset: 0x001CB86A
	// (set) Token: 0x06008062 RID: 32866 RVA: 0x001CD678 File Offset: 0x001CB878
	[JsonIgnore]
	[GAttribute30]
	[CanBeNull]
	public InventoryDescriptorClass QuestStashItems
	{
		get
		{
			this.method_0();
			return this.InventoryDescriptorClass_3;
		}
		set
		{
			this.InventoryDescriptorClass_3 = value;
		}
	}

	// Token: 0x17001310 RID: 4880
	// (get) Token: 0x06008063 RID: 32867 RVA: 0x001CD681 File Offset: 0x001CB881
	// (set) Token: 0x06008064 RID: 32868 RVA: 0x001CD68F File Offset: 0x001CB88F
	[JsonIgnore]
	[GAttribute30]
	[CanBeNull]
	public InventoryDescriptorClass SortingTable
	{
		get
		{
			this.method_0();
			return this.InventoryDescriptorClass_4;
		}
		set
		{
			this.InventoryDescriptorClass_4 = value;
		}
	}

	// Token: 0x17001311 RID: 4881
	// (get) Token: 0x06008065 RID: 32869 RVA: 0x001CD698 File Offset: 0x001CB898
	// (set) Token: 0x06008066 RID: 32870 RVA: 0x001CD6A6 File Offset: 0x001CB8A6
	[JsonIgnore]
	[GAttribute30]
	[CanBeNull]
	public InventoryDescriptorClass HideoutCustomizationStash
	{
		get
		{
			this.method_0();
			return this.InventoryDescriptorClass_5;
		}
		set
		{
			this.InventoryDescriptorClass_5 = value;
		}
	}

	// Token: 0x17001312 RID: 4882
	// (get) Token: 0x06008067 RID: 32871 RVA: 0x001CD6AF File Offset: 0x001CB8AF
	// (set) Token: 0x06008068 RID: 32872 RVA: 0x001CD6BD File Offset: 0x001CB8BD
	[JsonIgnore]
	[GAttribute30]
	[CanBeNull]
	public Dictionary<EAreaType, InventoryDescriptorClass> HideoutAreaStashes
	{
		get
		{
			this.method_0();
			return this.Dictionary_1;
		}
		set
		{
			this.Dictionary_1 = value;
		}
	}

	// Token: 0x06008069 RID: 32873 RVA: 0x001CD6C6 File Offset: 0x001CB8C6
	public EFTInventoryClass()
	{
	}

	// Token: 0x0600806A RID: 32874 RVA: 0x00478404 File Offset: 0x00476604
	public EFTInventoryClass(Inventory inventory, ISearchController searchController)
	{
		this.Inventory_0 = inventory;
		this.IsearchController_0 = searchController;
		this.CheckInventoryHash = inventory.CheckHash;
		this.FavoriteItemsStorage = new List<MongoID>(inventory.FavoriteItemsStorage);
		this.FastAccess = inventory.FastAccess.BoundItems.ToDictionary(new Func<KeyValuePair<EBoundItem, Item>, EBoundItem>(EFTInventoryClass.Class1199.class1199_0.method_0), new Func<KeyValuePair<EBoundItem, Item>, MongoID>(EFTInventoryClass.Class1199.class1199_0.method_1));
		this.DiscardLimits = inventory.DiscardLimits.EmptyIfNull<KeyValuePair<MongoID, int>>().ToDictionary(new Func<KeyValuePair<MongoID, int>, MongoID>(EFTInventoryClass.Class1199.class1199_0.method_2), new Func<KeyValuePair<MongoID, int>, int>(EFTInventoryClass.Class1199.class1199_0.method_3));
	}

	// Token: 0x0600806B RID: 32875 RVA: 0x0047850C File Offset: 0x0047670C
	public void method_0()
	{
		if (this.InventoryDescriptorClass != null)
		{
			return;
		}
		this.Inventory_0 = (this.Inventory_0 ?? this.ToInventory());
		this.InventoryDescriptorClass = EFTItemSerializerClass.SerializeItem(this.Inventory_0.Equipment, this.IsearchController_0);
		this.InventoryDescriptorClass_2 = EFTItemSerializerClass.SerializeItem(this.Inventory_0.QuestRaidItems, this.IsearchController_0);
		this.InventoryDescriptorClass_3 = EFTItemSerializerClass.SerializeItem(this.Inventory_0.QuestStashItems, this.IsearchController_0);
		this.InventoryDescriptorClass_1 = EFTItemSerializerClass.SerializeItem(this.Inventory_0.Stash, this.IsearchController_0);
		this.InventoryDescriptorClass_4 = EFTItemSerializerClass.SerializeItem(this.Inventory_0.SortingTable, this.IsearchController_0);
	}

	// Token: 0x0600806C RID: 32876 RVA: 0x004785C4 File Offset: 0x004767C4
	public Inventory ToInventory()
	{
		Dictionary<EAreaType, CompoundItem> dictionary = new Dictionary<EAreaType, CompoundItem>();
		if (this.InventoryDescriptorClass == null && this.Inventory_0 != null)
		{
			this.method_0();
		}
		InventoryEquipment equipment;
		StashItemClass stash;
		StashItemClass questRaidItems;
		StashItemClass questStashItems;
		CompoundItem hideoutCustomizationStash;
		SortingTableItemClass sortingTable;
		if (this.InventoryDescriptorClass != null)
		{
			equipment = this.InventoryDescriptorClass.Deserialize<InventoryEquipment>(null);
			InventoryDescriptorClass inventoryDescriptorClass_ = this.InventoryDescriptorClass_1;
			stash = ((inventoryDescriptorClass_ != null) ? inventoryDescriptorClass_.Deserialize<StashItemClass>(null) : null);
			InventoryDescriptorClass inventoryDescriptorClass_2 = this.InventoryDescriptorClass_2;
			questRaidItems = ((inventoryDescriptorClass_2 != null) ? inventoryDescriptorClass_2.Deserialize<StashItemClass>(null) : null);
			InventoryDescriptorClass inventoryDescriptorClass_3 = this.InventoryDescriptorClass_3;
			questStashItems = ((inventoryDescriptorClass_3 != null) ? inventoryDescriptorClass_3.Deserialize<StashItemClass>(null) : null);
			InventoryDescriptorClass inventoryDescriptorClass_4 = this.InventoryDescriptorClass_5;
			hideoutCustomizationStash = ((inventoryDescriptorClass_4 != null) ? inventoryDescriptorClass_4.Deserialize<CompoundItem>(null) : null);
			InventoryDescriptorClass inventoryDescriptorClass_5 = this.InventoryDescriptorClass_4;
			sortingTable = ((inventoryDescriptorClass_5 != null) ? inventoryDescriptorClass_5.Deserialize<SortingTableItemClass>(null) : null);
			using (IEnumerator<KeyValuePair<EAreaType, InventoryDescriptorClass>> enumerator = this.Dictionary_1.EmptyIfNull<KeyValuePair<EAreaType, InventoryDescriptorClass>>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<EAreaType, InventoryDescriptorClass> keyValuePair = enumerator.Current;
					EAreaType eareaType;
					InventoryDescriptorClass inventoryDescriptorClass;
					keyValuePair.Deconstruct(out eareaType, out inventoryDescriptorClass);
					EAreaType key = eareaType;
					InventoryDescriptorClass inventoryDescriptorClass2 = inventoryDescriptorClass;
					dictionary[key] = inventoryDescriptorClass2.Deserialize<CompoundItem>(null);
				}
				goto IL_2B4;
			}
		}
		if (this.Gclass1390_0 == null)
		{
			throw new Exception("Cannot serialize empty InventoryDescriptor");
		}
		ItemFactoryClass.GStruct181 gstruct = Singleton<ItemFactoryClass>.Instance.FlatItemsToTree(this.Gclass1390_0, false, null);
		Dictionary<string, Item> items = gstruct.Items;
		this.List_0 = gstruct.DeserializationErrors;
		equipment = (InventoryEquipment)items[this.MongoID_0];
		Item item;
		stash = ((this.Nullable_0 == null || !items.TryGetValue(this.Nullable_0.Value, out item)) ? null : ((StashItemClass)item));
		Item item2;
		questRaidItems = ((this.Nullable_1 == null || !items.TryGetValue(this.Nullable_1.Value, out item2)) ? null : ((StashItemClass)item2));
		Item item3;
		questStashItems = ((this.Nullable_2 == null || !items.TryGetValue(this.Nullable_2.Value, out item3)) ? null : ((StashItemClass)item3));
		Item item4;
		sortingTable = ((this.Nullable_3 == null || !items.TryGetValue(this.Nullable_3.Value, out item4)) ? null : ((SortingTableItemClass)item4));
		Item item5;
		hideoutCustomizationStash = ((this.Nullable_4 == null || !items.TryGetValue(this.Nullable_4.Value, out item5)) ? null : ((CompoundItem)item5));
		if (this.Dictionary_0 != null)
		{
			foreach (KeyValuePair<EAreaType, MongoID> keyValuePair2 in this.Dictionary_0)
			{
				EAreaType eareaType;
				MongoID mongoID;
				keyValuePair2.Deconstruct(out eareaType, out mongoID);
				EAreaType key2 = eareaType;
				MongoID mongoId = mongoID;
				Item item6;
				if (items.TryGetValue(mongoId, out item6))
				{
					dictionary[key2] = (CompoundItem)item6;
				}
			}
		}
		IL_2B4:
		return new Inventory(equipment, stash, questRaidItems, questStashItems, sortingTable, hideoutCustomizationStash, dictionary, this.FastAccess ?? new Dictionary<EBoundItem, MongoID>(), this.DiscardLimits ?? new Dictionary<MongoID, int>(), this.FavoriteItemsStorage ?? new List<MongoID>(), this.List_0 ?? new List<Error>(), this.CheckInventoryHash);
	}

	// Token: 0x0600806D RID: 32877 RVA: 0x00478900 File Offset: 0x00476B00
	[OnSerializing]
	public void method_1(StreamingContext context)
	{
		if (this.Gclass1390_0 != null)
		{
			return;
		}
		this.Inventory_0 = (this.Inventory_0 ?? this.ToInventory());
		this.MongoID_0 = this.Inventory_0.Equipment.Id;
		this.Nullable_0 = ((this.Inventory_0.Stash != null) ? this.Inventory_0.Stash.Id : null);
		MongoID? nullable_;
		if (this.Inventory_0.QuestRaidItems == null)
		{
			nullable_ = null;
		}
		else
		{
			StashItemClass questRaidItems = this.Inventory_0.QuestRaidItems;
			nullable_ = ((questRaidItems != null) ? questRaidItems.Id : null);
		}
		this.Nullable_1 = nullable_;
		MongoID? nullable_2;
		if (this.Inventory_0.QuestStashItems == null)
		{
			nullable_2 = null;
		}
		else
		{
			StashItemClass questStashItems = this.Inventory_0.QuestStashItems;
			nullable_2 = ((questStashItems != null) ? questStashItems.Id : null);
		}
		this.Nullable_2 = nullable_2;
		MongoID? nullable_3;
		if (this.Inventory_0.SortingTable == null)
		{
			nullable_3 = null;
		}
		else
		{
			SortingTableItemClass sortingTable = this.Inventory_0.SortingTable;
			nullable_3 = ((sortingTable != null) ? sortingTable.Id : null);
		}
		this.Nullable_3 = nullable_3;
		MongoID? nullable_4;
		if (this.Inventory_0.HideoutCustomizationStash == null)
		{
			nullable_4 = null;
		}
		else
		{
			CompoundItem hideoutCustomizationStash = this.Inventory_0.HideoutCustomizationStash;
			nullable_4 = ((hideoutCustomizationStash != null) ? hideoutCustomizationStash.Id : null);
		}
		this.Nullable_4 = nullable_4;
		List<Item> list = new List<Item>
		{
			this.Inventory_0.Equipment,
			this.Inventory_0.Stash,
			this.Inventory_0.QuestRaidItems,
			this.Inventory_0.QuestStashItems,
			this.Inventory_0.SortingTable,
			this.Inventory_0.HideoutCustomizationStash
		};
		if (this.Inventory_0.HideoutAreaStashes != null)
		{
			this.Dictionary_0 = this.Inventory_0.HideoutAreaStashes.ToDictionary(new Func<KeyValuePair<EAreaType, CompoundItem>, EAreaType>(EFTInventoryClass.Class1199.class1199_0.method_4), new Func<KeyValuePair<EAreaType, CompoundItem>, MongoID>(EFTInventoryClass.Class1199.class1199_0.method_5));
			list.AddRange(this.Inventory_0.HideoutAreaStashes.Values);
		}
		IEnumerable<Item> rootItems = list.Where(new Func<Item, bool>(EFTInventoryClass.Class1199.class1199_0.method_6));
		this.Gclass1390_0 = Singleton<ItemFactoryClass>.Instance.TreeToFlatItems(rootItems);
	}

	// Token: 0x04006C4E RID: 27726
	[GAttribute31]
	[JsonProperty("items")]
	public FlatItemsDataClass[] Gclass1390_0;

	// Token: 0x04006C4F RID: 27727
	[GAttribute31]
	[JsonProperty("equipment")]
	public MongoID MongoID_0;

	// Token: 0x04006C50 RID: 27728
	[DefaultValue(null)]
	[GAttribute31]
	[JsonProperty(PropertyName = "stash", NullValueHandling = NullValueHandling.Ignore)]
	public MongoID? Nullable_0;

	// Token: 0x04006C51 RID: 27729
	[DefaultValue(null)]
	[GAttribute31]
	[JsonProperty(PropertyName = "questRaidItems", NullValueHandling = NullValueHandling.Ignore)]
	public MongoID? Nullable_1;

	// Token: 0x04006C52 RID: 27730
	[DefaultValue(null)]
	[GAttribute31]
	[JsonProperty(PropertyName = "questStashItems", NullValueHandling = NullValueHandling.Ignore)]
	public MongoID? Nullable_2;

	// Token: 0x04006C53 RID: 27731
	[DefaultValue(null)]
	[GAttribute31]
	[JsonProperty(PropertyName = "sortingTable", NullValueHandling = NullValueHandling.Ignore)]
	public MongoID? Nullable_3;

	// Token: 0x04006C54 RID: 27732
	[DefaultValue(null)]
	[GAttribute31]
	[JsonProperty("hideoutAreaStashes", NullValueHandling = NullValueHandling.Ignore)]
	public Dictionary<EAreaType, MongoID> Dictionary_0;

	// Token: 0x04006C55 RID: 27733
	[JsonProperty("fastPanel")]
	public Dictionary<EBoundItem, MongoID> FastAccess = new Dictionary<EBoundItem, MongoID>();

	// Token: 0x04006C56 RID: 27734
	[JsonProperty("favoriteItems")]
	public List<MongoID> FavoriteItemsStorage = new List<MongoID>();

	// Token: 0x04006C57 RID: 27735
	[DefaultValue(null)]
	[GAttribute31]
	[JsonProperty(PropertyName = "hideoutCustomizationStashId", NullValueHandling = NullValueHandling.Ignore)]
	public MongoID? Nullable_4;

	// Token: 0x04006C58 RID: 27736
	[JsonIgnore]
	public bool CheckInventoryHash;

	// Token: 0x04006C59 RID: 27737
	[JsonIgnore]
	public Dictionary<MongoID, int> DiscardLimits = new Dictionary<MongoID, int>();

	// Token: 0x04006C5A RID: 27738
	[NonSerialized]
	public InventoryDescriptorClass InventoryDescriptorClass;

	// Token: 0x04006C5B RID: 27739
	[NonSerialized]
	public InventoryDescriptorClass InventoryDescriptorClass_1;

	// Token: 0x04006C5C RID: 27740
	[NonSerialized]
	public InventoryDescriptorClass InventoryDescriptorClass_2;

	// Token: 0x04006C5D RID: 27741
	[NonSerialized]
	public InventoryDescriptorClass InventoryDescriptorClass_3;

	// Token: 0x04006C5E RID: 27742
	[NonSerialized]
	public InventoryDescriptorClass InventoryDescriptorClass_4;

	// Token: 0x04006C5F RID: 27743
	[NonSerialized]
	public InventoryDescriptorClass InventoryDescriptorClass_5;

	// Token: 0x04006C60 RID: 27744
	[NonSerialized]
	public Dictionary<EAreaType, InventoryDescriptorClass> Dictionary_1;

	// Token: 0x04006C61 RID: 27745
	[NonSerialized]
	public Inventory Inventory_0;

	// Token: 0x04006C62 RID: 27746
	[NonSerialized]
	public ISearchController IsearchController_0;

	// Token: 0x04006C63 RID: 27747
	[NonSerialized]
	public List<Error> List_0;

	// Token: 0x0200297B RID: 10619
	[CompilerGenerated]
	[Serializable]
	public class Class1199
	{
		// Token: 0x060122F2 RID: 74482 RVA: 0x0023DD3B File Offset: 0x0023BF3B
		public EBoundItem method_0(KeyValuePair<EBoundItem, Item> boundItem)
		{
			return boundItem.Key;
		}

		// Token: 0x060122F3 RID: 74483 RVA: 0x0023DD44 File Offset: 0x0023BF44
		public MongoID method_1(KeyValuePair<EBoundItem, Item> boundItem)
		{
			return boundItem.Value.Id;
		}

		// Token: 0x060122F4 RID: 74484 RVA: 0x0023DD57 File Offset: 0x0023BF57
		public MongoID method_2(KeyValuePair<MongoID, int> limit)
		{
			return limit.Key;
		}

		// Token: 0x060122F5 RID: 74485 RVA: 0x0023DD60 File Offset: 0x0023BF60
		public int method_3(KeyValuePair<MongoID, int> limit)
		{
			return limit.Value;
		}

		// Token: 0x060122F6 RID: 74486 RVA: 0x0023DD69 File Offset: 0x0023BF69
		public EAreaType method_4(KeyValuePair<EAreaType, CompoundItem> pair)
		{
			return pair.Key;
		}

		// Token: 0x060122F7 RID: 74487 RVA: 0x0023DD72 File Offset: 0x0023BF72
		public MongoID method_5(KeyValuePair<EAreaType, CompoundItem> pair)
		{
			return new MongoID(pair.Value.Id);
		}

		// Token: 0x060122F8 RID: 74488 RVA: 0x0023DD85 File Offset: 0x0023BF85
		public bool method_6(Item container)
		{
			return container != null;
		}

		// Token: 0x0400ED4A RID: 60746
		public static readonly EFTInventoryClass.Class1199 class1199_0 = new EFTInventoryClass.Class1199();

		// Token: 0x0400ED4B RID: 60747
		public static Func<KeyValuePair<EBoundItem, Item>, EBoundItem> func_0;

		// Token: 0x0400ED4C RID: 60748
		public static Func<KeyValuePair<EBoundItem, Item>, MongoID> func_1;

		// Token: 0x0400ED4D RID: 60749
		public static Func<KeyValuePair<MongoID, int>, MongoID> func_2;

		// Token: 0x0400ED4E RID: 60750
		public static Func<KeyValuePair<MongoID, int>, int> func_3;

		// Token: 0x0400ED4F RID: 60751
		public static Func<KeyValuePair<EAreaType, CompoundItem>, EAreaType> func_4;

		// Token: 0x0400ED50 RID: 60752
		public static Func<KeyValuePair<EAreaType, CompoundItem>, MongoID> func_5;

		// Token: 0x0400ED51 RID: 60753
		public static Func<Item, bool> func_6;
	}
}
