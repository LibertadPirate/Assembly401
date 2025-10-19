using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using JsonType;

// Token: 0x02001A5E RID: 6750
public abstract class GClass3373
{
	// Token: 0x0600CDDA RID: 52698 RVA: 0x001FF943 File Offset: 0x001FDB43
	public static bool AffectsDiscardLimits(this IItemOwner itemController)
	{
		return itemController.OwnerType != EOwnerType.ExfilPoint;
	}

	// Token: 0x0600CDDB RID: 52699 RVA: 0x0055EE5C File Offset: 0x0055D05C
	public static Dictionary<ECurrencyType, int> GetMoneySums(IEnumerable<Item> items)
	{
		Dictionary<ECurrencyType, int> dictionary = GClass866<ECurrencyType>.Values.ToDictionary(new Func<ECurrencyType, ECurrencyType>(GClass3373.Class2411.class2411_0.method_0), new Func<ECurrencyType, int>(GClass3373.Class2411.class2411_0.method_1));
		foreach (Item topLevelItem in items)
		{
			foreach (Item item in topLevelItem.GetAllItems())
			{
				ECurrencyType ecurrencyType;
				if (GClass3130.TryGetCurrencyType(new MongoID?(item.TemplateId), out ecurrencyType) && item.PinLockState != EItemPinLockState.Locked)
				{
					Dictionary<ECurrencyType, int> dictionary2 = dictionary;
					ECurrencyType key = ecurrencyType;
					dictionary2[key] += item.StackObjectsCount;
				}
			}
		}
		return dictionary;
	}

	// Token: 0x0600CDDC RID: 52700 RVA: 0x0055EF5C File Offset: 0x0055D15C
	public static bool HasDiscardLimits(this Item item, [CanBeNull] ItemAddress to, out int limit)
	{
		limit = 0;
		GInterface416 ginterface = item.Owner as GInterface416;
		if (ginterface == null)
		{
			return false;
		}
		IItemOwner itemOwner = (to != null) ? to.GetOwner() : null;
		return itemOwner != ginterface && (itemOwner == null || itemOwner.AffectsDiscardLimits()) && ginterface.HasDiscardLimit(item, out limit);
	}

	// Token: 0x0600CDDD RID: 52701 RVA: 0x0055EFA8 File Offset: 0x0055D1A8
	public static bool IsItemEquipped(this InventoryController inventoryController, Item item)
	{
		GClass3373.Class2412 @class = new GClass3373.Class2412();
		@class.item = item;
		return inventoryController.Inventory.Equipment.GetAllSlots().Any(new Func<Slot, bool>(@class.method_0));
	}

	// Token: 0x0600CDDE RID: 52702 RVA: 0x001FF952 File Offset: 0x001FDB52
	[CanBeNull]
	public static ItemAddress FindSlotToPickUp(this InventoryController inventoryController, Item item)
	{
		return inventoryController.Inventory.Equipment.FindSlotToPickUp(item);
	}

