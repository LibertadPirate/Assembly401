using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001029 RID: 4137
public class ItemFactoryClass
{
	// Token: 0x1700130A RID: 4874
	// (get) Token: 0x0600801E RID: 32798 RVA: 0x001CD4B0 File Offset: 0x001CB6B0
	// (set) Token: 0x0600801F RID: 32799 RVA: 0x001CD4B8 File Offset: 0x001CB6B8
	public GClass1405[] SavedPresets { get; set; }

	// Token: 0x1700130B RID: 4875
	// (get) Token: 0x06008020 RID: 32800 RVA: 0x001CD4C1 File Offset: 0x001CB6C1
	public MongoID MongoID_0
	{
		get
		{
			MongoID mongoID_0_ = this.MongoID_0_1;
			this.MongoID_0_1 = this.MongoID_0_1.Next();
			return mongoID_0_;
		}
	}

	// Token: 0x06008021 RID: 32801 RVA: 0x0047721C File Offset: 0x0047541C
	public ItemFactoryClass(GClass1408 itemTemplates)
	{
		this.ItemTemplates = itemTemplates;
		using (Dictionary<MongoID, ItemTemplate>.Enumerator enumerator = this.ItemTemplates.GetEnumerator())
		{
			IL_10B:
			while (enumerator.MoveNext())
			{
				KeyValuePair<MongoID, ItemTemplate> keyValuePair = enumerator.Current;
				MongoID mongoID;
				ItemTemplate itemTemplate;
				keyValuePair.Deconstruct(out mongoID, out itemTemplate);
				MongoID mongoID2 = mongoID;
				ItemTemplate itemTemplate2 = itemTemplate;
				int discardLimit = itemTemplate2.DiscardLimit;
				if (discardLimit >= 0)
				{
					ItemTemplate itemTemplate3 = itemTemplate2;
					while (itemTemplate3.ParentId != null)
					{
						itemTemplate3 = this.ItemTemplates[itemTemplate3.ParentId.Value];
						if (itemTemplate3.DiscardLimit == discardLimit)
						{
							IL_F5:
							if (itemTemplate2._type == NodeType.Item)
							{
								this.Dictionary_1[mongoID2] = discardLimit;
								goto IL_10B;
							}
							goto IL_10B;
						}
					}
					Debug.Log(string.Format("<color=blue>Discard Limit: {0} - {1}</color> type: {2} ({3})", new object[]
					{
						itemTemplate2._name,
						discardLimit,
						itemTemplate2._type,
						mongoID2
					}));
					goto IL_F5;
				}
			}
		}
	}

	// Token: 0x06008022 RID: 32802 RVA: 0x001CD4DA File Offset: 0x001CB6DA
	public IEnumerable<Type> GetFilterTypes(MongoID[] filters)
	{
		return filters.Select(new Func<MongoID, Type>(this.method_4));
	}

	// Token: 0x06008023 RID: 32803 RVA: 0x00477360 File Offset: 0x00475560
	public Dictionary<MongoID, int> GetDiscardLimits()
	{
		if (!Singleton<BackendConfigSettingsClass>.Instance.DiscardLimitsEnabled)
		{
			return new Dictionary<MongoID, int>();
		}
		return this.Dictionary_1.ToDictionary(new Func<KeyValuePair<MongoID, int>, MongoID>(ItemFactoryClass.Class1194.class1194_0.method_0), new Func<KeyValuePair<MongoID, int>, int>(ItemFactoryClass.Class1194.class1194_0.method_1));
	}

	// Token: 0x06008024 RID: 32804 RVA: 0x001CD4EE File Offset: 0x001CB6EE
	public IEnumerable<Item> method_0(FlatItemsDataClass[] flatItems)
	{
		ItemFactoryClass.Class1198 @class = new ItemFactoryClass.Class1198(-2);
		@class.ItemFactoryClass = this;
		@class.gclass1390_1 = flatItems;
		return @class;
	}

	// Token: 0x06008025 RID: 32805 RVA: 0x004773C8 File Offset: 0x004755C8
	public Item CreateItem(string itemId, string templateId, [CanBeNull] GClass846 itemDiff)
	{
		ItemTemplate itemTemplate;
		if (!this.ItemTemplates.TryGetValue(templateId, out itemTemplate))
		{
			throw new Exception(string.Concat(new string[]
			{
				"Cannot find template with id \"",
				templateId,
				"\" for item \"",
				itemId,
				"\""
			}));
		}
		MongoID? mongoID = (itemTemplate._type == NodeType.Node) ? new MongoID?(itemTemplate._id) : itemTemplate.ParentId;
		Dictionary<string, Func<string, object, Item>> itemConstructors = TemplateIdToObjectMappingsClass.ItemConstructors;
		MongoID? mongoID2 = mongoID;
		Item item = itemConstructors[(mongoID2 != null) ? mongoID2.GetValueOrDefault() : null](itemId, itemTemplate);
		if (itemDiff != null)
		{
			item = GClass1911.CreateItem(item, itemDiff);
		}
		return item;
	}

