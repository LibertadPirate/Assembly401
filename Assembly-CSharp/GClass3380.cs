using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001A73 RID: 6771
public abstract class GClass3380
{
	// Token: 0x0600CE3E RID: 52798 RVA: 0x001FFD73 File Offset: 0x001FDF73
	public static int GetIndexOfItemType(this Item i)
	{
		return GClass3381.IndexOf(i.GetType());
	}

	// Token: 0x0600CE3F RID: 52799 RVA: 0x001FFD80 File Offset: 0x001FDF80
	public static IEnumerable<T> GetComponents<T>(this IEnumerable<Item> items) where T : class, IItemComponent
	{
		GClass3380.Class2432<T> @class = new GClass3380.Class2432<T>(-2);
		@class.ienumerable_1 = items;
		return @class;
	}

	// Token: 0x0600CE40 RID: 52800 RVA: 0x001FFD90 File Offset: 0x001FDF90
	public static IEnumerable<Item> GetAllItems(this Item topLevelItem)
	{
		GClass3380.Class2423 @class = new GClass3380.Class2423(-2);
		@class.item_2 = topLevelItem;
		return @class;
	}

	// Token: 0x0600CE41 RID: 52801 RVA: 0x001FFDA0 File Offset: 0x001FDFA0
	public static IEnumerable<Item> GetAllItemsFromCollection(this GClass3248 topLevelCollection)
	{
		GClass3380.Class2425 @class = new GClass3380.Class2425(-2);
		@class.gclass3248_1 = topLevelCollection;
		return @class;
	}

	// Token: 0x0600CE42 RID: 52802 RVA: 0x001FFDB0 File Offset: 0x001FDFB0
	public static IEnumerable<Item> GetAllItemsFromGridItemCollectionNonAlloc(this GClass3120 gridItemCollection, List<Item> preAllocatedList)
	{
		GClass3380.Class2427 @class = new GClass3380.Class2427(-2);
		@class.gclass3120_1 = gridItemCollection;
		@class.list_1 = preAllocatedList;
		return @class;
	}

	// Token: 0x0600CE43 RID: 52803 RVA: 0x001FFDC7 File Offset: 0x001FDFC7
	public static IEnumerable<Item> GetAllItems(this Item topLevelItem, [CanBeNull] Predicate<GClass3248> goInsideItemPredicate, [CanBeNull] Predicate<EFT.InventoryLogic.IContainer> goInsideContainerPredicate)
	{
		GClass3380.Class2424 @class = new GClass3380.Class2424(-2);
		@class.item_2 = topLevelItem;
		@class.predicate_1 = goInsideItemPredicate;
		@class.predicate_3 = goInsideContainerPredicate;
		return @class;
	}

	// Token: 0x0600CE44 RID: 52804 RVA: 0x001FFDE5 File Offset: 0x001FDFE5
	public static IEnumerable<Item> GetAllItems(this Item topLevelItem, Predicate<EFT.InventoryLogic.IContainer> goDeeperPredicate)
	{
		return topLevelItem.GetAllItems(null, goDeeperPredicate);
	}

	// Token: 0x0600CE45 RID: 52805 RVA: 0x001FFDEF File Offset: 0x001FDFEF
	public static IEnumerable<Item> GetAllItems(this Item topLevelItem, Predicate<GClass3248> goDeeperPredicate)
	{
		return topLevelItem.GetAllItems(goDeeperPredicate, null);
	}

	// Token: 0x0600CE46 RID: 52806 RVA: 0x001FFDF9 File Offset: 0x001FDFF9
	public static IEnumerable<Item> GetAllItemsFromCollections(this IEnumerable<GClass3248> topLevelCollections)
	{
		GClass3380.Class2426 @class = new GClass3380.Class2426(-2);
		@class.ienumerable_1 = topLevelCollections;
		return @class;
	}

	// Token: 0x0600CE47 RID: 52807 RVA: 0x005604FC File Offset: 0x0055E6FC
	public static void GetAllItemsFromCollectionsNonAlloc(this IEnumerable<GClass3248> topLevelCollections, List<Item> preAllocatedList)
	{
		foreach (GClass3248 topLevelCollection in topLevelCollections)
		{
			topLevelCollection.GetAllItemsFromCollectionNonAlloc(preAllocatedList);
		}
	}