	// Token: 0x0600CDDF RID: 52703 RVA: 0x0055EFE4 File Offset: 0x0055D1E4
	[CanBeNull]
	public static ItemAddress FindSlotToPickUp(this InventoryEquipment equipment, Item item)
	{
		IEnumerable<EquipmentSlot> enumerable3;
		if (!(item is ArmorItemClass))
		{
			if (!(item is VisorsItemClass))
			{
				if (!(item is HeadwearItemClass))
				{
					if (!(item is FaceCoverItemClass))
					{
						if (!(item is HeadphonesItemClass))
						{
							if (!(item is BackpackItemClass))
							{
								if (!(item is VestItemClass))
								{
									if (item.GetItemComponent<KnifeComponent>() == null)
									{
										if (!(item is ArmBandItemClass))
										{
											if (!(item is RevolverItemClass))
											{
												IEnumerable<EquipmentSlot> enumerable;
												if (!(item is PistolItemClass))
												{
													GrenadeLauncherItemClass grenadeLauncherItemClass = item as GrenadeLauncherItemClass;
													enumerable = ((grenadeLauncherItemClass == null || !grenadeLauncherItemClass.IsFlareGun) ? ((item is Weapon) ? GClass3373.EquipmentSlot_10 : ((item is MobContainerItemClass) ? GClass3373.EquipmentSlot_12 : Array.Empty<EquipmentSlot>())) : GClass3373.EquipmentSlot_9);
												}
												else
												{
													enumerable = GClass3373.EquipmentSlot_9;
												}
												IEnumerable<EquipmentSlot> enumerable2 = enumerable;
												enumerable3 = enumerable2;
											}
											else
											{
												enumerable3 = GClass3373.EquipmentSlot_9.Concat(GClass3373.EquipmentSlot_10);
											}
										}
										else
										{
											IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_8;
											enumerable3 = enumerable2;
										}
									}
									else
									{
										IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_7;
										enumerable3 = enumerable2;
									}
								}
								else
								{
									IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_6;
									enumerable3 = enumerable2;
								}
							}
							else
							{
								IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_5;
								enumerable3 = enumerable2;
							}
						}
						else
						{
							IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_4;
							enumerable3 = enumerable2;
						}
					}
					else
					{
						IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_3;
						enumerable3 = enumerable2;
					}
				}
				else
				{
					IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_2;
					enumerable3 = enumerable2;
				}
			}
			else
			{
				IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_1;
				enumerable3 = enumerable2;
			}
		}
		else
		{
			IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_0;
			enumerable3 = enumerable2;
		}
		IEnumerable<EquipmentSlot> enumerable4 = enumerable3;
		if (item.IsSpecialSlotOnly)
		{
			PocketsItemClass pocketsItemClass = equipment.GetSlot(EquipmentSlot.Pockets).ContainedItem as PocketsItemClass;
			Slot[] array = (pocketsItemClass != null) ? pocketsItemClass.Slots : null;
			if (array == null)
			{
				return null;
			}
			Slot[] array2 = array;
			int i = 0;
			while (i < array2.Length)
			{
				Slot slot = array2[i];
				if (slot.ContainedItem != null)
				{
					i++;
				}
				else
				{
					Error error;
					ItemAddress itemAddress = slot.FindLocationForItem(item, out error);
					if (itemAddress != null)
					{
						return itemAddress;
					}
					return null;
				}
			}
		}
		foreach (EquipmentSlot slotName in enumerable4)
		{
			Slot slot2 = equipment.GetSlot(slotName);
			if (!slot2.Deleted)
			{
				Error error;
				ItemAddress itemAddress2 = slot2.FindLocationForItem(item, out error);
				if (itemAddress2 != null)
				{
					return itemAddress2;
				}
			}
		}
		return null;
	}