	// Token: 0x06008026 RID: 32806 RVA: 0x00477470 File Offset: 0x00475670
	public StashItemClass CreateFakeStash(MongoID? stashId = null)
	{
		return (StashItemClass)this.CreateItem(stashId ?? this.MongoID_0, "566abbc34bdc2d92178b4576", null);
	}

	// Token: 0x06008027 RID: 32807 RVA: 0x004774B0 File Offset: 0x004756B0
	[CanBeNull]
	public GClass846 GetDiff(Item item)
	{
		Dictionary<string, object> itemProperties = GClass1911.GetItemProperties(item);
		if (itemProperties.Count != 0)
		{
			return itemProperties.ToUnparsedData(Array.Empty<JsonConverter>());
		}
		return null;
	}

	// Token: 0x06008028 RID: 32808 RVA: 0x004774DC File Offset: 0x004756DC
	public void SetItemPresets(GClass1405[] itemPresets)
	{
		this.SavedPresets = itemPresets;
		this.Dictionary_0 = new Dictionary<MongoID, Item>();
		this.List_0 = new List<ItemFactoryClass.Class1193>();
		foreach (GClass1405 gclass in itemPresets)
		{
			if (gclass.Encyclopedia == null || gclass.ChangeWeaponName)
			{
				this.List_0.Add(new ItemFactoryClass.Class1193(gclass.Item, gclass.Children, gclass.Id));
			}
			if (gclass.Encyclopedia != null)
			{
				if (this.Dictionary_0.ContainsKey(gclass.Encyclopedia))
				{
					Debug.LogError("Item presets is already contains key: " + gclass.Encyclopedia);
				}
				else
				{
					this.Dictionary_0.Add(gclass.Encyclopedia, gclass.Item);
				}
			}
		}
	}

	// Token: 0x06008029 RID: 32809 RVA: 0x004775A8 File Offset: 0x004757A8
	public string BriefItemName(Item item, string defaultName)
	{
		Weapon weapon = item as Weapon;
		if (weapon == null)
		{
			return defaultName;
		}
		if (this.Dictionary_2.ContainsKey(weapon.Id + defaultName))
		{
			ItemFactoryClass.Struct306 @struct = this.Dictionary_2[weapon.Id + defaultName];
			if (@struct.Version == weapon.GetModsHashSumWithoutMag())
			{
				return @struct.BriefName;
			}
			this.Dictionary_2.Remove(weapon.Id + defaultName);
		}
		string text = this.method_1(weapon);
		if (!string.IsNullOrEmpty(text))
		{
			ItemFactoryClass.Struct306 value = new ItemFactoryClass.Struct306(weapon.GetModsHashSumWithoutMag(), defaultName, text);
			this.Dictionary_2.Add(weapon.Id + defaultName, value);
			return value.BriefName;
		}
		string text2 = this.method_2(weapon);
		if (!string.IsNullOrEmpty(text2))
		{
			ItemFactoryClass.Struct306 value2 = new ItemFactoryClass.Struct306(weapon.GetModsHashSumWithoutMag(), defaultName, text2);
			this.Dictionary_2.Add(weapon.Id + defaultName, value2);
			return value2.BriefName;
		}
		return defaultName;
	}