	// Token: 0x0600CE48 RID: 52808 RVA: 0x001FFE09 File Offset: 0x001FE009
	public static IEnumerable<Item> GetMergedItemContent(this Item thisItem)
	{
		return thisItem.GetAllItems(new Predicate<EFT.InventoryLogic.IContainer>(GClass3113.MergesWithChildren));
	}

	// Token: 0x0600CE49 RID: 52809 RVA: 0x001FFE1D File Offset: 0x001FE01D
	public static IEnumerable<Item> GetNotMergedItems(this Item thisItem)
	{
		return thisItem.GetAllItems(new Predicate<EFT.InventoryLogic.IContainer>(GClass3113.NotMergedWithChildren));
	}

	// Token: 0x0600CE4A RID: 52810 RVA: 0x00560544 File Offset: 0x0055E744
	public static void GetAllItemsNonAlloc<T>(this Item thisItem, [NotNull] List<T> preAllocatedList, bool onlyMerged = false, bool includeParent = true) where T : Item
	{
		if (includeParent)
		{
			T t = thisItem as T;
			if (t != null)
			{
				preAllocatedList.Add(t);
			}
		}
		CompoundItem compoundItem = thisItem as CompoundItem;
		if (compoundItem == null)
		{
			return;
		}
		foreach (EFT.InventoryLogic.IContainer container in compoundItem.Containers)
		{
			if (!onlyMerged || container.MergesWithChildren())
			{
				foreach (Item thisItem2 in container.Items)
				{
					thisItem2.GetAllItemsNonAlloc(preAllocatedList, onlyMerged, true);
				}
			}
		}
	}

	// Token: 0x0600CE4B RID: 52811 RVA: 0x00560604 File Offset: 0x0055E804
	public static void GetAllItemsFromCollectionNonAlloc(this GClass3248 topLevelCollection, List<Item> preAllocatedList)
	{
		if (topLevelCollection == null)
		{
			return;
		}
		preAllocatedList.Add(topLevelCollection);
		foreach (EFT.InventoryLogic.IContainer container in topLevelCollection.Containers)
		{
			foreach (Item thisItem in container.Items)
			{
				thisItem.GetAllItemsNonAlloc(preAllocatedList, false, true);
			}
		}
	}

	// Token: 0x0600CE4C RID: 52812 RVA: 0x001FFE31 File Offset: 0x001FE031
	public static IEnumerable<Item> GetTopLevelItemsFromCollection(this GClass3248 topLevelCollection)
	{
		GClass3380.Class2437 @class = new GClass3380.Class2437(-2);
		@class.gclass3248_1 = topLevelCollection;
		return @class;
	}

	// Token: 0x0600CE4D RID: 52813 RVA: 0x00560694 File Offset: 0x0055E894
	public static void GetAllAssembledItems<T>(this Item thisItem, [NotNull] List<T> preAllocatedList) where T : Item
	{
		T t = thisItem as T;
		if (t != null)
		{
			preAllocatedList.Add(t);
		}
		CompoundItem compoundItem = thisItem as CompoundItem;
		if (compoundItem == null)
		{
			return;
		}
		foreach (EFT.InventoryLogic.IContainer container in compoundItem.Containers)
		{
			if (!container.MergesWithChildren())
			{
				foreach (Item thisItem2 in container.Items)
				{
					thisItem2.GetAllAssembledItems(preAllocatedList);
				}
			}
		}
	}

	// Token: 0x0600CE4E RID: 52814 RVA: 0x001FFE41 File Offset: 0x001FE041
	public static IEnumerable<Item> GetFirstLevelItems(this GClass3248 rootItem)
	{
		GClass3380.Class2435 @class = new GClass3380.Class2435(-2);
		@class.gclass3248_1 = rootItem;
		return @class;
	}

	// Token: 0x0600CE4F RID: 52815 RVA: 0x001FFE51 File Offset: 0x001FE051
	public static IEnumerable<Item> smethod_0(Item rootItem)
	{
		GClass3380.Class2436 @class = new GClass3380.Class2436(-2);
		@class.item_2 = rootItem;
		return @class;
	}