	// Token: 0x0600CDE0 RID: 52704 RVA: 0x0055F1D8 File Offset: 0x0055D3D8
	[CanBeNull]
	public static ItemAddress FindEquipmentSlotToReplaceWithBetterItem(this InventoryController itemController, Item item, bool withoutPrimaryWeaponSlot, out Item itemToThrow)
	{
		GClass3373.Class2413 @class = new GClass3373.Class2413();
		@class.item = item;
		InventoryEquipment equipment = itemController.Inventory.Equipment;
		IEnumerable<EquipmentSlot> enumerable3;
		if (!(@class.item is ArmorItemClass))
		{
			if (!(@class.item is VisorsItemClass))
			{
				if (!(@class.item is HeadwearItemClass))
				{
					if (!(@class.item is FaceCoverItemClass))
					{
						if (!(@class.item is HeadphonesItemClass))
						{
							if (!(@class.item is BackpackItemClass))
							{
								if (@class.item.GetItemComponent<KnifeComponent>() == null)
								{
									if (!(@class.item is ArmBandItemClass))
									{
										if (!(@class.item is RevolverItemClass))
										{
											IEnumerable<EquipmentSlot> enumerable;
											if (!(@class.item is PistolItemClass))
											{
												GrenadeLauncherItemClass grenadeLauncherItemClass = @class.item as GrenadeLauncherItemClass;
												enumerable = ((grenadeLauncherItemClass == null || !grenadeLauncherItemClass.IsFlareGun) ? ((@class.item is Weapon) ? (withoutPrimaryWeaponSlot ? GClass3373.EquipmentSlot_11 : GClass3373.EquipmentSlot_10) : ((@class.item is MobContainerItemClass) ? GClass3373.EquipmentSlot_12 : Array.Empty<EquipmentSlot>())) : GClass3373.EquipmentSlot_9);
											}
											else
											{
												enumerable = GClass3373.EquipmentSlot_9;
											}
											IEnumerable<EquipmentSlot> enumerable2 = enumerable;
											enumerable3 = enumerable2;
										}
										else
										{
											enumerable3 = GClass3373.EquipmentSlot_9.Concat(GClass3373.EquipmentSlot_10);
										}
									}
									else
									{
										IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_8;
										enumerable3 = enumerable2;
									}
								}
								else
								{
									IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_7;
									enumerable3 = enumerable2;
								}
							}
							else
							{
								IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_5;
								enumerable3 = enumerable2;
							}
						}
						else
						{
							IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_4;
							enumerable3 = enumerable2;
						}
					}
					else
					{
						IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_3;
						enumerable3 = enumerable2;
					}
				}
				else
				{
					IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_2;
					enumerable3 = enumerable2;
				}
			}
			else
			{
				IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_1;
				enumerable3 = enumerable2;
			}
		}
		else
		{
			IEnumerable<EquipmentSlot> enumerable2 = GClass3373.EquipmentSlot_0;
			enumerable3 = enumerable2;
		}
		IEnumerable<EquipmentSlot> enumerable4 = enumerable3;
		if (@class.item.IsSpecialSlotOnly)
		{
			PocketsItemClass pocketsItemClass = equipment.GetSlot(EquipmentSlot.Pockets).ContainedItem as PocketsItemClass;
			Slot[] array = (pocketsItemClass != null) ? pocketsItemClass.Slots : null;
			if (array == null)
			{
				itemToThrow = null;
				return null;
			}
			IEnumerable<Slot> source = array;
			Func<Slot, bool> predicate;
			if ((predicate = @class.func_0) == null)
			{
				predicate = (@class.func_0 = new Func<Slot, bool>(@class.method_0));
			}
			foreach (Slot slot in source.Where(predicate))
			{
				ItemAddress itemAddress = GClass3373.smethod_0(@class.item, slot, out itemToThrow);
				if (itemAddress != null)
				{
					return itemAddress;
				}
			}
		}
		foreach (EquipmentSlot slotName in enumerable4)
		{
			Slot slot2 = equipment.GetSlot(slotName);
			if (slot2.CheckCompatibility(@class.item) && itemController.IsAllowedToSeeSlot(slot2, slotName))
			{
				ItemAddress itemAddress2 = GClass3373.smethod_0(@class.item, slot2, out itemToThrow);
				if (itemAddress2 != null)
				{
					return itemAddress2;
				}
			}
		}
		itemToThrow = null;
		return null;
	}

	// Token: 0x0600CDE1 RID: 52705 RVA: 0x0055F498 File Offset: 0x0055D698
	[CanBeNull]
	public static ItemAddress smethod_0(Item newItem, Slot slot, out Item itemToThrow)
	{
		GClass3373.Struct896 @struct;
		@struct.slot = slot;
		@struct.newItem = newItem;
		itemToThrow = null;
		Error error;
		ItemAddress itemAddress = @struct.slot.FindLocationForItem(@struct.newItem, out error);
		if (itemAddress == null && error is Slot.GClass1578)
		{
			itemToThrow = @struct.slot.ContainedItem;
			double num2;
			double num3;
			float num = (float)GClass3373.smethod_1(out num2, out num3, ref @struct) * 1f;
			ELootRarity elootRarity;
			ELootRarity elootRarity2;
			float num4 = (float)GClass3373.smethod_2(out elootRarity, out elootRarity2, ref @struct) * 1.2f;
			itemAddress = ((num + num4 > 0f) ? @struct.slot.CreateItemAddress() : null);
		}
		return itemAddress;
	}