	// Token: 0x0600802A RID: 32810 RVA: 0x004776A4 File Offset: 0x004758A4
	public void RemoveCachedItemName(string name)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, ItemFactoryClass.Struct306> keyValuePair in this.Dictionary_2)
		{
			if (keyValuePair.Value.FoundName == name)
			{
				list.Add(keyValuePair.Key);
			}
		}
		foreach (string key in list)
		{
			this.Dictionary_2.Remove(key);
		}
	}

	// Token: 0x0600802B RID: 32811 RVA: 0x00477760 File Offset: 0x00475960
	public string method_1(Weapon weapon)
	{
		string result = string.Empty;
		WeaponBuildsStorageClass weaponBuildsStorageClass = this.WeaponBuildsStorageClass;
		WeaponBuildClass weaponBuildClass = (weaponBuildsStorageClass != null) ? weaponBuildsStorageClass.FindBuild(weapon) : null;
		if (weaponBuildClass != null)
		{
			result = weaponBuildClass.ItemIconName;
		}
		return result;
	}

	// Token: 0x0600802C RID: 32812 RVA: 0x00477794 File Offset: 0x00475994
	public string method_2(Weapon weapon)
	{
		ItemFactoryClass.Class1195 @class = new ItemFactoryClass.Class1195();
		@class.itemNamesSet = weapon.AllSlots.Where(new Func<Slot, bool>(ItemFactoryClass.Class1194.class1194_0.method_2)).Select(new Func<Slot, MongoID>(ItemFactoryClass.Class1194.class1194_0.method_3)).Append(weapon.TemplateId).Distinct<MongoID>().ToList<MongoID>();
		string result = string.Empty;
		foreach (ItemFactoryClass.Class1193 class2 in this.List_0)
		{
			IEnumerable<MongoID> children = class2.Children;
			Func<MongoID, bool> predicate;
			if ((predicate = @class.func_0) == null)
			{
				predicate = (@class.func_0 = new Func<MongoID, bool>(@class.method_0));
			}
			if (children.All(predicate))
			{
				result = class2.Name.Localized(null);
				break;
			}
		}
		return result;
	}

	// Token: 0x0600802D RID: 32813 RVA: 0x001CD505 File Offset: 0x001CB705
	public void SetWeaponBuildsStorage(WeaponBuildsStorageClass storage)
	{
		this.WeaponBuildsStorageClass = storage;
	}

	// Token: 0x0600802E RID: 32814 RVA: 0x00477894 File Offset: 0x00475A94
	public Item GetHideoutSchemeItem(MongoID templateId, string id, EOwnerType ownerType, bool spawnedInSession)
	{
		Item presetItem = this.GetPresetItem(templateId);
		TraderControllerClass traderControllerClass = new TraderControllerClass(presetItem, id, "Hideout item controller", false, ownerType);
		presetItem.CurrentAddress = traderControllerClass.CreateItemAddress();
		presetItem.SpawnedInSession = spawnedInSession;
		return presetItem;
	}

	// Token: 0x0600802F RID: 32815 RVA: 0x004778D0 File Offset: 0x00475AD0
	public Item GetPresetItem(string templateId)
	{
		Item originalItem;
		if (!this.Dictionary_0.TryGetValue(templateId, out originalItem))
		{
			return this.CreateItem(this.MongoID_0, templateId, null);
		}
		return originalItem.CloneItem(null);
	}

	// Token: 0x06008030 RID: 32816 RVA: 0x001CD50E File Offset: 0x001CB70E
	public IEnumerable<Item> CreateAllItemsEver()
	{
		return this.ItemTemplates.Where(new Func<KeyValuePair<MongoID, ItemTemplate>, bool>(ItemFactoryClass.Class1194.class1194_0.method_4)).Select(new Func<KeyValuePair<MongoID, ItemTemplate>, Item>(this.method_5));
	}

	// Token: 0x06008031 RID: 32817 RVA: 0x00477910 File Offset: 0x00475B10
	public Item method_3(MongoID templateId)
	{
		Item item = this.CreateItem(this.MongoID_0, templateId, null);
		CompoundItem compoundItem = item as CompoundItem;
		if (compoundItem == null)
		{
			return item;
		}
		foreach (Slot slot in compoundItem.Slots)
		{
			if (!slot.Filters.All(new Func<ItemFilter, bool>(ItemFactoryClass.Class1194.class1194_0.method_5)))
			{
				ItemFilter itemFilter = slot.Filters.FirstOrDefault(new Func<ItemFilter, bool>(ItemFactoryClass.Class1194.class1194_0.method_6));
				MongoID? mongoID = (itemFilter != null) ? itemFilter.Plate : null;
				if (mongoID != null)
				{
					Item item2 = this.CreateItem(this.MongoID_0, mongoID.Value, null);
					GStruct154<GClass3414> gstruct = slot.AddWithoutRestrictions(item2);
					if (gstruct.Failed)
					{
						Debug.LogError(gstruct.Error);
					}
				}
			}
		}
		return compoundItem;
	}

	// Token: 0x06008032 RID: 32818 RVA: 0x00477A20 File Offset: 0x00475C20
	public Item[] CreateAllModsEver()
	{
		return this.ItemTemplates.Where(new Func<KeyValuePair<MongoID, ItemTemplate>, bool>(ItemFactoryClass.Class1194.class1194_0.method_7)).Where(new Func<KeyValuePair<MongoID, ItemTemplate>, bool>(ItemFactoryClass.Class1194.class1194_0.method_8)).Select(new Func<KeyValuePair<MongoID, ItemTemplate>, Item>(this.method_6)).ToArray<Item>();
	}

	// Token: 0x06008033 RID: 32819 RVA: 0x00477A94 File Offset: 0x00475C94
	public StashItemClass FlatItemsToStash(FlatItemsDataClass[] flatItems)
	{
		if (flatItems == null)
		{
			return null;
		}
		StashItemClass stashItemClass = this.CreateFakeStash(null);
		StashGridClass stashGridClass = new StashGridClass("fakeStashGrid", 20, 1, true, Array.Empty<ItemFilter>(), stashItemClass);
		stashItemClass.Grids[0] = stashGridClass;
		foreach (FlatItemsDataClass flatItemsDataClass in flatItems)
		{
			if (flatItemsDataClass.parentId == null)
			{
				flatItemsDataClass.parentId = stashItemClass.Id;
				flatItemsDataClass.slotId = stashGridClass.ID;
			}
		}
		this.FlatItemsToTree(flatItems, false, new Dictionary<string, Item>
		{
			{
				stashItemClass.Id,
				stashItemClass
			}
		});
		return stashItemClass;
	}

	// Token: 0x06008034 RID: 32820 RVA: 0x00477B38 File Offset: 0x00475D38
	public ItemFactoryClass.GStruct181 FlatItemsToTree(FlatItemsDataClass[] flatItems, bool silentMode = false, Dictionary<string, Item> preexistingItems = null)
	{
		List<Error> list = new List<Error>();
		Dictionary<string, Item> dictionary = this.method_0(flatItems).ToDictionary(new Func<Item, string>(ItemFactoryClass.Class1194.class1194_0.method_9));
		if (preexistingItems != null)
		{
			foreach (KeyValuePair<string, Item> keyValuePair in preexistingItems)
			{
				dictionary[keyValuePair.Key] = keyValuePair.Value;
			}
		}
		Dictionary<string, Dictionary<string, EFT.InventoryLogic.IContainer>> dictionary2 = dictionary.Values.OfType<GClass3248>().ToDictionary(new Func<GClass3248, string>(ItemFactoryClass.Class1194.class1194_0.method_10), new Func<GClass3248, Dictionary<string, EFT.InventoryLogic.IContainer>>(ItemFactoryClass.Class1194.class1194_0.method_11));
		HashSet<StashGridClass> hashSet = new HashSet<StashGridClass>();
		HashSet<StackSlot> hashSet2 = new HashSet<StackSlot>();
		foreach (FlatItemsDataClass flatItemsDataClass in flatItems.Where(new Func<FlatItemsDataClass, bool>(this.method_7)).OrderBy(new Func<FlatItemsDataClass, bool>(this.method_8)))
		{
			Dictionary<string, EFT.InventoryLogic.IContainer> dictionary3;
			EFT.InventoryLogic.IContainer container;
			Item item;
			if (!dictionary2.TryGetValue(flatItemsDataClass.parentId.Value, out dictionary3))
			{
				list.Add(new ItemFactoryClass.GClass1535(flatItemsDataClass));
			}
			else if (!dictionary3.TryGetValue(flatItemsDataClass.slotId, out container))
			{
				list.Add(new ItemFactoryClass.GClass1536(flatItemsDataClass));
			}
			else if (!dictionary.TryGetValue(flatItemsDataClass._id, out item))
			{
				Debug.LogErrorFormat("There is no deserializedItems for {0}", new object[]
				{
					flatItemsDataClass._id
				});
			}
			else
			{
				try
				{
					Error error = null;
					EFT.InventoryLogic.IContainer container2 = container;
					StashGridClass stashGridClass = container2 as StashGridClass;
					if (stashGridClass == null)
					{
						Slot slot = container2 as Slot;
						if (slot == null)
						{
							StackSlot stackSlot = container2 as StackSlot;
							if (stackSlot != null)
							{
								AmmoItemClass ammoItemClass = item as AmmoItemClass;
								if (ammoItemClass != null)
								{
									stackSlot.AddAtPosition(ammoItemClass, GClass1911.CreateItemLocation<int>(flatItemsDataClass.location));
									hashSet2.Add(stackSlot);
									goto IL_255;
								}
							}
							throw new Exception("Inventory configuration error");
						}
						error = slot.AddWithoutRestrictions(item).Error;
					}
					else
					{
						hashSet.Add(stashGridClass);
						LocationInGrid location = (flatItemsDataClass.location != null) ? GClass1911.CreateItemLocation<LocationInGrid>(flatItemsDataClass.location) : stashGridClass.FindFreeSpace(item);
						error = stashGridClass.AddItemWithoutRestrictions(item, location).Error;
					}
					IL_255:
					if (error != null)
					{
						list.Add(error);
					}
				}
				catch (Exception ex)
				{
					string[] array = new string[6];
					array[0] = "Could not add ";
					int num = 1;
					Item item2 = item;
					array[num] = ((item2 != null) ? item2.ToString() : null);
					array[2] = " to ";
					int num2 = 3;
					EFT.InventoryLogic.IContainer container3 = container;
					array[num2] = ((container3 != null) ? container3.ToString() : null);
					array[4] = ". Reason: ";
					int num3 = 5;
					Exception ex2 = ex;
					array[num3] = ((ex2 != null) ? ex2.ToString() : null);
					Debug.LogError(string.Concat(array));
				}
			}
		}
		foreach (StackSlot stackSlot2 in hashSet2)
		{
			GStruct155 gstruct = stackSlot2.FinalizeDeserialization();
			if (gstruct.Failed)
			{
				list.Add(gstruct.Error);
			}
		}
		foreach (StashGridClass stashGridClass2 in hashSet)
		{
			stashGridClass2.RevalidateSpaceBuffer();
		}
		if (!silentMode)
		{
			foreach (Error error2 in list)
			{
				string str = "Item deserialization error: ";
				Error error3 = error2;
				Debug.LogError(str + ((error3 != null) ? error3.ToString() : null));
			}
		}
		return new ItemFactoryClass.GStruct181
		{
			Items = dictionary,
			DeserializationErrors = list
		};
	}

	// Token: 0x06008035 RID: 32821 RVA: 0x00477F98 File Offset: 0x00476198
	public FlatItemsDataClass[] TreeToFlatItems(IEnumerable<Item> rootItems)
	{
		Item[] source = rootItems.ToArray<Item>();
		IEnumerable<FlatItemsDataClass> first = source.Select(new Func<Item, FlatItemsDataClass>(this.method_9));
		IEnumerable<FlatItemsDataClass> second = source.OfType<GClass3248>().Flatten(new Func<GClass3248, IEnumerable<GClass3248>>(ItemFactoryClass.Class1194.class1194_0.method_14)).SelectMany(new Func<GClass3248, IEnumerable<FlatItemsDataClass>>(this.method_10));
		return first.Concat(second).ToArray<FlatItemsDataClass>();
	}

	// Token: 0x06008036 RID: 32822 RVA: 0x001CD54B File Offset: 0x001CB74B
	public FlatItemsDataClass[] TreeToFlatItems(params Item[] rootItems)
	{
		return this.TreeToFlatItems(rootItems);
	}

	// Token: 0x06008037 RID: 32823 RVA: 0x00478008 File Offset: 0x00476208
	public static void LogErrors(List<Error> errors, string caption)
	{
		if (errors.Count == 0)
		{
			return;
		}
		Debug.LogError(string.Format("{0} errors encountered while deserializing {1}", errors.Count, caption));
		foreach (Error message in errors)
		{
			Debug.LogError(message);
		}
	}

	// Token: 0x06008039 RID: 32825 RVA: 0x00478078 File Offset: 0x00476278
	[CompilerGenerated]
	public Type method_4(MongoID node)
	{
		Type result;
		if (TemplateIdToObjectMappingsClass.TypeTable.TryGetValue(node, out result))
		{
			return result;
		}
		ItemTemplate itemTemplate;
		if (!this.ItemTemplates.TryGetValue(node, out itemTemplate))
		{
			return null;
		}
		Dictionary<string, Type> typeTable = TemplateIdToObjectMappingsClass.TypeTable;
		MongoID? parentId = itemTemplate.ParentId;
		return typeTable[(parentId != null) ? parentId.GetValueOrDefault() : null];
	}

	// Token: 0x0600803A RID: 32826 RVA: 0x001CD565 File Offset: 0x001CB765
	[CompilerGenerated]
	public Item method_5(KeyValuePair<MongoID, ItemTemplate> x)
	{
		return this.method_3(x.Key);
	}

	// Token: 0x0600803B RID: 32827 RVA: 0x001CD574 File Offset: 0x001CB774
	[CompilerGenerated]
	public Item method_6(KeyValuePair<MongoID, ItemTemplate> x)
	{
		return this.CreateItem(this.MongoID_0, x.Key, null);
	}

	// Token: 0x0600803C RID: 32828 RVA: 0x004780D8 File Offset: 0x004762D8
	[CompilerGenerated]
	public bool method_7(FlatItemsDataClass x)
	{
		return x.parentId != null && !x.parentId.Value.Equals("6050cac987d3f925bf016837") && this.ItemTemplates.ContainsKey(x._tpl);
	}

	// Token: 0x0600803D RID: 32829 RVA: 0x001CD594 File Offset: 0x001CB794
	[CompilerGenerated]
	public bool method_8(FlatItemsDataClass x)
	{
		return this.ItemTemplates[x._tpl] is WeaponTemplate;
	}

	// Token: 0x0600803E RID: 32830 RVA: 0x001CD5AF File Offset: 0x001CB7AF
	[CompilerGenerated]
	public FlatItemsDataClass method_9(Item item)
	{
		return new FlatItemsDataClass
		{
			_id = item.Id,
			_tpl = item.TemplateId,
			upd = this.GetDiff(item)
		};
	}

	// Token: 0x0600803F RID: 32831 RVA: 0x00478124 File Offset: 0x00476324
	[CompilerGenerated]
	public IEnumerable<FlatItemsDataClass> method_10(GClass3248 collection)
	{
		ItemFactoryClass.Class1196 @class = new ItemFactoryClass.Class1196();
		@class.ItemFactoryClass = this;
		@class.collection = collection;
		return @class.collection.Containers.SelectMany(new Func<EFT.InventoryLogic.IContainer, IEnumerable<FlatItemsDataClass>>(@class.method_0));
	}

	// Token: 0x04006C43 RID: 27715
	public static readonly MongoID UNKNOWN_TEMPLATE_ID = new MongoID("FFFFFFFFFFFFFFFFFFFFFFFF");

	// Token: 0x04006C44 RID: 27716
	public const string OBSERVED_PLAYER_TEMP_CONTAINER_NAME = "TempObservedContainer";

	// Token: 0x04006C45 RID: 27717
	[NonSerialized]
	public const string String_0 = "6050cac987d3f925bf016837";

	// Token: 0x04006C46 RID: 27718
	public readonly GClass1408 ItemTemplates;

	// Token: 0x04006C47 RID: 27719
	[CompilerGenerated]
	[NonSerialized]
	public GClass1405[] Gclass1405_0;

	// Token: 0x04006C48 RID: 27720
	[NonSerialized]
	public Dictionary<MongoID, Item> Dictionary_0;

	// Token: 0x04006C49 RID: 27721
	[NonSerialized]
	public List<ItemFactoryClass.Class1193> List_0 = new List<ItemFactoryClass.Class1193>();

	// Token: 0x04006C4A RID: 27722
	[NonSerialized]
	public Dictionary<MongoID, int> Dictionary_1 = new Dictionary<MongoID, int>();

	// Token: 0x04006C4B RID: 27723
	[NonSerialized]
	public Dictionary<string, ItemFactoryClass.Struct306> Dictionary_2 = new Dictionary<string, ItemFactoryClass.Struct306>();

	// Token: 0x04006C4C RID: 27724
	[NonSerialized]
	public WeaponBuildsStorageClass WeaponBuildsStorageClass;

	// Token: 0x04006C4D RID: 27725
	[NonSerialized]
	public MongoID MongoID_0_1 = MongoID.Generate(true);

	// Token: 0x02002971 RID: 10609
	public readonly struct Struct306
	{
		// Token: 0x17002F47 RID: 12103
		// (get) Token: 0x060122C8 RID: 74440 RVA: 0x0023DB46 File Offset: 0x0023BD46
		public string BriefName
		{
			get
			{
				return this.WeaponName + " " + this.FoundName.SubstringIfNecessary(30);
			}
		}

		// Token: 0x060122C9 RID: 74441 RVA: 0x0023DB65 File Offset: 0x0023BD65
		public Struct306(int version, string weaponName, string foundName)
		{
			this.Version = version;
			this.WeaponName = weaponName;
			this.FoundName = foundName;
		}

		// Token: 0x0400ED1F RID: 60703
		[NonSerialized]
		public const int Int_0 = 30;

		// Token: 0x0400ED20 RID: 60704
		public readonly int Version;

		// Token: 0x0400ED21 RID: 60705
		public readonly string WeaponName;

		// Token: 0x0400ED22 RID: 60706
		public readonly string FoundName;
	}

	// Token: 0x02002972 RID: 10610
	public class Class1193
	{
		// Token: 0x060122CA RID: 74442 RVA: 0x0023DB7C File Offset: 0x0023BD7C
		public Class1193(Item item, MongoID[] children, string name)
		{
			this.Item = item;
			this.Children = children;
			this.Name = name;
		}

		// Token: 0x0400ED23 RID: 60707
		public readonly Item Item;

		// Token: 0x0400ED24 RID: 60708
		public readonly MongoID[] Children;

		// Token: 0x0400ED25 RID: 60709
		public readonly string Name;
	}

	// Token: 0x02002973 RID: 10611
	public struct GStruct181
	{
		// Token: 0x0400ED26 RID: 60710
		public Dictionary<string, Item> Items;

		// Token: 0x0400ED27 RID: 60711
		public List<Error> DeserializationErrors;
	}

	// Token: 0x02002974 RID: 10612
	public class GClass1535 : Error
	{
		// Token: 0x060122CB RID: 74443 RVA: 0x0023DB99 File Offset: 0x0023BD99
		public GClass1535(FlatItemsDataClass flatItem)
		{
			this.FlatItemsDataClass = flatItem;
		}

		// Token: 0x060122CC RID: 74444 RVA: 0x0023DBA8 File Offset: 0x0023BDA8
		public override string ToString()
		{
			return string.Format("No parent with id {0} found for item {1}", this.FlatItemsDataClass.parentId, this.FlatItemsDataClass._id);
		}

		// Token: 0x0400ED28 RID: 60712
		[NonSerialized]
		public FlatItemsDataClass FlatItemsDataClass;
	}

	// Token: 0x02002975 RID: 10613
	public class GClass1536 : Error
	{
		// Token: 0x060122CD RID: 74445 RVA: 0x0023DBD4 File Offset: 0x0023BDD4
		public GClass1536(FlatItemsDataClass flatItem)
		{
			this.FlatItemsDataClass = flatItem;
		}

		// Token: 0x060122CE RID: 74446 RVA: 0x0067F168 File Offset: 0x0067D368
		public override string ToString()
		{
			return string.Format("No slot with id {0} found in {1} for item {2}", this.FlatItemsDataClass.slotId, (this.FlatItemsDataClass._tpl + " Name").Localized(null), this.FlatItemsDataClass._id);
		}

		// Token: 0x0400ED29 RID: 60713
		[NonSerialized]
		public FlatItemsDataClass FlatItemsDataClass;
	}

	// Token: 0x02002976 RID: 10614
	[CompilerGenerated]
	[Serializable]
	public class Class1194
	{
		// Token: 0x060122D1 RID: 74449 RVA: 0x0023DBF7 File Offset: 0x0023BDF7
		public MongoID method_0(KeyValuePair<MongoID, int> limits)
		{
			return limits.Key;
		}

		// Token: 0x060122D2 RID: 74450 RVA: 0x0023DC00 File Offset: 0x0023BE00
		public int method_1(KeyValuePair<MongoID, int> limits)
		{
			return limits.Value;
		}

		// Token: 0x060122D3 RID: 74451 RVA: 0x0023DC09 File Offset: 0x0023BE09
		public bool method_2(Slot x)
		{
			return x.ContainedItem != null;
		}

		// Token: 0x060122D4 RID: 74452 RVA: 0x0023DC14 File Offset: 0x0023BE14
		public MongoID method_3(Slot x)
		{
			return x.ContainedItem.TemplateId;
		}

		// Token: 0x060122D5 RID: 74453 RVA: 0x0023DC21 File Offset: 0x0023BE21
		public bool method_4(KeyValuePair<MongoID, ItemTemplate> x)
		{
			return x.Value._type == NodeType.Item;
		}

		// Token: 0x060122D6 RID: 74454 RVA: 0x0023DC32 File Offset: 0x0023BE32
		public bool method_5(ItemFilter filter)
		{
			return !filter.locked;
		}

		// Token: 0x060122D7 RID: 74455 RVA: 0x0023DC3D File Offset: 0x0023BE3D
		public bool method_6(ItemFilter filter)
		{
			return filter.Plate != null;
		}

		// Token: 0x060122D8 RID: 74456 RVA: 0x0023DC4A File Offset: 0x0023BE4A
		public bool method_7(KeyValuePair<MongoID, ItemTemplate> x)
		{
			return x.Value is ModTemplate;
		}

		// Token: 0x060122D9 RID: 74457 RVA: 0x0023DC5B File Offset: 0x0023BE5B
		public bool method_8(KeyValuePair<MongoID, ItemTemplate> x)
		{
			return x.Value._type == NodeType.Item;
		}

		// Token: 0x060122DA RID: 74458 RVA: 0x0023DC6C File Offset: 0x0023BE6C
		public string method_9(Item x)
		{
			return x.Id;
		}

		// Token: 0x060122DB RID: 74459 RVA: 0x0023DC74 File Offset: 0x0023BE74
		public string method_10(GClass3248 x)
		{
			return x.Id;
		}

		// Token: 0x060122DC RID: 74460 RVA: 0x0067F1BC File Offset: 0x0067D3BC
		public Dictionary<string, EFT.InventoryLogic.IContainer> method_11(GClass3248 x)
		{
			return x.Containers.ToDictionary(new Func<EFT.InventoryLogic.IContainer, string>(ItemFactoryClass.Class1194.class1194_0.method_12), new Func<EFT.InventoryLogic.IContainer, EFT.InventoryLogic.IContainer>(ItemFactoryClass.Class1194.class1194_0.method_13));
		}

		// Token: 0x060122DD RID: 74461 RVA: 0x0023DC7C File Offset: 0x0023BE7C
		public string method_12(EFT.InventoryLogic.IContainer slot)
		{
			return slot.ID;
		}

		// Token: 0x060122DE RID: 74462 RVA: 0x0023DC84 File Offset: 0x0023BE84
		public EFT.InventoryLogic.IContainer method_13(EFT.InventoryLogic.IContainer slot)
		{
			return slot;
		}

		// Token: 0x060122DF RID: 74463 RVA: 0x0023DC87 File Offset: 0x0023BE87
		public IEnumerable<GClass3248> method_14(GClass3248 collection)
		{
			return collection.Containers.SelectMany(new Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>>(ItemFactoryClass.Class1194.class1194_0.method_15)).OfType<GClass3248>();
		}

		// Token: 0x060122E0 RID: 74464 RVA: 0x0023DCB8 File Offset: 0x0023BEB8
		public IEnumerable<Item> method_15(EFT.InventoryLogic.IContainer container)
		{
			return container.Items;
		}

		// Token: 0x060122E1 RID: 74465 RVA: 0x0023DCC0 File Offset: 0x0023BEC0
		public bool method_16(Item item)
		{
			return item != null;
		}

		// Token: 0x0400ED2A RID: 60714
		public static readonly ItemFactoryClass.Class1194 class1194_0 = new ItemFactoryClass.Class1194();

		// Token: 0x0400ED2B RID: 60715
		public static Func<KeyValuePair<MongoID, int>, MongoID> func_0;

		// Token: 0x0400ED2C RID: 60716
		public static Func<KeyValuePair<MongoID, int>, int> func_1;

		// Token: 0x0400ED2D RID: 60717
		public static Func<Slot, bool> func_2;

		// Token: 0x0400ED2E RID: 60718
		public static Func<Slot, MongoID> func_3;

		// Token: 0x0400ED2F RID: 60719
		public static Func<KeyValuePair<MongoID, ItemTemplate>, bool> func_4;

		// Token: 0x0400ED30 RID: 60720
		public static Func<ItemFilter, bool> func_5;

		// Token: 0x0400ED31 RID: 60721
		public static Func<ItemFilter, bool> func_6;

		// Token: 0x0400ED32 RID: 60722
		public static Func<KeyValuePair<MongoID, ItemTemplate>, bool> func_7;

		// Token: 0x0400ED33 RID: 60723
		public static Func<KeyValuePair<MongoID, ItemTemplate>, bool> func_8;

		// Token: 0x0400ED34 RID: 60724
		public static Func<Item, string> func_9;

		// Token: 0x0400ED35 RID: 60725
		public static Func<GClass3248, string> func_10;

		// Token: 0x0400ED36 RID: 60726
		public static Func<EFT.InventoryLogic.IContainer, string> func_11;

		// Token: 0x0400ED37 RID: 60727
		public static Func<EFT.InventoryLogic.IContainer, EFT.InventoryLogic.IContainer> func_12;

		// Token: 0x0400ED38 RID: 60728
		public static Func<GClass3248, Dictionary<string, EFT.InventoryLogic.IContainer>> func_13;

		// Token: 0x0400ED39 RID: 60729
		public static Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>> func_14;

		// Token: 0x0400ED3A RID: 60730
		public static Func<GClass3248, IEnumerable<GClass3248>> func_15;

		// Token: 0x0400ED3B RID: 60731
		public static Func<Item, bool> func_16;
	}

	// Token: 0x02002977 RID: 10615
	[CompilerGenerated]
	public class Class1195
	{
		// Token: 0x060122E3 RID: 74467 RVA: 0x0023DCCE File Offset: 0x0023BECE
		public bool method_0(MongoID key)
		{
			return this.itemNamesSet.Contains(key);
		}

		// Token: 0x0400ED3C RID: 60732
		public List<MongoID> itemNamesSet;

		// Token: 0x0400ED3D RID: 60733
		public Func<MongoID, bool> func_0;
	}

	// Token: 0x02002978 RID: 10616
	[CompilerGenerated]
	public class Class1196
	{
		// Token: 0x060122E5 RID: 74469 RVA: 0x0067F214 File Offset: 0x0067D414
		public IEnumerable<FlatItemsDataClass> method_0(EFT.InventoryLogic.IContainer container)
		{
			ItemFactoryClass.Class1197 @class = new ItemFactoryClass.Class1197();
			@class.class1196_0 = this;
			@class.container = container;
			return @class.container.Items.Where(new Func<Item, bool>(ItemFactoryClass.Class1194.class1194_0.method_16)).Select(new Func<Item, FlatItemsDataClass>(@class.method_0));
		}

		// Token: 0x0400ED3E RID: 60734
		public GClass3248 collection;

		// Token: 0x0400ED3F RID: 60735
		public ItemFactoryClass ItemFactoryClass;
	}

	// Token: 0x02002979 RID: 10617
	[CompilerGenerated]
	public class Class1197
	{
		// Token: 0x060122E7 RID: 74471 RVA: 0x0067F278 File Offset: 0x0067D478
		public FlatItemsDataClass method_0(Item item)
		{
			FlatItemsDataClass flatItemsDataClass = new FlatItemsDataClass();
			flatItemsDataClass._id = item.Id;
			flatItemsDataClass._tpl = item.TemplateId;
			flatItemsDataClass.parentId = this.class1196_0.collection.Id;
			flatItemsDataClass.slotId = this.container.ID;
			StashGridClass stashGridClass = this.container as StashGridClass;
			GClass846 location;
			if (stashGridClass == null)
			{
				StackSlot stackSlot = this.container as StackSlot;
				location = ((stackSlot != null) ? GClass1911.SaveItemLocation(stackSlot.GetItemPosition((AmmoItemClass)item)) : null);
			}
			else
			{
				location = GClass1911.SaveItemLocation(stashGridClass.GetItemLocation(item));
			}
			flatItemsDataClass.location = location;
			flatItemsDataClass.upd = this.class1196_0.ItemFactoryClass.GetDiff(item);
			return flatItemsDataClass;
		}

		// Token: 0x0400ED40 RID: 60736
		public EFT.InventoryLogic.IContainer container;

		// Token: 0x0400ED41 RID: 60737
		public ItemFactoryClass.Class1196 class1196_0;
	}
}