	// Token: 0x0600CE50 RID: 52816 RVA: 0x001FFE61 File Offset: 0x001FE061
	public static IEnumerable<EFT.InventoryLogic.IContainer> smethod_1(EFT.InventoryLogic.IContainer rootContainer)
	{
		GClass3380.Class2434 @class = new GClass3380.Class2434(-2);
		@class.icontainer_2 = rootContainer;
		return @class;
	}

	// Token: 0x0600CE51 RID: 52817 RVA: 0x001FFE71 File Offset: 0x001FE071
	public static IEnumerable<EFT.InventoryLogic.IContainer> GetFirstLevelContainers(this GClass3248 rootItem)
	{
		GClass3380.Class2433 @class = new GClass3380.Class2433(-2);
		@class.gclass3248_1 = rootItem;
		return @class;
	}

	// Token: 0x0600CE52 RID: 52818 RVA: 0x0056074C File Offset: 0x0055E94C
	public static bool IsEmpty(this Item item)
	{
		CompoundItem compoundItem = item as CompoundItem;
		return compoundItem == null || compoundItem.IsEmpty;
	}

	// Token: 0x0600CE53 RID: 52819 RVA: 0x001FFE81 File Offset: 0x001FE081
	public static bool IsNotEmpty(this Item item)
	{
		return !item.IsEmpty();
	}

	// Token: 0x0600CE54 RID: 52820 RVA: 0x0056076C File Offset: 0x0055E96C
	public static void GetAllAssembledItemsNonAlloc(this Item thisItem, [NotNull] List<Item> preAllocatedList)
	{
		preAllocatedList.Add(thisItem);
		CompoundItem compoundItem = thisItem as CompoundItem;
		if (compoundItem == null)
		{
			return;
		}
		foreach (EFT.InventoryLogic.IContainer container in compoundItem.Containers)
		{
			if (!container.MergesWithChildren())
			{
				foreach (Item thisItem2 in container.Items)
				{
					thisItem2.GetAllAssembledItemsNonAlloc(preAllocatedList);
				}
			}
		}
	}

	// Token: 0x0600CE55 RID: 52821 RVA: 0x00560808 File Offset: 0x0055EA08
	public static void GetItemComponentsInChildrenNonAlloc<T>(this Item thisItem, [NotNull] List<T> preAllocatedList, bool onlyMerged = true) where T : GClass3379
	{
		if (thisItem == null)
		{
			return;
		}
		T itemComponent = thisItem.GetItemComponent<T>();
		if (itemComponent != null)
		{
			preAllocatedList.Add(itemComponent);
		}
		CompoundItem compoundItem = thisItem as CompoundItem;
		if (compoundItem == null)
		{
			return;
		}
		foreach (EFT.InventoryLogic.IContainer container in compoundItem.Containers)
		{
			if (!onlyMerged || container.MergesWithChildren())
			{
				foreach (Item thisItem2 in container.Items)
				{
					thisItem2.GetItemComponentsInChildrenNonAlloc(preAllocatedList, onlyMerged);
				}
			}
		}
	}

	// Token: 0x0600CE56 RID: 52822 RVA: 0x001FFE8C File Offset: 0x001FE08C
	public static IEnumerable<T> GetItemComponentsInChildren<T>(this Item thisItem, bool onlyMerged = true) where T : class, IItemComponent
	{
		return (onlyMerged ? thisItem.GetAllItems(new Predicate<EFT.InventoryLogic.IContainer>(GClass3113.MergesWithChildren)) : thisItem.GetAllItems()).GetComponents<T>();
	}

	// Token: 0x0600CE57 RID: 52823 RVA: 0x005608C0 File Offset: 0x0055EAC0
	public static bool CheckForLockable(this Item item, out LockableComponent lockable)
	{
		lockable = null;
		foreach (Item item2 in item.GetAllParentItems(true))
		{
			LockableComponent itemComponent = item2.GetItemComponent<LockableComponent>();
			if (itemComponent != null)
			{
				lockable = itemComponent;
				return !itemComponent.Locked;
			}
		}
		return true;
	}

	// Token: 0x0600CE58 RID: 52824 RVA: 0x001FFEB0 File Offset: 0x001FE0B0
	[CanBeNull]
	public static Item GetRootItem(this ItemAddress itemAddress)
	{
		if (!(itemAddress is GClass3390))
		{
			return itemAddress.Container.ParentItem.GetRootItem();
		}
		return null;
	}