	// Token: 0x0600CDE2 RID: 52706 RVA: 0x0055F524 File Offset: 0x0055D724
	[CanBeNull]
	public static GClass3393 FindGridToPickUp(this InventoryController inventoryController, Item item)
	{
		GClass3373.Class2414 @class = new GClass3373.Class2414();
		@class.item = item;
		@class.inventoryController = inventoryController;
		return @class.inventoryController.Inventory.Equipment.GetPrioritizedGridsForLoot(@class.item).Select(new Func<StashGridClass, GClass3393>(@class.method_0)).FirstOrDefault(new Func<GClass3393, bool>(GClass3373.Class2411.class2411_0.method_2));
	}

	// Token: 0x0600CDE3 RID: 52707 RVA: 0x001FF965 File Offset: 0x001FDB65
	public static IEnumerable<Item> GetTopLevelItems(this IEnumerable<CompoundItem> collections)
	{
		GClass3373.Class2415 @class = new GClass3373.Class2415(-2);
		@class.ienumerable_1 = collections;
		return @class;
	}

	// Token: 0x0600CDE4 RID: 52708 RVA: 0x0055F598 File Offset: 0x0055D798
	public static List<ThrowWeapItemClass> GetThrowablePriorityGrenadesList(this InventoryController inventoryController)
	{
		List<CompoundItem> list = new List<CompoundItem>();
		CompoundItem compoundItem = inventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.TacticalVest).ContainedItem as CompoundItem;
		if (compoundItem != null)
		{
			list.Add(compoundItem);
		}
		CompoundItem compoundItem2 = inventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.Pockets).ContainedItem as CompoundItem;
		if (compoundItem2 != null)
		{
			list.Add(compoundItem2);
		}
		List<ThrowWeapItemClass> list2 = list.GetTopLevelItems().OfType<ThrowWeapItemClass>().Where(new Func<ThrowWeapItemClass, bool>(inventoryController.Examined)).ToList<ThrowWeapItemClass>();
		list2.Sort(new Comparison<ThrowWeapItemClass>(GClass3373.Class2411.class2411_0.method_3));
		return list2;
	}

	// Token: 0x0600CDE5 RID: 52709 RVA: 0x0055F640 File Offset: 0x0055D840
	public static void GetThrowableGrenadesNonAlloc(this InventoryController inventoryController, List<CompoundItem> containersCache, SortedDictionary<string, List<ThrowWeapItemClass>> grenadesDictionary)
	{
		CompoundItem compoundItem = inventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.TacticalVest).ContainedItem as CompoundItem;
		if (compoundItem != null)
		{
			containersCache.Add(compoundItem);
		}
		CompoundItem compoundItem2 = inventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.Pockets).ContainedItem as CompoundItem;
		if (compoundItem2 != null)
		{
			containersCache.Add(compoundItem2);
		}
		foreach (ThrowWeapItemClass throwWeapItemClass in containersCache.GetTopLevelItems().OfType<ThrowWeapItemClass>().ToList<ThrowWeapItemClass>())
		{
			if (inventoryController.Examined(throwWeapItemClass))
			{
				List<ThrowWeapItemClass> list;
				if (grenadesDictionary.TryGetValue(throwWeapItemClass.TemplateId, out list))
				{
					list.Add(throwWeapItemClass);
				}
				else
				{
					grenadesDictionary.Add(throwWeapItemClass.TemplateId, new List<ThrowWeapItemClass>
					{
						throwWeapItemClass
					});
				}
			}
		}
	}

	// Token: 0x0600CDE6 RID: 52710 RVA: 0x0055F728 File Offset: 0x0055D928
	public static bool TryFindItem<TCollection>(this IEnumerable<TCollection> containers, string itemId, out Item item) where TCollection : IItemContainer
	{
		foreach (TCollection tcollection in containers)
		{
			if (tcollection.TryFindItem(itemId, out item))
			{
				return true;
			}
		}
		item = null;
		return false;
	}

	// Token: 0x0600CDE8 RID: 52712 RVA: 0x001FF975 File Offset: 0x001FDB75
	[CompilerGenerated]
	public static int smethod_1(out double equippedItemPrice, out double newItemPrice, ref GClass3373.Struct896 struct896_0)
	{
		equippedItemPrice = Singleton<HandbookClass>.Instance.GetBasePrice(struct896_0.slot.ContainedItem.TemplateId);
		newItemPrice = Singleton<HandbookClass>.Instance.GetBasePrice(struct896_0.newItem.TemplateId);
		return newItemPrice.CompareTo(equippedItemPrice);
	}

	// Token: 0x0600CDE9 RID: 52713 RVA: 0x0055F868 File Offset: 0x0055DA68
	[CompilerGenerated]
	public static int smethod_2(out ELootRarity equippedItemRarity, out ELootRarity newItemRarity, ref GClass3373.Struct896 struct896_0)
	{
		equippedItemRarity = struct896_0.slot.ContainedItem.Template.Rarity;
		newItemRarity = struct896_0.newItem.Template.Rarity;
		int num = (int)newItemRarity;
		return num.CompareTo((int)equippedItemRarity);
	}

	// Token: 0x0400A052 RID: 41042
	[NonSerialized]
	public static EquipmentSlot[] EquipmentSlot_0 = new EquipmentSlot[]
	{
		EquipmentSlot.ArmorVest
	};

	// Token: 0x0400A053 RID: 41043
	[NonSerialized]
	public static EquipmentSlot[] EquipmentSlot_1 = new EquipmentSlot[]
	{
		EquipmentSlot.Eyewear
	};

	// Token: 0x0400A054 RID: 41044
	[NonSerialized]
	public static EquipmentSlot[] EquipmentSlot_2 = new EquipmentSlot[]
	{
		EquipmentSlot.Headwear
	};

	// Token: 0x0400A055 RID: 41045
	[NonSerialized]
	public static EquipmentSlot[] EquipmentSlot_3 = new EquipmentSlot[]
	{
		EquipmentSlot.FaceCover
	};

	// Token: 0x0400A056 RID: 41046
	[NonSerialized]
	public static EquipmentSlot[] EquipmentSlot_4 = new EquipmentSlot[]
	{
		EquipmentSlot.Earpiece
	};

	// Token: 0x0400A057 RID: 41047
	[NonSerialized]
	public static EquipmentSlot[] EquipmentSlot_5 = new EquipmentSlot[]
	{
		EquipmentSlot.Backpack
	};

	// Token: 0x0400A058 RID: 41048
	[NonSerialized]
	public static EquipmentSlot[] EquipmentSlot_6 = new EquipmentSlot[]
	{
		EquipmentSlot.TacticalVest
	};

	// Token: 0x0400A059 RID: 41049
	[NonSerialized]
	public static EquipmentSlot[] EquipmentSlot_7 = new EquipmentSlot[]
	{
		EquipmentSlot.Scabbard
	};

	// Token: 0x0400A05A RID: 41050
	[NonSerialized]
	public static EquipmentSlot[] EquipmentSlot_8 = new EquipmentSlot[]
	{
		EquipmentSlot.ArmBand
	};

	// Token: 0x0400A05B RID: 41051
	[NonSerialized]
	public static EquipmentSlot[] EquipmentSlot_9 = new EquipmentSlot[]
	{
		EquipmentSlot.Holster
	};

	// Token: 0x0400A05C RID: 41052
	[NonSerialized]
	public static EquipmentSlot[] EquipmentSlot_10 = new EquipmentSlot[]
	{
		EquipmentSlot.FirstPrimaryWeapon,
		EquipmentSlot.SecondPrimaryWeapon,
		EquipmentSlot.Holster
	};

	// Token: 0x0400A05D RID: 41053
	[NonSerialized]
	public static EquipmentSlot[] EquipmentSlot_11 = new EquipmentSlot[]
	{
		EquipmentSlot.SecondPrimaryWeapon,
		EquipmentSlot.Holster
	};

	// Token: 0x0400A05E RID: 41054
	[NonSerialized]
	public static EquipmentSlot[] EquipmentSlot_12 = new EquipmentSlot[]
	{
		EquipmentSlot.SecuredContainer
	};

	// Token: 0x0200317D RID: 12669
	[CompilerGenerated]
	[Serializable]
	public class Class2411
	{
		// Token: 0x06014149 RID: 82249 RVA: 0x00252329 File Offset: 0x00250529
		public ECurrencyType method_0(ECurrencyType x)
		{
			return x;
		}

		// Token: 0x0601414A RID: 82250 RVA: 0x0025232C File Offset: 0x0025052C
		public int method_1(ECurrencyType x)
		{
			return 0;
		}

		// Token: 0x0601414B RID: 82251 RVA: 0x0025232F File Offset: 0x0025052F
		public bool method_2(GClass3393 x)
		{
			return x != null;
		}

		// Token: 0x0601414C RID: 82252 RVA: 0x006E1EF0 File Offset: 0x006E00F0
		public int method_3(ThrowWeapItemClass x, ThrowWeapItemClass y)
		{
			return x.ThrowType.CompareTo(y.ThrowType);
		}

		// Token: 0x04010B99 RID: 68505
		public static readonly GClass3373.Class2411 class2411_0 = new GClass3373.Class2411();

		// Token: 0x04010B9A RID: 68506
		public static Func<ECurrencyType, ECurrencyType> func_0;

		// Token: 0x04010B9B RID: 68507
		public static Func<ECurrencyType, int> func_1;

		// Token: 0x04010B9C RID: 68508
		public static Func<GClass3393, bool> func_2;

		// Token: 0x04010B9D RID: 68509
		public static Comparison<ThrowWeapItemClass> comparison_0;
	}

	// Token: 0x0200317E RID: 12670
	[CompilerGenerated]
	public class Class2412
	{
		// Token: 0x0601414E RID: 82254 RVA: 0x0025233D File Offset: 0x0025053D
		public bool method_0(Slot slot)
		{
			return slot.ContainedItem == this.item;
		}

		// Token: 0x04010B9E RID: 68510
		public Item item;
	}

	// Token: 0x0200317F RID: 12671
	[CompilerGenerated]
	public class Class2413
	{
		// Token: 0x06014150 RID: 82256 RVA: 0x00252355 File Offset: 0x00250555
		public bool method_0(Slot slot)
		{
			return slot.CheckCompatibility(this.item);
		}

		// Token: 0x04010B9F RID: 68511
		public Item item;

		// Token: 0x04010BA0 RID: 68512
		public Func<Slot, bool> func_0;
	}

	// Token: 0x02003180 RID: 12672
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct896
	{
		// Token: 0x04010BA1 RID: 68513
		public Slot slot;

		// Token: 0x04010BA2 RID: 68514
		public Item newItem;
	}

	// Token: 0x02003181 RID: 12673
	[CompilerGenerated]
	public class Class2414
	{
		// Token: 0x06014152 RID: 82258 RVA: 0x006E1F1C File Offset: 0x006E011C
		public GClass3393 method_0(StashGridClass grid)
		{
			GClass3393 gclass = grid.FindLocationForItem(this.item);
			if (gclass == null)
			{
				return null;
			}
			if (!InteractionsHandlerClass.DestinationCheck(this.item.Parent, gclass, this.inventoryController).Value)
			{
				return null;
			}
			return gclass;
		}

		// Token: 0x04010BA3 RID: 68515
		public Item item;

		// Token: 0x04010BA4 RID: 68516
		public InventoryController inventoryController;
	}
}
