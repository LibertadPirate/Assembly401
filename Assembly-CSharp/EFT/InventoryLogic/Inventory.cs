using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.Quests;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A3E RID: 6718
	public class Inventory
	{
		// Token: 0x170022EE RID: 8942
		// (get) Token: 0x0600CD33 RID: 52531 RVA: 0x001FF2B2 File Offset: 0x001FD4B2
		[JsonIgnore]
		public bool CheckHash { get; }

		// Token: 0x170022EF RID: 8943
		// (get) Token: 0x0600CD34 RID: 52532 RVA: 0x001FF2BA File Offset: 0x001FD4BA
		public IBindableEvent OnWeightUpdated
		{
			get
			{
				return this.OnWeightUpdated_1;
			}
		}

		// Token: 0x0600CD35 RID: 52533 RVA: 0x0055CB80 File Offset: 0x0055AD80
		public Inventory(InventoryEquipment equipment, [CanBeNull] StashItemClass stash, [CanBeNull] StashItemClass questRaidItems, [CanBeNull] StashItemClass questStashItems, [CanBeNull] SortingTableItemClass sortingTable, [CanBeNull] CompoundItem hideoutCustomizationStash, Dictionary<EAreaType, CompoundItem> hideoutAreaStashes, Dictionary<EBoundItem, MongoID> fastAccess, Dictionary<MongoID, int> discardLimits, List<MongoID> favoriteItems, List<Error> deserializationErrors, bool checkHash)
		{
			this.CheckHash = checkHash;
			this.Equipment = equipment;
			this.Stash = stash;
			this.QuestRaidItems = questRaidItems;
			this.QuestStashItems = questStashItems;
			this.SortingTable = sortingTable;
			this.HideoutCustomizationStash = hideoutCustomizationStash;
			this.HideoutAreaStashes = hideoutAreaStashes;
			this.FastAccess = new FastAccess(this.Equipment, fastAccess);
			this.DiscardLimits = discardLimits;
			this.FavoriteItemsStorage = new GClass2181(favoriteItems);
			this.DeserializationErrors = deserializationErrors;
			this.TotalWeight = new GClass849<float>(new Func<float>(this.method_0));
			this.TotalWeightEliteSkill = new GClass849<float>(new Func<float>(this.method_1));
			this.UpdateTotalWeight(null);
		}

		// Token: 0x0600CD36 RID: 52534 RVA: 0x0055CC50 File Offset: 0x0055AE50
		public void UpdateTotalWeight(EventArgs args = null)
		{
			GEventArgs1 geventArgs = args as GEventArgs1;
			if (geventArgs != null && geventArgs.Status == CommandStatus.Succeed && geventArgs.Location != null && geventArgs.Location.IsChildOf(this.Equipment, false))
			{
				this.TotalWeight.SetDirty();
				this.TotalWeightEliteSkill.SetDirty();
				this.OnWeightUpdated_1.Invoke();
				return;
			}
		}

		// Token: 0x0600CD37 RID: 52535 RVA: 0x0055CCB0 File Offset: 0x0055AEB0
		public IEnumerable<Item> GetAllItemByTemplate(string templateId)
		{
			Inventory.Class2395 @class = new Inventory.Class2395();
			@class.templateId = templateId;
			return this.GetPlayerItems(EPlayerItems.All).Where(new Func<Item, bool>(@class.method_0));
		}

		// Token: 0x170022F0 RID: 8944
		// (get) Token: 0x0600CD38 RID: 52536 RVA: 0x001FF2C2 File Offset: 0x001FD4C2
		public IEnumerable<Item> AllRealPlayerItems
		{
			get
			{
				return this.GetPlayerItems(EPlayerItems.All).Where(new Func<Item, bool>(Inventory.Class2394.class2394_0.method_0));
			}
		}

		// Token: 0x170022F1 RID: 8945
		// (get) Token: 0x0600CD39 RID: 52537 RVA: 0x0055CCE4 File Offset: 0x0055AEE4
		public List<string> EquippedInSlotsTemplateIds
		{
			get
			{
				List<string> list = new List<string>();
				foreach (Slot slot in this.Equipment.GetAllSlots())
				{
					Item containedItem = slot.ContainedItem;
					if (containedItem != null)
					{
						list.Add(containedItem.TemplateId);
						CompoundItem compoundItem = containedItem as CompoundItem;
						if (compoundItem != null)
						{
							list.AddRange(compoundItem.AllSlots.Where(new Func<Slot, bool>(Inventory.Class2394.class2394_0.method_1)).Select(new Func<Slot, string>(Inventory.Class2394.class2394_0.method_2)));
						}
					}
				}
				return list;
			}
		}

		// Token: 0x0600CD3A RID: 52538 RVA: 0x0055CDB4 File Offset: 0x0055AFB4
		public int CreateInventoryHashSum(EquipmentSlot[] excludedSLots = null)
		{
			int num = 17;
			foreach (EquipmentSlot equipmentSlot in InventoryEquipment.AllSlotNames)
			{
				if (excludedSLots == null || Array.IndexOf<EquipmentSlot>(excludedSLots, equipmentSlot) < 0)
				{
					Slot slot = this.Equipment.GetSlot(equipmentSlot);
					if (slot != null)
					{
						num = num * 23 + slot.GetHashSum();
					}
				}
			}
			return num;
		}

		// Token: 0x0600CD3B RID: 52539 RVA: 0x0055CE0C File Offset: 0x0055B00C
		public IEnumerable<Item> GetPlayerItems(EPlayerItems itemsMask = EPlayerItems.All)
		{
			IEnumerable<GClass3248> enumerable = Enumerable.Empty<GClass3248>();
			if (itemsMask.HasFlag(EPlayerItems.Stash) && this.Stash != null)
			{
				enumerable = enumerable.Append(this.Stash);
			}
			if (itemsMask.HasFlag(EPlayerItems.Equipment) && this.Equipment != null)
			{
				enumerable = enumerable.Append(this.Equipment);
			}
			if (itemsMask.HasFlag(EPlayerItems.QuestItems))
			{
				if (this.QuestRaidItems != null)
				{
					enumerable = enumerable.Append(this.QuestRaidItems);
				}
				if (this.QuestStashItems != null)
				{
					enumerable = enumerable.Append(this.QuestStashItems);
				}
			}
			if (itemsMask.HasFlag(EPlayerItems.SortingTable) && this.SortingTable != null)
			{
				enumerable = enumerable.Append(this.SortingTable);
			}
			if (itemsMask.HasFlag(EPlayerItems.HideoutCustomizationStash) && this.HideoutCustomizationStash != null)
			{
				enumerable = enumerable.Append(this.HideoutCustomizationStash);
			}
			if (itemsMask.HasFlag(EPlayerItems.HideoutStashes) && !this.HideoutAreaStashes.IsNullOrEmpty<KeyValuePair<EAreaType, CompoundItem>>())
			{
				foreach (CompoundItem element in this.HideoutAreaStashes.Values)
				{
					enumerable = enumerable.Append(element);
				}
			}
			return enumerable.GetAllItemsFromCollections();
		}

		// Token: 0x0600CD3C RID: 52540 RVA: 0x0055CF74 File Offset: 0x0055B174
		public IEnumerable<Item> GetItemsInSlots(IEnumerable<EquipmentSlot> slots)
		{
			Item[] array = slots.Select(new Func<EquipmentSlot, Item>(this.method_2)).ToArray<Item>();
			return array.Concat(array.OfType<GClass3248>().GetAllItemsFromCollections());
		}

		// Token: 0x0600CD3D RID: 52541 RVA: 0x0055CFAC File Offset: 0x0055B1AC
		public void GetPutOnArmorsNonAlloc([NotNull] List<ArmorComponent> armorComponents)
		{
			this.PreallocatedSlotsList.Clear();
			this.Equipment.GetSlotsByNameNonAlloc(Inventory.ArmorSlots, this.PreallocatedSlotsList);
			foreach (Slot slot in this.PreallocatedSlotsList)
			{
				Item containedItem = slot.ContainedItem;
				if (containedItem != null)
				{
					containedItem.GetItemComponentsInChildrenNonAlloc(armorComponents, true);
				}
			}
			armorComponents.Sort(new Comparison<ArmorComponent>(Inventory.smethod_0));
			this.PreallocatedSlotsList.Clear();
		}

		// Token: 0x0600CD3E RID: 52542 RVA: 0x0055D048 File Offset: 0x0055B248
		public static int smethod_0(ArmorComponent first, ArmorComponent second)
		{
			int num = Inventory.smethod_1(first);
			int num2 = Inventory.smethod_1(second);
			return num - num2;
		}

		// Token: 0x0600CD3F RID: 52543 RVA: 0x0055D064 File Offset: 0x0055B264
		public static int smethod_1(ArmorComponent armorComponent)
		{
			GClass3391 gclass = armorComponent.Item.CurrentAddress as GClass3391;
			if (gclass == null)
			{
				return 1;
			}
			GClass3125 gclass2 = gclass.Slot as GClass3125;
			if (gclass2 == null)
			{
				return 1;
			}
			if (!gclass2.Locked)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x0600CD40 RID: 52544 RVA: 0x001FF2F0 File Offset: 0x001FD4F0
		public EquipmentPenaltyComponent GetPutOnBackpack()
		{
			Item containedItem = this.Equipment.GetSlot(EquipmentSlot.Backpack).ContainedItem;
			if (containedItem == null)
			{
				return null;
			}
			return containedItem.GetItemComponent<EquipmentPenaltyComponent>();
		}

		// Token: 0x0600CD41 RID: 52545 RVA: 0x0055D0A4 File Offset: 0x0055B2A4
		public IEnumerable<ArmorComponent> GetPutOnArmors()
		{
			List<ArmorComponent> list = new List<ArmorComponent>();
			this.GetPutOnArmorsNonAlloc(list);
			return list;
		}

		// Token: 0x0600CD42 RID: 52546 RVA: 0x0055D0C0 File Offset: 0x0055B2C0
		public static List<Item> GetWeaponAssembly(IEnumerable<Item> collection, ConditionWeaponAssembly condition, bool displayLog = false)
		{
			Inventory.Class2396 @class = new Inventory.Class2396();
			@class.condition = condition;
			@class.displayLog = displayLog;
			return collection.OfType<Weapon>().Where(new Func<Weapon, bool>(Inventory.Class2394.class2394_0.method_3)).Where(new Func<Weapon, bool>(@class.method_0)).Where(new Func<Weapon, bool>(@class.method_1)).Cast<Item>().ToList<Item>();
		}

		// Token: 0x0600CD43 RID: 52547 RVA: 0x0055D138 File Offset: 0x0055B338
		public static bool IsWeaponFitsCondition(Weapon weapon, ConditionWeaponAssembly condition, bool displayLog = false)
		{
			if (Inventory.smethod_4(weapon.Repairable.Durability, condition.durability, weapon, "Durability", displayLog) && Inventory.smethod_4(weapon.ErgonomicsTotal, condition.ergonomics, weapon, "ErgonomicsTotal", displayLog) && Inventory.smethod_4(weapon.TotalAccuracy, condition.baseAccuracy, weapon, "TotalAccuracy", displayLog) && Inventory.smethod_4(weapon.RecoilTotal, condition.recoil, weapon, "RecoilTotal", displayLog) && Inventory.smethod_4(weapon.TotalVelocity, condition.muzzleVelocity, weapon, "TotalVelocity", displayLog) && Inventory.smethod_4(weapon.TotalWeight, condition.weight, weapon, "TotalWeight", displayLog) && Inventory.smethod_4((float)weapon.GetMaxMagazineCount(), condition.magazineCapacity, weapon, "GetMaxMagazineCount", displayLog) && Inventory.smethod_4(weapon.GetSightingRange(), condition.effectiveDistance, weapon, "SightingRange", displayLog) && Inventory.smethod_4((float)weapon.EmptyTacticalSlotCount, condition.emptyTacticalSlot, weapon, "EmptyTacticalSlotCount", displayLog))
			{
				XYCellSizeStruct xycellSizeStruct = weapon.CalculateCellSize();
				if (Inventory.smethod_4((float)xycellSizeStruct.X, condition.width, weapon, "X", displayLog) && Inventory.smethod_4((float)xycellSizeStruct.Y, condition.height, weapon, "Y", displayLog) && Inventory.smethod_2(weapon, condition.hasItemFromCategory) && Inventory.smethod_3(weapon, condition.containsItems))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600CD44 RID: 52548 RVA: 0x0055D2A8 File Offset: 0x0055B4A8
		public static bool smethod_2(CompoundItem weapon, [CanBeNull] string[] types)
		{
			if (types != null && types.Length != 0)
			{
				using (IEnumerator<Type> enumerator = types.Select(new Func<string, Type>(Inventory.Class2394.class2394_0.method_4)).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Inventory.Class2397 @class = new Inventory.Class2397();
						@class.type = enumerator.Current;
						if (!weapon.AllSlots.Where(new Func<Slot, bool>(Inventory.Class2394.class2394_0.method_5)).Any(new Func<Slot, bool>(@class.method_0)))
						{
							return false;
						}
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x0600CD45 RID: 52549 RVA: 0x0055D36C File Offset: 0x0055B56C
		public static bool smethod_3(CompoundItem weapon, [CanBeNull] string[] itemIds)
		{
			Inventory.Class2398 @class = new Inventory.Class2398();
			if (itemIds != null && itemIds.Length != 0)
			{
				@class.slots = weapon.AllSlots.Where(new Func<Slot, bool>(Inventory.Class2394.class2394_0.method_6)).Select(new Func<Slot, MongoID>(Inventory.Class2394.class2394_0.method_7)).ToArray<MongoID>();
				return itemIds.All(new Func<string, bool>(@class.method_0));
			}
			return true;
		}

		// Token: 0x0600CD46 RID: 52550 RVA: 0x0055D3F4 File Offset: 0x0055B5F4
		public static bool smethod_4(float current, GClass4021 parameter, Weapon weapon, string name, bool displayLog)
		{
			bool result;
			switch (parameter.compareMethod)
			{
			case ECompareMethod.MoreOrEqual:
				result = (current >= parameter.value);
				break;
			case ECompareMethod.Equal:
				result = Mathf.Approximately(current, parameter.value);
				break;
			case ECompareMethod.NotEqual:
				result = !Mathf.Approximately(current, parameter.value);
				break;
			case ECompareMethod.More:
				result = (current > parameter.value);
				break;
			case ECompareMethod.Less:
				result = (current < parameter.value);
				break;
			case ECompareMethod.LessOrEqual:
				result = (current <= parameter.value);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			return result;
		}

		// Token: 0x0600CD47 RID: 52551 RVA: 0x001FF30E File Offset: 0x001FD50E
		public static Inventory Deserialize(EFTReaderClass reader)
		{
			return reader.ReadEFTInventoryDescriptor().ToInventory();
		}

		// Token: 0x0600CD49 RID: 52553 RVA: 0x001FF31B File Offset: 0x001FD51B
		[CompilerGenerated]
		public float method_0()
		{
			return this.Equipment.GetEquipmentWeight();
		}

		// Token: 0x0600CD4A RID: 52554 RVA: 0x001FF328 File Offset: 0x001FD528
		[CompilerGenerated]
		public float method_1()
		{
			return this.Equipment.GetEquipmentWeightEliteSkill();
		}

		// Token: 0x0600CD4B RID: 52555 RVA: 0x001FF335 File Offset: 0x001FD535
		[CompilerGenerated]
		public Item method_2(EquipmentSlot x)
		{
			return this.Equipment.GetSlot(x).ContainedItem;
		}

		// Token: 0x04009FFC RID: 40956
		public readonly InventoryEquipment Equipment;

		// Token: 0x04009FFD RID: 40957
		public StashItemClass Stash;

		// Token: 0x04009FFE RID: 40958
		public readonly StashItemClass QuestRaidItems;

		// Token: 0x04009FFF RID: 40959
		public StashItemClass QuestStashItems;

		// Token: 0x0400A000 RID: 40960
		public Dictionary<EAreaType, CompoundItem> HideoutAreaStashes;

		// Token: 0x0400A001 RID: 40961
		public CompoundItem HideoutCustomizationStash;

		// Token: 0x0400A002 RID: 40962
		public readonly SortingTableItemClass SortingTable;

		// Token: 0x0400A003 RID: 40963
		public readonly FastAccess FastAccess;

		// Token: 0x0400A004 RID: 40964
		public readonly GClass849<float> TotalWeight;

		// Token: 0x0400A005 RID: 40965
		public readonly GClass849<float> TotalWeightEliteSkill;

		// Token: 0x0400A006 RID: 40966
		public readonly List<Error> DeserializationErrors;

		// Token: 0x0400A007 RID: 40967
		public Dictionary<MongoID, int> DiscardLimits;

		// Token: 0x0400A008 RID: 40968
		public readonly GClass2181 FavoriteItemsStorage;

		// Token: 0x0400A009 RID: 40969
		[NonSerialized]
		public List<Slot> PreallocatedSlotsList = new List<Slot>(10);

		// Token: 0x0400A00A RID: 40970
		public Action<EAreaType, CompoundItem> OnAreaStashUpdate;

		// Token: 0x0400A00B RID: 40971
		[NonSerialized]
		public BindableEvent OnWeightUpdated_1 = new BindableEvent();

		// Token: 0x0400A00C RID: 40972
		public static readonly EquipmentSlot[] BindAvailableSlotsExtended = new EquipmentSlot[]
		{
			EquipmentSlot.FirstPrimaryWeapon,
			EquipmentSlot.SecondPrimaryWeapon,
			EquipmentSlot.Holster,
			EquipmentSlot.Scabbard,
			EquipmentSlot.Pockets,
			EquipmentSlot.TacticalVest
		};

		// Token: 0x0400A00D RID: 40973
		public static readonly EquipmentSlot[] ArmorSlots = new EquipmentSlot[]
		{
			EquipmentSlot.Headwear,
			EquipmentSlot.FaceCover,
			EquipmentSlot.Eyewear,
			EquipmentSlot.TacticalVest,
			EquipmentSlot.ArmorVest
		};

		// Token: 0x0400A00E RID: 40974
		public static readonly EquipmentSlot[] FastAccessSlots = new EquipmentSlot[]
		{
			EquipmentSlot.Pockets,
			EquipmentSlot.TacticalVest
		};

		// Token: 0x0200316A RID: 12650
		[CompilerGenerated]
		[Serializable]
		public class Class2394
		{
			// Token: 0x06014109 RID: 82185 RVA: 0x00252019 File Offset: 0x00250219
			public bool method_0(Item item)
			{
				return !(item is StashItemClass) && !(item is InventoryEquipment) && !item.Template.NotShownInSlot;
			}

			// Token: 0x0601410A RID: 82186 RVA: 0x0025203B File Offset: 0x0025023B
			public bool method_1(Slot x)
			{
				return x.ContainedItem != null;
			}

			// Token: 0x0601410B RID: 82187 RVA: 0x00252046 File Offset: 0x00250246
			public string method_2(Slot x)
			{
				return x.ContainedItem.StringTemplateId;
			}

			// Token: 0x0601410C RID: 82188 RVA: 0x00252053 File Offset: 0x00250253
			public bool method_3(Weapon x)
			{
				return !x.MissingVitalParts.Any<Slot>();
			}

			// Token: 0x0601410D RID: 82189 RVA: 0x00252063 File Offset: 0x00250263
			public Type method_4(string cat)
			{
				return TemplateIdToObjectMappingsClass.TypeTable[cat];
			}

			// Token: 0x0601410E RID: 82190 RVA: 0x00252070 File Offset: 0x00250270
			public bool method_5(Slot slot)
			{
				return slot.ContainedItem != null;
			}

			// Token: 0x0601410F RID: 82191 RVA: 0x0025207B File Offset: 0x0025027B
			public bool method_6(Slot x)
			{
				return x.ContainedItem != null;
			}

			// Token: 0x06014110 RID: 82192 RVA: 0x00252086 File Offset: 0x00250286
			public MongoID method_7(Slot x)
			{
				return x.ContainedItem.TemplateId;
			}

			// Token: 0x04010B5A RID: 68442
			public static readonly Inventory.Class2394 class2394_0 = new Inventory.Class2394();

			// Token: 0x04010B5B RID: 68443
			public static Func<Item, bool> func_0;

			// Token: 0x04010B5C RID: 68444
			public static Func<Slot, bool> func_1;

			// Token: 0x04010B5D RID: 68445
			public static Func<Slot, string> func_2;

			// Token: 0x04010B5E RID: 68446
			public static Func<Weapon, bool> func_3;

			// Token: 0x04010B5F RID: 68447
			public static Func<string, Type> func_4;

			// Token: 0x04010B60 RID: 68448
			public static Func<Slot, bool> func_5;

			// Token: 0x04010B61 RID: 68449
			public static Func<Slot, bool> func_6;

			// Token: 0x04010B62 RID: 68450
			public static Func<Slot, MongoID> func_7;
		}

		// Token: 0x0200316B RID: 12651
		[CompilerGenerated]
		public class Class2395
		{
			// Token: 0x06014112 RID: 82194 RVA: 0x0025209B File Offset: 0x0025029B
			public bool method_0(Item x)
			{
				return x != null && x.StringTemplateId == this.templateId;
			}

			// Token: 0x04010B63 RID: 68451
			public string templateId;
		}

		// Token: 0x0200316C RID: 12652
		[CompilerGenerated]
		public class Class2396
		{
			// Token: 0x06014114 RID: 82196 RVA: 0x002520BB File Offset: 0x002502BB
			public bool method_0(Weapon x)
			{
				return x.TemplateId == this.condition.target.First<string>();
			}

			// Token: 0x06014115 RID: 82197 RVA: 0x002520DD File Offset: 0x002502DD
			public bool method_1(Weapon weapon)
			{
				return Inventory.IsWeaponFitsCondition(weapon, this.condition, this.displayLog);
			}

			// Token: 0x04010B64 RID: 68452
			public ConditionWeaponAssembly condition;

			// Token: 0x04010B65 RID: 68453
			public bool displayLog;
		}

		// Token: 0x0200316D RID: 12653
		[CompilerGenerated]
		public class Class2397
		{
			// Token: 0x06014117 RID: 82199 RVA: 0x002520F9 File Offset: 0x002502F9
			public bool method_0(Slot slot)
			{
				return slot.ContainedItem.GetType().IsAssignableFrom(this.type);
			}

			// Token: 0x04010B66 RID: 68454
			public Type type;
		}

		// Token: 0x0200316E RID: 12654
		[CompilerGenerated]
		public class Class2398
		{
			// Token: 0x06014119 RID: 82201 RVA: 0x00252119 File Offset: 0x00250319
			public bool method_0(string itemId)
			{
				return this.slots.Contains(itemId);
			}

			// Token: 0x04010B67 RID: 68455
			public MongoID[] slots;
		}
	}
}