	// Token: 0x0600CE59 RID: 52825 RVA: 0x00560928 File Offset: 0x0055EB28
	public static bool IsChildOf(this ItemAddress itemAddress, Item rootItem, bool notMergedWithThisItem = false)
	{
		if (rootItem == null)
		{
			return false;
		}
		while (itemAddress != null && !(itemAddress is GClass3390))
		{
			EFT.InventoryLogic.IContainer container = itemAddress.Container;
			Item parentItem = container.ParentItem;
			if (parentItem == rootItem)
			{
				return true;
			}
			if (notMergedWithThisItem && container.MergesWithChildren())
			{
				return false;
			}
			itemAddress = parentItem.CurrentAddress;
		}
		return false;
	}

	// Token: 0x0600CE5A RID: 52826 RVA: 0x001FFECC File Offset: 0x001FE0CC
	public static Item GetRootItem(this Item item)
	{
		return item.GetAllParentItemsAndSelf(true).LastOrDefault<Item>() ?? item;
	}

	// Token: 0x0600CE5B RID: 52827 RVA: 0x00560978 File Offset: 0x0055EB78
	[CanBeNull]
	public static Item GetNotMergedParent(this Item item)
	{
		if (item.Parent is GClass3390)
		{
			return null;
		}
		Item rootMergedItem = item.GetRootMergedItem();
		if (rootMergedItem.Parent is GClass3390)
		{
			return null;
		}
		return rootMergedItem.Parent.Container.ParentItem;
	}

	// Token: 0x0600CE5C RID: 52828 RVA: 0x005609BC File Offset: 0x0055EBBC
	public static Item GetRootMergedItem(this Item item)
	{
		EFT.InventoryLogic.IContainer container = item.Parent.Container;
		Item item2 = item;
		while (container.MergesWithChildren())
		{
			item2 = container.ParentItem;
			ItemAddress parent = item2.Parent;
			if (parent is GClass3390)
			{
				return item2;
			}
			container = parent.Container;
		}
		return item2;
	}

	// Token: 0x0600CE5D RID: 52829 RVA: 0x00560A04 File Offset: 0x0055EC04
	public static bool TryGetRootMergedItem(this ItemAddress address, out Item item)
	{
		EFT.InventoryLogic.IContainer container = address.Container;
		bool result = container.MergesWithChildren();
		item = (container.MergesWithChildren() ? container.ParentItem.GetRootMergedItem() : null);
		return result;
	}

	// Token: 0x0600CE5E RID: 52830 RVA: 0x001FFEDF File Offset: 0x001FE0DF
	public static IEnumerable<ItemAddress> GetAllParentLocations(this Item item, bool onlyMerged = false)
	{
		while (!(item.Parent is GClass3390) && item.Parent.Container.ParentItem.CurrentAddress != null && (!onlyMerged || item.Parent.Container.MergesWithChildren()))
		{
			yield return item.Parent;
			item = item.Parent.Container.ParentItem;
		}
		yield break;
	}

	// Token: 0x0600CE5F RID: 52831 RVA: 0x001FFEF6 File Offset: 0x001FE0F6
	public static IEnumerable<ItemAddress> GetAllParentLocations(this ItemAddress location, bool onlyMerged = false)
	{
		yield return location;
		while (location != null && !(location is GClass3390) && (!onlyMerged || location.Container.MergesWithChildren()))
		{
			location = location.Container.ParentItem.CurrentAddress;
			if (location != null)
			{
				yield return location;
			}
		}
		yield break;
	}

	// Token: 0x0600CE60 RID: 52832 RVA: 0x001FFF0D File Offset: 0x001FE10D
	public static IEnumerable<Item> GetAllParentItems(this ItemAddress location, bool onlyMerged = false)
	{
		while (location != null && !(location is GClass3390))
		{
			Item parentItem = location.Container.ParentItem;
			if (onlyMerged && (!location.Container.MergesWithChildren() || parentItem is InventoryEquipment))
			{
				yield break;
			}
			yield return parentItem;
			location = location.Container.ParentItem.CurrentAddress;
		}
		yield break;
	}

	// Token: 0x0600CE61 RID: 52833 RVA: 0x001FFF24 File Offset: 0x001FE124
	public static IEnumerable<Item> GetAllParentItemsAndSelf(this Item item, bool onlyMerged = false)
	{
		GClass3380.Class2429 @class = new GClass3380.Class2429(-2);
		@class.item_2 = item;
		@class.bool_1 = onlyMerged;
		return @class;
	}

	// Token: 0x0600CE62 RID: 52834 RVA: 0x001FFF3B File Offset: 0x001FE13B
	public static IEnumerable<Item> GetAllParentItems(this Item item, bool onlyMerged = false)
	{
		if (item.CurrentAddress == null)
		{
			return Enumerable.Empty<Item>();
		}
		return item.Parent.GetAllParentItems(onlyMerged);
	}

	// Token: 0x0600CE63 RID: 52835 RVA: 0x00560A38 File Offset: 0x0055EC38
	public static bool IsEquipmentAddress(this Inventory inventory, ItemAddress to, out InventoryEquipment parentEquipment)
	{
		if (to == null || to is GClass3390)
		{
			parentEquipment = null;
			return false;
		}
		parentEquipment = to.GetAllParentItems(false).OfType<InventoryEquipment>().FirstOrDefault<InventoryEquipment>();
		if (parentEquipment == null)
		{
			return false;
		}
		if (parentEquipment == inventory.Equipment)
		{
			return true;
		}
		foreach (KeyValuePair<EAreaType, CompoundItem> keyValuePair in inventory.HideoutAreaStashes.EmptyIfNull<KeyValuePair<EAreaType, CompoundItem>>())
		{
			EAreaType eareaType;
			CompoundItem compoundItem;
			keyValuePair.Deconstruct(out eareaType, out compoundItem);
			CompoundItem possibleParent = compoundItem;
			if (parentEquipment.IsChildOf(possibleParent))
			{
				return true;
			}
		}
		parentEquipment = null;
		return false;
	}

	// Token: 0x0600CE64 RID: 52836 RVA: 0x001FFF57 File Offset: 0x001FE157
	public static T CloneVisibleItem<T>(this T originalItem) where T : Item
	{
		return GClass3380.smethod_2<T>(originalItem, null, true, false);
	}

	// Token: 0x0600CE65 RID: 52837 RVA: 0x001FFF62 File Offset: 0x001FE162
	public static T CloneItem<T>(this T originalItem, IIdGenerator idGenerator = null) where T : Item
	{
		return GClass3380.smethod_2<T>(originalItem, idGenerator, false, false);
	}

	// Token: 0x0600CE66 RID: 52838 RVA: 0x001FFF6D File Offset: 0x001FE16D
	public static T CloneItemWithSameId<T>(this T originalItem) where T : Item
	{
		return GClass3380.smethod_2<T>(originalItem, GClass3380.Class2421.Instance, false, false);
	}

	// Token: 0x0600CE67 RID: 52839 RVA: 0x001FFF7C File Offset: 0x001FE17C
	public static T CloneBodyItem<T>(this T originalItem) where T : Item
	{
		return GClass3380.smethod_2<T>(originalItem, null, false, true);
	}

	// Token: 0x0600CE68 RID: 52840 RVA: 0x00560AE0 File Offset: 0x0055ECE0
	public static IEnumerable<string> GetPrefabPathsWithChildren(this Item item)
	{
		CompoundItem compoundItem = item as CompoundItem;
		if (compoundItem == null)
		{
			return new string[]
			{
				item.Prefab.path
			};
		}
		return compoundItem.GetAllItemsFromCollection().Where(new Func<Item, bool>(GClass3380.Class2422.class2422_0.method_0)).Select(new Func<Item, string>(GClass3380.Class2422.class2422_0.method_1)).Concat(new string[]
		{
			compoundItem.Prefab.path
		}).ToArray<string>();
	}

	// Token: 0x0600CE69 RID: 52841 RVA: 0x00560B78 File Offset: 0x0055ED78
	public static DependencyGraphClass<IEasyBundle>.GClass1661 GetAllBundleTokens(this Item item)
	{
		return Singleton<IEasyAssets>.Instance.Retain(item.GetPrefabPathsWithChildren(), null, default(CancellationToken));
	}

	// Token: 0x0600CE6A RID: 52842 RVA: 0x001FFF87 File Offset: 0x001FE187
	public static string GetTruncatedWeightString(this Item item)
	{
		return string.Format("{0:0.000}", item.TotalWeight);
	}

	// Token: 0x0600CE6B RID: 52843 RVA: 0x001FFF9E File Offset: 0x001FE19E
	public static string GetSingleItemWeightString(this Item item)
	{
		return string.Format("{0:0.000}", item.TotalWeight / (float)Math.Max(item.StackObjectsCount, 1));
	}

	// Token: 0x0600CE6C RID: 52844 RVA: 0x00560BA0 File Offset: 0x0055EDA0
	public static int GetRandomAnimationVariant(this Item item)
	{
		AnimationVariantsComponent itemComponent = item.GetItemComponent<AnimationVariantsComponent>();
		if (itemComponent == null)
		{
			return 0;
		}
		return UnityEngine.Random.Range(0, 2147483646) % itemComponent.VariantsNumber;
	}

	// Token: 0x0600CE6D RID: 52845 RVA: 0x00560BCC File Offset: 0x0055EDCC
	public static bool IsChildOf(this Item item, Item possibleParent)
	{
		if (possibleParent == null)
		{
			return false;
		}
		int num = 1000;
		while (--num > 0)
		{
			if (item.CurrentAddress == null)
			{
				return false;
			}
			Item parentItem = item.Parent.Container.ParentItem;
			if (parentItem == null || item.Parent is GClass3390)
			{
				return false;
			}
			if (parentItem == possibleParent)
			{
				return true;
			}
			item = parentItem;
		}
		if (num <= 0)
		{
			Debug.LogError("IsChildOf sanity check failed");
		}
		return false;
	}

	// Token: 0x0600CE6E RID: 52846 RVA: 0x00560C38 File Offset: 0x0055EE38
	public static bool ParentRecursiveCheck(this Item item, [NotNull] Item containerItem)
	{
		ItemAddress itemAddress = containerItem.CurrentAddress;
		while (itemAddress != null && !(itemAddress is GClass3390))
		{
			if (!itemAddress.Container.Filters.CheckItemExcludedFilter(item))
			{
				return false;
			}
			EFT.InventoryLogic.IContainer container = itemAddress.Container;
			ItemAddress itemAddress2;
			if (container == null)
			{
				itemAddress2 = null;
			}
			else
			{
				Item parentItem = container.ParentItem;
				itemAddress2 = ((parentItem != null) ? parentItem.CurrentAddress : null);
			}
			itemAddress = itemAddress2;
		}
		return true;
	}

	// Token: 0x0600CE6F RID: 52847 RVA: 0x00560C90 File Offset: 0x0055EE90
	public static bool Contains(this CompoundItem container, Item item)
	{
		using (IEnumerator<Item> enumerator = item.GetAllParentItems(false).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == container)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600CE70 RID: 52848 RVA: 0x00560CE4 File Offset: 0x0055EEE4
	public static bool IncompatibleByMalfunction(this Weapon weapon, Item mod)
	{
		if (!(mod is MagazineItemClass) || weapon.MalfState.State == Weapon.EMalfunctionState.None || weapon.ReloadMode != Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport)
		{
			if (mod is MagazineItemClass)
			{
				if (weapon.MalfState.State == Weapon.EMalfunctionState.Feed)
				{
					return true;
				}
			}
			return mod is AmmoItemClass && weapon.MalfState.State > Weapon.EMalfunctionState.None;
		}
		return true;
	}

	// Token: 0x0600CE71 RID: 52849 RVA: 0x00560D44 File Offset: 0x0055EF44
	public static T smethod_2<T>(T originalItem, IIdGenerator idGenerator = null, bool skipInvisibleContent = false, bool resetSpawnedInSession = false) where T : Item
	{
		ItemFactoryClass instance = Singleton<ItemFactoryClass>.Instance;
		MongoID mongoID;
		if (idGenerator == null)
		{
			mongoID = MongoID.Generate(false);
		}
		else if (idGenerator is GClass3380.Class2421)
		{
			mongoID = originalItem.Id;
		}
		else
		{
			mongoID = idGenerator.NextId;
		}
		AmmoItemClass ammoItemClass = originalItem as AmmoItemClass;
		T t;
		if (ammoItemClass != null)
		{
			t = (ammoItemClass.Clone(mongoID) as T);
		}
		else
		{
			GClass3367 gclass = originalItem as GClass3367;
			if (gclass != null)
			{
				GClass1924 gclass2 = gclass.GetInfo().ToDescriptor();
				gclass2.Id = mongoID;
				t = (new GClass3367(new GClass1802(gclass2)) as T);
			}
			else
			{
				t = (T)((object)instance.CreateItem(mongoID, originalItem.TemplateId, instance.GetDiff(originalItem)));
			}
			GClass3248 gclass3 = originalItem as GClass3248;
			if (gclass3 != null && (!skipInvisibleContent || !originalItem.HideEntrails))
			{
				foreach (EFT.InventoryLogic.IContainer container in gclass3.Containers)
				{
					EFT.InventoryLogic.IContainer container2 = (t as GClass3248).GetContainer(container.ID);
					Slot slot = container as Slot;
					if (slot == null)
					{
						StashGridClass stashGridClass = container as StashGridClass;
						if (stashGridClass == null)
						{
							StackSlot stackSlot = container as StackSlot;
							if (stackSlot == null)
							{
								continue;
							}
							using (IEnumerator<Item> enumerator2 = stackSlot.Items.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									Item originalItem2 = enumerator2.Current;
									((StackSlot)container2).Add(GClass3380.smethod_2<Item>(originalItem2, idGenerator, skipInvisibleContent, resetSpawnedInSession), false);
								}
								continue;
							}
						}
						using (IEnumerator<KeyValuePair<Item, LocationInGrid>> enumerator3 = stashGridClass.ContainedItems.GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								KeyValuePair<Item, LocationInGrid> keyValuePair = enumerator3.Current;
								((StashGridClass)container2).AddItemWithoutRestrictions(GClass3380.smethod_2<Item>(keyValuePair.Key, idGenerator, skipInvisibleContent, resetSpawnedInSession), keyValuePair.Value);
							}
							continue;
						}
					}
					Item containedItem = slot.ContainedItem;
					if (containedItem != null)
					{
						((Slot)container2).AddWithoutRestrictions(GClass3380.smethod_2<Item>(containedItem, idGenerator, skipInvisibleContent, resetSpawnedInSession));
					}
				}
			}
		}
		if (t == null)
		{
			return default(T);
		}
		t.StackObjectsCount = originalItem.StackObjectsCount;
		if (!resetSpawnedInSession)
		{
			t.SpawnedInSession = originalItem.SpawnedInSession;
		}
		return t;
	}

	// Token: 0x02003188 RID: 12680
	public class Class2421 : IIdGenerator
	{
		// Token: 0x17003269 RID: 12905
		// (get) Token: 0x0601417A RID: 82298 RVA: 0x006E2408 File Offset: 0x006E0608
		public MongoID NextId
		{
			get
			{
				throw new Exception("Id generation error.");
			}
		}

		// Token: 0x0601417C RID: 82300 RVA: 0x002524E0 File Offset: 0x002506E0
		public void RollBack()
		{
		}

		// Token: 0x04010BC4 RID: 68548
		public static GClass3380.Class2421 Instance = new GClass3380.Class2421();
	}

	// Token: 0x02003189 RID: 12681
	[CompilerGenerated]
	[Serializable]
	public class Class2422
	{
		// Token: 0x06014180 RID: 82304 RVA: 0x00252502 File Offset: 0x00250702
		public bool method_0(Item x)
		{
			return x.Prefab != ResourceKey.EmptyResourceKey;
		}

		// Token: 0x06014181 RID: 82305 RVA: 0x00252514 File Offset: 0x00250714
		public string method_1(Item x)
		{
			return x.Prefab.path;
		}

		// Token: 0x04010BC5 RID: 68549
		public static readonly GClass3380.Class2422 class2422_0 = new GClass3380.Class2422();

		// Token: 0x04010BC6 RID: 68550
		public static Func<Item, bool> func_0;

		// Token: 0x04010BC7 RID: 68551
		public static Func<Item, string> func_1;
	}
}
