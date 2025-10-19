using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001906 RID: 6406
public class StashGridClass : EFT.InventoryLogic.IContainer, IItemContainer
{
	// Token: 0x1400035D RID: 861
	// (add) Token: 0x0600C744 RID: 51012 RVA: 0x00550540 File Offset: 0x0054E740
	// (remove) Token: 0x0600C745 RID: 51013 RVA: 0x00550578 File Offset: 0x0054E778
	public event Action<int, int> OnResize
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = this.action_0;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int, int>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = this.action_0;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int, int>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002054 RID: 8276
	// (get) Token: 0x0600C746 RID: 51014 RVA: 0x001FB6E2 File Offset: 0x001F98E2
	public IReadOnlyList<bool> Layout
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x17002055 RID: 8277
	// (get) Token: 0x0600C747 RID: 51015 RVA: 0x001FB6EA File Offset: 0x001F98EA
	public virtual bool CanStretchVertically { get; }

	// Token: 0x17002056 RID: 8278
	// (get) Token: 0x0600C748 RID: 51016 RVA: 0x001FB6F2 File Offset: 0x001F98F2
	public bool CanStretchHorizontally { get; }

	// Token: 0x17002057 RID: 8279
	// (get) Token: 0x0600C749 RID: 51017 RVA: 0x001FB6FA File Offset: 0x001F98FA
	// (set) Token: 0x0600C74A RID: 51018 RVA: 0x001FB702 File Offset: 0x001F9902
	public int GridWidth { get; set; }

	// Token: 0x17002058 RID: 8280
	// (get) Token: 0x0600C74B RID: 51019 RVA: 0x001FB70B File Offset: 0x001F990B
	// (set) Token: 0x0600C74C RID: 51020 RVA: 0x001FB713 File Offset: 0x001F9913
	public int GridHeight { get; set; }

	// Token: 0x17002059 RID: 8281
	// (get) Token: 0x0600C74D RID: 51021 RVA: 0x001FB71C File Offset: 0x001F991C
	// (set) Token: 0x0600C74E RID: 51022 RVA: 0x001FB724 File Offset: 0x001F9924
	public int? MaxItemsCount { get; set; }

	// Token: 0x1700205A RID: 8282
	// (get) Token: 0x0600C74F RID: 51023 RVA: 0x001FB72D File Offset: 0x001F992D
	public virtual GClass3120 ItemCollection { get; } = new GClass3120();

	// Token: 0x1700205B RID: 8283
	// (get) Token: 0x0600C750 RID: 51024 RVA: 0x001FB735 File Offset: 0x001F9935
	public GClass3120 ContainedItems
	{
		get
		{
			return this.ItemCollection;
		}
	}

	// Token: 0x1700205C RID: 8284
	// (get) Token: 0x0600C751 RID: 51025 RVA: 0x001FB73D File Offset: 0x001F993D
	public IEnumerable<Item> Items
	{
		get
		{
			return this.ItemCollection.Keys;
		}
	}

	// Token: 0x0600C752 RID: 51026 RVA: 0x001FB74A File Offset: 0x001F994A
	public bool TryFindItem(string itemId, out Item item)
	{
		return this.ItemCollection.TryFindItem(itemId, out item);
	}

	// Token: 0x0600C753 RID: 51027 RVA: 0x001FB759 File Offset: 0x001F9959
	public bool TryFindItem(Func<Item, bool> predicate, out Item item)
	{
		item = null;
		return this.ItemCollection.Count != 0 && this.ItemCollection.TryFindItem(predicate, out item);
	}

	// Token: 0x1700205D RID: 8285
	// (get) Token: 0x0600C754 RID: 51028 RVA: 0x001FB77A File Offset: 0x001F997A
	public EParentMergeType MergeContainerWithChildren
	{
		get
		{
			return EParentMergeType.InheritFromItem;
		}
	}

	// Token: 0x1700205E RID: 8286
	// (get) Token: 0x0600C755 RID: 51029 RVA: 0x001FB77D File Offset: 0x001F997D
	public ItemFilter[] Filters { get; }

	// Token: 0x1700205F RID: 8287
	// (get) Token: 0x0600C756 RID: 51030 RVA: 0x001FB785 File Offset: 0x001F9985
	public CompoundItem ParentItem { get; }

	// Token: 0x17002060 RID: 8288
	// (get) Token: 0x0600C757 RID: 51031 RVA: 0x001FB78D File Offset: 0x001F998D
	public IEnumerable<Item> OverlappingItems
	{
		get
		{
			return this.HashSet_0.EmptyIfNull<Item>();
		}
	}

	// Token: 0x17002061 RID: 8289
	// (get) Token: 0x0600C758 RID: 51032 RVA: 0x001FB79A File Offset: 0x001F999A
	public IEnumerable<Item> OutOfBoundsItems
	{
		get
		{
			return this.HashSet_1.EmptyIfNull<Item>();
		}
	}

	// Token: 0x17002062 RID: 8290
	// (get) Token: 0x0600C759 RID: 51033 RVA: 0x001FB7A7 File Offset: 0x001F99A7
	public string ID { get; }

	// Token: 0x17002063 RID: 8291
	// (get) Token: 0x0600C75A RID: 51034 RVA: 0x001FB7AF File Offset: 0x001F99AF
	public Item ParentItem
	{
		get
		{
			return this.ParentItem;
		}
	}

	// Token: 0x0600C75B RID: 51035 RVA: 0x005505B0 File Offset: 0x0054E7B0
	public StashGridClass(string id, int gridWidth, int gridHeight, bool canStretchVertically, bool canStretchHorizontally, ItemFilter[] filters, CompoundItem parentItem, int maxItemsCount = -1)
	{
		this.ID = id;
		this.CanStretchVertically = canStretchVertically;
		this.CanStretchHorizontally = canStretchHorizontally;
		this.ParentItem = parentItem;
		this.Filters = filters;
		this.GridWidth = gridWidth;
		this.GridHeight = gridHeight;
		if (maxItemsCount > 0)
		{
			this.MaxItemsCount = new int?(maxItemsCount);
		}
		else
		{
			this.MaxItemsCount = null;
		}
		int num = gridWidth * gridHeight;
		this.List_0 = new List<bool>(num);
		this.List_0.AddRange(Enumerable.Repeat<bool>(false, num));
		this.List_1 = new List<int>(num);
		this.List_1.AddRange(Enumerable.Repeat<int>(0, num));
		this.List_2 = new List<int>(num);
		this.List_2.AddRange(Enumerable.Repeat<int>(0, num));
		this.method_8();
	}

	// Token: 0x0600C75C RID: 51036 RVA: 0x0055068C File Offset: 0x0054E88C
	public StashGridClass(string id, int gridWidth, int gridHeight, bool canStretchVertically, ItemFilter[] filters, CompoundItem parentItem) : this(id, gridWidth, gridHeight, canStretchVertically, false, filters, parentItem, -1)
	{
	}

	// Token: 0x0600C75D RID: 51037 RVA: 0x005506AC File Offset: 0x0054E8AC
	public StashGridClass(StashGridClass grid, CompoundItem parentItem) : this(grid.ID, grid.GridWidth, grid.GridHeight, grid.CanStretchVertically, grid.CanStretchHorizontally, grid.Filters, parentItem, -1)
	{
	}

	// Token: 0x0600C75E RID: 51038 RVA: 0x001FB7B7 File Offset: 0x001F99B7
	public void RaiseResizeEvent()
	{
		Action<int, int> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this.GridWidth, this.GridHeight);
	}

	// Token: 0x0600C75F RID: 51039 RVA: 0x005506E8 File Offset: 0x0054E8E8
	public IEnumerable<KeyValuePair<Item, LocationInGrid>> GetItemsInRect(GStruct423 rect)
	{
		StashGridClass.Class2315 @class = new StashGridClass.Class2315();
		@class.rect = rect;
		return this.ItemCollection.Where(new Func<KeyValuePair<Item, LocationInGrid>, bool>(@class.method_0));
	}

	// Token: 0x0600C760 RID: 51040 RVA: 0x0055071C File Offset: 0x0054E91C
	public static bool smethod_0(Item item, LocationInGrid location, GStruct423 rect)
	{
		XYCellSizeStruct xycellSizeStruct = item.CalculateRotatedSize(location.r);
		return StashGridClass.smethod_1(new GStruct423(location.x, location.y, xycellSizeStruct.X, xycellSizeStruct.Y), rect);
	}

	// Token: 0x0600C761 RID: 51041 RVA: 0x0055075C File Offset: 0x0054E95C
	public static bool smethod_1(GStruct423 first, GStruct423 second)
	{
		return first.X < second.X + second.Width && second.X < first.X + first.Width && first.Y < second.Y + second.Height && second.Y < first.Y + first.Height;
	}

	// Token: 0x0600C762 RID: 51042 RVA: 0x001FB7D5 File Offset: 0x001F99D5
	public override string ToString()
	{
		return string.Format("grid {0} in {1}", this.ID, this.ParentItem);
	}

	// Token: 0x0600C763 RID: 51043 RVA: 0x001FB7ED File Offset: 0x001F99ED
	public bool TryFindLocationForItem(Item item, out ItemAddress location)
	{
		location = this.FindLocationForItem(item);
		return location != null;
	}

	// Token: 0x0600C764 RID: 51044 RVA: 0x005507C0 File Offset: 0x0054E9C0
	[CanBeNull]
	public GClass3393 FindLocationForItem(Item item)
	{
		if (!this.CheckCompatibility(item))
		{
			return null;
		}
		LocationInGrid locationInGrid = this.FindFreeSpace(item);
		if (!(locationInGrid != null))
		{
			return null;
		}
		return this.CreateItemAddress(locationInGrid);
	}

	// Token: 0x0600C765 RID: 51045 RVA: 0x001FB7FD File Offset: 0x001F99FD
	public virtual GClass3393 CreateItemAddress(LocationInGrid location)
	{
		return new StashGridClass.Class2458(this, location);
	}

	// Token: 0x0600C766 RID: 51046 RVA: 0x001FB806 File Offset: 0x001F9A06
	public ItemAddress CreateItemAddress_1(GClass1950 descriptor)
	{
		return this.CreateItemAddress(((GClass1954)descriptor).LocationInGrid);
	}

	// Token: 0x0600C767 RID: 51047 RVA: 0x005507F4 File Offset: 0x0054E9F4
	public virtual bool CheckCompatibility(Item item)
	{
		if (item.IsSpecialSlotOnly)
		{
			using (IEnumerator<ItemAddress> enumerator = this.ParentItem.GetAllParentLocations(false).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!(enumerator.Current is GClass3393))
					{
						return false;
					}
				}
				goto IL_44;
			}
			bool result;
			return result;
		}
		IL_44:
		CompoundItem compoundItem = item as CompoundItem;
		if (this.ParentItem.ForbidMissingVitalParts && compoundItem != null && compoundItem.MissingVitalParts.Any<Slot>())
		{
			return false;
		}
		if (this.ParentItem.ForbidNonEmptyContainers && compoundItem != null)
		{
			if (compoundItem.Grids.Any(new Func<StashGridClass, bool>(StashGridClass.Class2314.class2314_0.method_0)))
			{
				return false;
			}
		}
		return item.ParentRecursiveCheck(this.ParentItem) && this.Filters.CheckItemFilter(item);
	}

	// Token: 0x0600C768 RID: 51048 RVA: 0x005508D8 File Offset: 0x0054EAD8
	public GStruct154<GClass3415> AddAnywhere(Item item, EErrorHandlingType errorHandling)
	{
		GStruct154<GClass3415> result = this.AddInternal(item, this.FindFreeSpace(item), false, false);
		if (result.Succeeded)
		{
			return result;
		}
		switch (errorHandling)
		{
		case EErrorHandlingType.Ignore:
			break;
		case EErrorHandlingType.Log:
			Debug.LogError(result.Error);
			break;
		case EErrorHandlingType.Throw:
			throw new Exception(result.Error.ToString());
		default:
			throw new InvalidEnumArgumentException(errorHandling.ToString());
		}
		return result;
	}

	// Token: 0x0600C769 RID: 51049 RVA: 0x001FB819 File Offset: 0x001F9A19
	public GStruct154<GClass3415> Add(Item item, LocationInGrid location, bool simulate)
	{
		return this.AddInternal(item, location, simulate, false);
	}

	// Token: 0x0600C76A RID: 51050 RVA: 0x001FB825 File Offset: 0x001F9A25
	public GStruct154<GClass3415> AddItemWithoutRestrictions(Item item, LocationInGrid location)
	{
		return this.AddInternal(item, location, false, true);
	}

	// Token: 0x0600C76B RID: 51051 RVA: 0x00550948 File Offset: 0x0054EB48
	public virtual GStruct154<GClass3415> AddInternal(Item item, LocationInGrid location, bool simulate, bool ignoreRestrictions)
	{
		if (location == null)
		{
			return new StashGridClass.GClass1544(item, this);
		}
		if (!this.method_5(item, location))
		{
			StashGridClass.GClass1542 gclass = new StashGridClass.GClass1542(item, location, this);
			if (!ignoreRestrictions)
			{
				return gclass;
			}
			GClass3393 gclass2 = this.CreateItemAddress(location);
			item.CurrentAddress = gclass2;
			this.HashSet_1 = this.HashSet_1.AddElement(item);
			Debug.LogError(gclass.ToString());
			return new GClass3415(this, item, gclass2, item.StackObjectsCount, default(GStruct424), false);
		}
		else
		{
			if (!this.method_0(item, location))
			{
				StashGridClass.GClass1543 gclass3 = new StashGridClass.GClass1543(item, location, this);
				if (!ignoreRestrictions)
				{
					return gclass3;
				}
				Debug.LogError(gclass3.ToString());
				XYCellSizeStruct xycellSizeStruct = item.CalculateRotatedSize(location.r);
				GStruct423 rect = new GStruct423(location.x, location.y, xycellSizeStruct.X, xycellSizeStruct.Y);
				IEnumerable<KeyValuePair<Item, LocationInGrid>> itemsInRect = this.GetItemsInRect(rect);
				foreach (KeyValuePair<Item, LocationInGrid> keyValuePair in this.GetItemsInRect(rect))
				{
					Item item2;
					LocationInGrid locationInGrid;
					keyValuePair.Deconstruct(out item2, out locationInGrid);
					LocationInGrid locationInGrid2 = locationInGrid;
					if (locationInGrid2.x == location.x && locationInGrid2.y == location.y)
					{
						GClass3393 gclass4 = this.CreateItemAddress(location);
						item.CurrentAddress = gclass4;
						this.HashSet_1 = this.HashSet_1.AddElement(item);
						return new GClass3415(this, item, gclass4, item.StackObjectsCount, default(GStruct424), false);
					}
				}
				this.HashSet_0 = this.HashSet_0.AddElement(item);
				using (IEnumerator<KeyValuePair<Item, LocationInGrid>> enumerator = itemsInRect.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<Item, LocationInGrid> keyValuePair2 = enumerator.Current;
						this.HashSet_0 = this.HashSet_0.AddElement(keyValuePair2.Key);
					}
					goto IL_1F7;
				}
				GStruct154<GClass3415> result;
				return result;
			}
			IL_1F7:
			if (!ignoreRestrictions && !this.CheckCompatibility(item))
			{
				return new StashGridClass.GClass1545(item, this);
			}
			if (!ignoreRestrictions && this.MaxItemsCount != null)
			{
				int num = this.Items.Count<Item>();
				int? maxItemsCount = this.MaxItemsCount;
				if (num >= maxItemsCount.GetValueOrDefault() & maxItemsCount != null)
				{
					return new StashGridClass.GClass1548(this.MaxItemsCount.Value);
				}
			}
			GClass3393 to = this.CreateItemAddress(location);
			if (simulate)
			{
				return new GClass3415(this, item, to, item.StackObjectsCount, default(GStruct424), true);
			}
			XYCellSizeStruct xycellSizeStruct2 = new XYCellSizeStruct(this.GridWidth, this.GridHeight);
			this.method_9(item, location);
			XYCellSizeStruct xycellSizeStruct3 = new XYCellSizeStruct(this.GridWidth, this.GridHeight);
			GInterface407 ginterface2;
			if (!(xycellSizeStruct2 != xycellSizeStruct3))
			{
				GInterface407 ginterface = default(GStruct424);
				ginterface2 = ginterface;
			}
			else
			{
				GInterface407 ginterface = new GStruct425(this, xycellSizeStruct2, xycellSizeStruct3);
				ginterface2 = ginterface;
			}
			GInterface407 resizeResult = ginterface2;
			return new GClass3415(this, item, to, item.StackObjectsCount, resizeResult, false);
		}
	}

	// Token: 0x0600C76C RID: 51052 RVA: 0x001FB831 File Offset: 0x001F9A31
	public GStruct154<GClass3413> Remove(Item item, bool simulate)
	{
		return this.RemoveInternal(item, simulate, false);
	}

	// Token: 0x0600C76D RID: 51053 RVA: 0x001FB83C File Offset: 0x001F9A3C
	public GStruct154<GClass3413> RemoveWithoutRestrictions(Item item)
	{
		return this.RemoveInternal(item, false, true);
	}

	// Token: 0x0600C76E RID: 51054 RVA: 0x00550C7C File Offset: 0x0054EE7C
	public virtual GStruct154<GClass3413> RemoveInternal(Item item, bool simulate, bool ignoreRestrictions)
	{
		ItemAddress parent = item.Parent;
		if (this.HashSet_1.ContainsElement(item))
		{
			if (!simulate)
			{
				item.CurrentAddress = null;
				this.HashSet_1.Remove(item);
			}
			return new GClass3413(item, parent, false);
		}
		if (!this.Contains(item))
		{
			return new StashGridClass.GClass1546(item, this);
		}
		if (simulate)
		{
			return new GClass3413(item, parent, true);
		}
		LocationInGrid location = this.ItemCollection[item];
		this.method_10(item, location, false);
		if (this.HashSet_0.ContainsElement(item))
		{
			this.RevalidateSpaceBuffer();
			this.HashSet_0.Remove(item);
		}
		else
		{
			this.method_8();
		}
		return new GClass3413(item, parent, false);
	}

	// Token: 0x0600C76F RID: 51055 RVA: 0x00550D38 File Offset: 0x0054EF38
	public void RemoveAll()
	{
		if (this.ItemCollection.Count == 0)
		{
			return;
		}
		while (this.ItemCollection.Count > 0)
		{
			Item item;
			LocationInGrid locationInGrid;
			this.ItemCollection.First<KeyValuePair<Item, LocationInGrid>>().Deconstruct(out item, out locationInGrid);
			Item item2 = item;
			LocationInGrid location = locationInGrid;
			this.method_10(item2, location, false);
		}
		this.method_8();
	}

	// Token: 0x0600C770 RID: 51056 RVA: 0x00550D8C File Offset: 0x0054EF8C
	public bool CanReplace(Item item, Item item1)
	{
		if (!this.CheckCompatibility(item1))
		{
			return false;
		}
		LocationInGrid itemLocation = this.GetItemLocation(item);
		if (itemLocation == null)
		{
			return false;
		}
		XYCellSizeStruct itemSize = item.CalculateRotatedSize(itemLocation.r);
		XYCellSizeStruct itemSize2 = item1.CalculateRotatedSize(itemLocation.r);
		this.method_3(itemSize, itemLocation, false, false);
		bool result = this.method_1(itemSize2, itemLocation);
		this.method_3(itemSize, itemLocation, true, false);
		return result;
	}

	// Token: 0x0600C771 RID: 51057 RVA: 0x00550DE8 File Offset: 0x0054EFE8
	public GStruct154<GInterface407> Resize(Item item, XYCellSizeStruct oldSize, XYCellSizeStruct newSize, bool simulate = false)
	{
		LocationInGrid itemLocation = this.GetItemLocation(item);
		if (itemLocation == null)
		{
			throw new NullReferenceException("Location is null while getting itemLocation");
		}
		XYCellSizeStruct xycellSizeStruct = itemLocation.r.Rotate(oldSize);
		XYCellSizeStruct xycellSizeStruct2 = itemLocation.r.Rotate(newSize);
		if (!this.method_4(newSize, itemLocation))
		{
			return new StashGridClass.GClass1542(item, itemLocation, this);
		}
		XYCellSizeStruct xycellSizeStruct3 = new XYCellSizeStruct(this.GridWidth, this.GridHeight);
		this.method_3(xycellSizeStruct, itemLocation, false, false);
		bool flag = this.method_1(xycellSizeStruct2, itemLocation);
		this.method_3((simulate || !flag) ? xycellSizeStruct : xycellSizeStruct2, itemLocation, true, flag && !simulate);
		if (!flag)
		{
			return new StashGridClass.GClass1542(item, itemLocation, this);
		}
		if (!simulate)
		{
			this.method_8();
		}
		XYCellSizeStruct xycellSizeStruct4 = new XYCellSizeStruct(this.GridWidth, this.GridHeight);
		if (!simulate && !(xycellSizeStruct3 == xycellSizeStruct4))
		{
			return new GStruct425(this, xycellSizeStruct3, xycellSizeStruct4);
		}
		return default(GStruct424);
	}

	// Token: 0x0600C772 RID: 51058 RVA: 0x001FB847 File Offset: 0x001F9A47
	[CanBeNull]
	public LocationInGrid GetItemLocation(Item item)
	{
		if (!this.Contains(item))
		{
			return null;
		}
		return this.ItemCollection[item];
	}

	// Token: 0x0600C773 RID: 51059 RVA: 0x001FB860 File Offset: 0x001F9A60
	public bool Contains(Item item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return this.ItemCollection.ContainsKey(item);
	}

	// Token: 0x0600C774 RID: 51060 RVA: 0x00550EF0 File Offset: 0x0054F0F0
	public bool method_0(Item item, LocationInGrid location)
	{
		LocationInGrid itemLocation = this.GetItemLocation(item);
		if (itemLocation == location)
		{
			return false;
		}
		XYCellSizeStruct itemSize = item.CalculateRotatedSize(location.r);
		if (itemLocation == null)
		{
			return this.method_1(itemSize, location);
		}
		XYCellSizeStruct itemSize2 = item.CalculateRotatedSize(itemLocation.r);
		this.method_3(itemSize2, itemLocation, false, false);
		if (this.HashSet_0.ContainsElement(item))
		{
			this.RevalidateSpaceBuffer();
		}
		bool result = this.method_1(itemSize, location);
		this.method_3(itemSize2, itemLocation, true, false);
		return result;
	}

	// Token: 0x0600C775 RID: 51061 RVA: 0x00550F6C File Offset: 0x0054F16C
	public bool method_1(XYCellSizeStruct itemSize, LocationInGrid location)
	{
		if ((!this.CanStretchHorizontally && location.x + itemSize.X > this.GridWidth) || (!this.CanStretchVertically && location.y + itemSize.Y > this.GridHeight))
		{
			return false;
		}
		for (int i = 0; i < itemSize.Y; i++)
		{
			for (int j = 0; j < itemSize.X; j++)
			{
				if (!this.CanStretchHorizontally || location.x + j < this.GridWidth)
				{
					int num = (location.y + i) * this.GridWidth + location.x + j;
					if ((!this.CanStretchVertically || num < this.List_0.Count) && this.List_0[num])
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	// Token: 0x0600C776 RID: 51062 RVA: 0x001FB87C File Offset: 0x001F9A7C
	public void method_2(Item item, LocationInGrid itemLocation, bool value, bool stretch)
	{
		this.method_3(item.CalculateRotatedSize(itemLocation.r), itemLocation, value, stretch);
	}

	// Token: 0x0600C777 RID: 51063 RVA: 0x00551030 File Offset: 0x0054F230
	public void method_3(XYCellSizeStruct itemSize, LocationInGrid location, bool value, bool stretch)
	{
		if (stretch && (this.CanStretchVertically || this.CanStretchHorizontally))
		{
			bool flag = false;
			if (this.CanStretchVertically)
			{
				int gridHeight = this.GridHeight;
				int num = itemSize.Y + location.y - gridHeight;
				if (num > 0)
				{
					int gridHeight2 = gridHeight + num;
					int count = num * this.GridWidth;
					this.List_0.AddRange(Enumerable.Repeat<bool>(false, count));
					this.List_1.AddRange(Enumerable.Repeat<int>(this.CanStretchHorizontally ? -1 : 0, count));
					this.List_2.AddRange(Enumerable.Repeat<int>(-1, count));
					this.GridHeight = gridHeight2;
					flag = true;
				}
			}
			if (this.CanStretchHorizontally)
			{
				int gridWidth = this.GridWidth;
				int num2 = itemSize.X + location.x - gridWidth;
				if (num2 > 0)
				{
					int num3 = gridWidth + num2;
					for (int i = 0; i < this.GridHeight; i++)
					{
						int index = i * num3 + gridWidth;
						this.List_0.InsertRange(index, Enumerable.Repeat<bool>(false, num2));
						this.List_1.InsertRange(index, Enumerable.Repeat<int>(-1, num2));
						this.List_2.InsertRange(index, Enumerable.Repeat<int>(-1, num2));
					}
					this.GridWidth = num3;
					flag = true;
				}
			}
			if (flag)
			{
				this.method_8();
			}
		}
		for (int j = 0; j < itemSize.Y; j++)
		{
			int k = 0;
			while (k < itemSize.X)
			{
				int num4 = location.x + k;
				if (num4 < this.GridWidth)
				{
					goto IL_167;
				}
				if (!this.CanStretchHorizontally)
				{
					throw new IndexOutOfRangeException("Item is out of Grid's horizontal bounds");
				}
				if (stretch)
				{
					goto IL_167;
				}
				IL_1A0:
				k++;
				continue;
				IL_167:
				int num5 = location.y + j;
				if (num5 >= this.GridHeight)
				{
					if (!this.CanStretchVertically)
					{
						throw new IndexOutOfRangeException("Item is out of Grid's vertical bounds");
					}
					if (!stretch)
					{
						goto IL_1A0;
					}
				}
				this.List_0[num5 * this.GridWidth + num4] = value;
				goto IL_1A0;
			}
		}
	}

	// Token: 0x0600C778 RID: 51064 RVA: 0x00551218 File Offset: 0x0054F418
	public bool method_4(XYCellSizeStruct size, LocationInGrid location)
	{
		XYCellSizeStruct xycellSizeStruct = (location.r == ItemRotation.Horizontal) ? size : new XYCellSizeStruct(size.Y, size.X);
		return (this.CanStretchHorizontally || location.x + xycellSizeStruct.X <= this.GridWidth) && (this.CanStretchVertically || location.y + xycellSizeStruct.Y <= this.GridHeight);
	}

	// Token: 0x0600C779 RID: 51065 RVA: 0x001FB894 File Offset: 0x001F9A94
	public bool method_5(Item item, LocationInGrid location)
	{
		return this.method_4(item.CalculateCellSize(), location);
	}

	// Token: 0x0600C77A RID: 51066 RVA: 0x00551284 File Offset: 0x0054F484
	public bool HasFreeSpaceForItems(IEnumerable<Item> items)
	{
		bool result = true;
		List<Item> list = new List<Item>();
		XYCellSizeStruct xycellSizeStruct = new XYCellSizeStruct(this.GridWidth, this.GridHeight);
		foreach (Item item in items)
		{
			if (!this.Contains(item))
			{
				XYCellSizeStruct xycellSizeStruct2 = item.CalculateCellSize();
				LocationInGrid locationInGrid = this.method_6(xycellSizeStruct2.X, xycellSizeStruct2.Y, ItemRotation.Horizontal) ?? this.method_6(xycellSizeStruct2.Y, xycellSizeStruct2.X, ItemRotation.Vertical);
				if (locationInGrid == null)
				{
					result = false;
					break;
				}
				list.Add(item);
				this.method_9(item, locationInGrid);
			}
		}
		foreach (Item item2 in list)
		{
			LocationInGrid location = this.ItemCollection[item2];
			this.method_10(item2, location, true);
		}
		this.ClampSize(xycellSizeStruct.X, xycellSizeStruct.Y, false);
		return result;
	}

	// Token: 0x0600C77B RID: 51067 RVA: 0x005513AC File Offset: 0x0054F5AC
	[CanBeNull]
	public virtual LocationInGrid FindFreeSpace(Item item)
	{
		if (!this.Filters.CheckItemFilter(item))
		{
			return null;
		}
		LocationInGrid location = null;
		bool flag = this.Contains(item);
		if (flag)
		{
			location = this.ItemCollection[item];
			this.method_10(item, location, true);
		}
		XYCellSizeStruct xycellSizeStruct = item.CalculateCellSize();
		LocationInGrid locationInGrid = this.method_6(xycellSizeStruct.X, xycellSizeStruct.Y, ItemRotation.Horizontal);
		if (locationInGrid == null && xycellSizeStruct.X != xycellSizeStruct.Y)
		{
			locationInGrid = this.method_6(xycellSizeStruct.Y, xycellSizeStruct.X, ItemRotation.Vertical);
		}
		if (!flag)
		{
			return locationInGrid;
		}
		this.method_9(item, location);
		return locationInGrid;
	}

	// Token: 0x0600C77C RID: 51068 RVA: 0x00551440 File Offset: 0x0054F640
	[CanBeNull]
	public LocationInGrid method_6(int itemWidth, int itemHeight, ItemRotation rotation)
	{
		LocationInGrid locationInGrid = (!this.CanStretchHorizontally || this.GridHeight < this.GridWidth + itemWidth) ? this.method_7(itemHeight, itemWidth, rotation, this.GridHeight, this.GridWidth, this.List_2, this.List_1, false) : this.method_7(itemWidth, itemHeight, rotation, this.GridWidth, this.GridHeight, this.List_1, this.List_2, true);
		if (locationInGrid != null)
		{
			return locationInGrid;
		}
		if (this.CanStretchHorizontally && this.GridHeight >= this.GridWidth + itemWidth)
		{
			return new LocationInGrid(this.GridWidth, 0, rotation);
		}
		if (this.CanStretchVertically && (this.CanStretchHorizontally || itemWidth <= this.GridWidth))
		{
			return new LocationInGrid(0, this.GridHeight, rotation);
		}
		return null;
	}

	// Token: 0x0600C77D RID: 51069 RVA: 0x00551508 File Offset: 0x0054F708
	public LocationInGrid method_7(int itemMainSize, int itemSecondSize, ItemRotation rotation, int firstDimensionSize, int secondDimensionSize, List<int> firstDimensionSpaces, List<int> secondDimensionSpaces, bool invertDimensions = false)
	{
		for (int i = 0; i < firstDimensionSize; i++)
		{
			int num = 0;
			while (num < secondDimensionSize && num + itemSecondSize <= secondDimensionSize)
			{
				int num2 = invertDimensions ? secondDimensionSpaces[num * firstDimensionSize + i] : secondDimensionSpaces[i * secondDimensionSize + num];
				if (num2 >= itemSecondSize || num2 == -1)
				{
					bool flag = true;
					int num3 = num;
					while (flag && num3 < num + itemSecondSize)
					{
						int num4 = invertDimensions ? firstDimensionSpaces[num3 * firstDimensionSize + i] : firstDimensionSpaces[i * secondDimensionSize + num3];
						flag &= (num4 >= itemMainSize || num4 == -1);
						num3++;
					}
					if (flag)
					{
						if (!invertDimensions)
						{
							return new LocationInGrid(num, i, rotation);
						}
						return new LocationInGrid(i, num, rotation);
					}
				}
				num++;
			}
		}
		return null;
	}

	// Token: 0x0600C77E RID: 51070 RVA: 0x005515D4 File Offset: 0x0054F7D4
	public void method_8()
	{
		int gridWidth = this.GridWidth;
		int gridHeight = this.GridHeight;
		for (int i = 0; i < gridHeight; i++)
		{
			int num = this.CanStretchHorizontally ? -1 : 0;
			int num2 = i * gridWidth;
			for (int j = gridWidth - 1; j >= 0; j--)
			{
				int index = num2 + j;
				if (this.List_0[index])
				{
					num = 0;
				}
				else if (num != -1)
				{
					num++;
				}
				this.List_1[index] = num;
			}
		}
		for (int k = 0; k < gridWidth; k++)
		{
			int num3 = this.CanStretchVertically ? -1 : 0;
			for (int l = gridHeight - 1; l >= 0; l--)
			{
				int index2 = l * gridWidth + k;
				if (this.List_0[index2])
				{
					num3 = 0;
				}
				else if (num3 != -1)
				{
					num3++;
				}
				this.List_2[index2] = num3;
			}
		}
	}

	// Token: 0x0600C77F RID: 51071 RVA: 0x001FB8A3 File Offset: 0x001F9AA3
	public void method_9(Item item, LocationInGrid location)
	{
		this.ItemCollection.Add(item, this, location);
		this.method_2(item, location, true, true);
		this.method_8();
	}

	// Token: 0x0600C780 RID: 51072 RVA: 0x001FB8C3 File Offset: 0x001F9AC3
	public void method_10(Item item, LocationInGrid location, bool updateSpaceBuffer = true)
	{
		this.ItemCollection.Remove(item, this);
		this.method_2(item, location, false, false);
		if (updateSpaceBuffer)
		{
			this.method_8();
		}
	}

	// Token: 0x0600C781 RID: 51073 RVA: 0x005516B8 File Offset: 0x0054F8B8
	public void RevalidateSpaceBuffer()
	{
		foreach (KeyValuePair<Item, LocationInGrid> keyValuePair in this.ContainedItems)
		{
			Item item;
			LocationInGrid locationInGrid;
			keyValuePair.Deconstruct(out item, out locationInGrid);
			Item item2 = item;
			LocationInGrid locationInGrid2 = locationInGrid;
			if (!this.method_5(item2, locationInGrid2))
			{
				Debug.LogError(string.Format("Error: RevalidateSpaceBuffer: {0} won't fit to grid at {1}", item2, locationInGrid2));
			}
			else
			{
				this.method_2(item2, locationInGrid2, true, true);
			}
		}
		this.method_8();
	}

	// Token: 0x0600C782 RID: 51074 RVA: 0x00551740 File Offset: 0x0054F940
	public int GetHashSum()
	{
		int num = 17;
		num = 391 + this.ParentItem.Id.GetHashCode();
		num = num * 23 + this.ID.GetHashCode();
		foreach (KeyValuePair<Item, LocationInGrid> keyValuePair in this.ContainedItems.OrderBy(new Func<KeyValuePair<Item, LocationInGrid>, string>(StashGridClass.Class2314.class2314_0.method_1)))
		{
			num = num * 23 + keyValuePair.Key.GetHashSum();
			num = num * 23 + keyValuePair.Value.GetHashCode();
		}
		return num;
	}

	// Token: 0x0600C783 RID: 51075 RVA: 0x005517FC File Offset: 0x0054F9FC
	[CanBeNull]
	public Item GetItemAt(LocationInGrid location)
	{
		GStruct423 rect = new GStruct423(location.x, location.y, 1, 1);
		foreach (KeyValuePair<Item, LocationInGrid> keyValuePair in this.ContainedItems)
		{
			Item item;
			LocationInGrid locationInGrid;
			keyValuePair.Deconstruct(out item, out locationInGrid);
			Item item2 = item;
			LocationInGrid location2 = locationInGrid;
			if (StashGridClass.smethod_0(item2, location2, rect))
			{
				return item2;
			}
		}
		return null;
	}

	// Token: 0x0600C784 RID: 51076 RVA: 0x00551880 File Offset: 0x0054FA80
	public void ClampSize(int preferredWidth, int preferredHeight, bool force = false)
	{
		if (!force && !this.CanStretchHorizontally && !this.CanStretchVertically)
		{
			return;
		}
		int num = this.GridHeight;
		int gridWidth = this.GridWidth;
		if (force || (this.CanStretchVertically && num != preferredHeight))
		{
			if (num > preferredHeight)
			{
				int num2 = num;
				int i = num - 1;
				IL_7B:
				while (i >= preferredHeight)
				{
					bool flag = false;
					int j = 0;
					while (j < gridWidth)
					{
						if (!this.List_0[i * gridWidth + j])
						{
							j++;
						}
						else
						{
							flag = true;
							IL_71:
							if (!flag)
							{
								num2 = i;
								i--;
								goto IL_7B;
							}
							goto IL_7F;
						}
					}
					goto IL_71;
				}
				IL_7F:
				if (num2 != num)
				{
					int index = num2 * gridWidth;
					int count = (num - num2) * gridWidth;
					this.List_0.RemoveRange(index, count);
					this.List_1.RemoveRange(index, count);
					this.List_2.RemoveRange(index, count);
					num = num2;
				}
			}
			else
			{
				int count2 = (preferredHeight - num) * gridWidth;
				this.List_0.AddRange(Enumerable.Repeat<bool>(false, count2));
				this.List_1.AddRange(Enumerable.Repeat<int>(-1, count2));
				this.List_2.AddRange(Enumerable.Repeat<int>(-1, count2));
				num = preferredHeight;
			}
			this.GridHeight = num;
		}
		if (force || (this.CanStretchHorizontally && gridWidth != preferredWidth))
		{
			int num3 = gridWidth;
			if (gridWidth > preferredWidth)
			{
				for (int k = gridWidth - 1; k >= preferredWidth; k--)
				{
					if (this.List_2.Count > k)
					{
						bool flag2 = false;
						int l = 0;
						while (l < num)
						{
							if (!this.List_0[l * num3 + k])
							{
								l++;
							}
							else
							{
								flag2 = true;
								IL_16E:
								if (!flag2)
								{
									for (int m = num - 1; m >= 0; m--)
									{
										int index2 = k + m * num3;
										this.List_0.RemoveAt(index2);
										this.List_1.RemoveAt(index2);
										this.List_2.RemoveAt(index2);
									}
									goto IL_1B8;
								}
								goto IL_22D;
							}
						}
						goto IL_16E;
					}
					IL_1B8:
					num3 = k;
				}
			}
			else
			{
				num3 = preferredWidth;
				int count3 = num3 - gridWidth;
				for (int n = 0; n < num; n++)
				{
					int index3 = n * num3 + gridWidth;
					this.List_0.InsertRange(index3, Enumerable.Repeat<bool>(false, count3));
					this.List_1.InsertRange(index3, Enumerable.Repeat<int>(-1, count3));
					this.List_2.InsertRange(index3, Enumerable.Repeat<int>(-1, count3));
				}
			}
			IL_22D:
			this.GridWidth = num3;
		}
	}

	// Token: 0x04009C6E RID: 40046
	[CompilerGenerated]
	private Action<int, int> action_0;

	// Token: 0x04009C6F RID: 40047
	[NonSerialized]
	public List<bool> List_0;

	// Token: 0x04009C70 RID: 40048
	[NonSerialized]
	public List<int> List_1;

	// Token: 0x04009C71 RID: 40049
	[NonSerialized]
	public List<int> List_2;

	// Token: 0x04009C72 RID: 40050
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009C73 RID: 40051
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04009C74 RID: 40052
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009C75 RID: 40053
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x04009C76 RID: 40054
	[CompilerGenerated]
	[NonSerialized]
	public int? Nullable_0;

	// Token: 0x04009C77 RID: 40055
	[CompilerGenerated]
	[NonSerialized]
	public GClass3120 Gclass3120_0;

	// Token: 0x04009C78 RID: 40056
	[CompilerGenerated]
	[NonSerialized]
	public ItemFilter[] ItemFilter_0;

	// Token: 0x04009C79 RID: 40057
	[CompilerGenerated]
	[NonSerialized]
	public CompoundItem CompoundItem_0;

	// Token: 0x04009C7A RID: 40058
	[NonSerialized]
	public HashSet<Item> HashSet_0;

	// Token: 0x04009C7B RID: 40059
	[NonSerialized]
	public HashSet<Item> HashSet_1;

	// Token: 0x04009C7C RID: 40060
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x020030F8 RID: 12536
	public class Class2458 : GClass3393
	{
		// Token: 0x06013E5C RID: 81500 RVA: 0x002500E5 File Offset: 0x0024E2E5
		public Class2458(StashGridClass grid, LocationInGrid locationInGrid) : base(grid, locationInGrid)
		{
		}
	}

	// Token: 0x020030F9 RID: 12537
	public class GClass1542 : InventoryError
	{
		// Token: 0x06013E5D RID: 81501 RVA: 0x002500EF File Offset: 0x0024E2EF
		public GClass1542(Item item, LocationInGrid location, StashGridClass grid)
		{
			this.Item_0 = item;
			this.LocationInGrid_0 = location;
			this.StashGridClass = grid;
		}

		// Token: 0x06013E5E RID: 81502 RVA: 0x006DE324 File Offset: 0x006DC524
		public override string ToString()
		{
			return string.Format("{0} doesn't fit to {1} with size ({2}, {3}) at {4}", new object[]
			{
				this.Item_0,
				this.StashGridClass,
				this.StashGridClass.GridWidth,
				this.StashGridClass.GridHeight,
				this.LocationInGrid_0
			});
		}

		// Token: 0x040109A5 RID: 68005
		[NonSerialized]
		public Item Item_0;

		// Token: 0x040109A6 RID: 68006
		[NonSerialized]
		public StashGridClass StashGridClass;

		// Token: 0x040109A7 RID: 68007
		[NonSerialized]
		public LocationInGrid LocationInGrid_0;
	}

	// Token: 0x020030FA RID: 12538
	public class GClass1543 : InventoryError
	{
		// Token: 0x06013E5F RID: 81503 RVA: 0x0025010C File Offset: 0x0024E30C
		public GClass1543(Item item, LocationInGrid location, StashGridClass grid)
		{
			this.Item_0 = item;
			this.LocationInGrid_0 = location;
			this.StashGridClass = grid;
		}

		// Token: 0x06013E60 RID: 81504 RVA: 0x00250129 File Offset: 0x0024E329
		public override string ToString()
		{
			return string.Format("{0} in {1} is taken by another item when trying to add {2}", this.LocationInGrid_0, this.StashGridClass, this.Item_0);
		}

		// Token: 0x040109A8 RID: 68008
		[NonSerialized]
		public Item Item_0;

		// Token: 0x040109A9 RID: 68009
		[NonSerialized]
		public LocationInGrid LocationInGrid_0;

		// Token: 0x040109AA RID: 68010
		[NonSerialized]
		public StashGridClass StashGridClass;
	}

	// Token: 0x020030FB RID: 12539
	public class GClass1544 : InventoryError
	{
		// Token: 0x06013E61 RID: 81505 RVA: 0x00250147 File Offset: 0x0024E347
		public GClass1544(Item item, StashGridClass grid)
		{
			this.Item_0 = item;
			this.StashGridClass = grid;
		}

		// Token: 0x06013E62 RID: 81506 RVA: 0x0025015D File Offset: 0x0024E35D
		public override string ToString()
		{
			return string.Format("Could not find free space in {0} for {1}", this.StashGridClass, this.Item_0);
		}

		// Token: 0x06013E63 RID: 81507 RVA: 0x00250175 File Offset: 0x0024E375
		public override string GetLocalizedDescription()
		{
			return "no_free_slot".Localized(null);
		}

		// Token: 0x040109AB RID: 68011
		[NonSerialized]
		public Item Item_0;

		// Token: 0x040109AC RID: 68012
		[NonSerialized]
		public StashGridClass StashGridClass;
	}

	// Token: 0x020030FC RID: 12540
	public class GClass1545 : InventoryError
	{
		// Token: 0x06013E64 RID: 81508 RVA: 0x00250182 File Offset: 0x0024E382
		public GClass1545(Item item, StashGridClass grid)
		{
			this.Item_0 = item;
			this.StashGridClass = grid;
		}

		// Token: 0x06013E65 RID: 81509 RVA: 0x006DE384 File Offset: 0x006DC584
		public override string ToString()
		{
			string text = string.Join("\n", this.StashGridClass.Filters.SelectMany(new Func<ItemFilter, IEnumerable<MongoID>>(StashGridClass.GClass1545.Class2313.class2313_0.method_0)).Select(new Func<MongoID, string>(StashGridClass.GClass1545.Class2313.class2313_0.method_1)).ToArray<string>());
			string text2 = string.Join("\n", this.StashGridClass.Filters.Where(new Func<ItemFilter, bool>(StashGridClass.GClass1545.Class2313.class2313_0.method_2)).SelectMany(new Func<ItemFilter, IEnumerable<MongoID>>(StashGridClass.GClass1545.Class2313.class2313_0.method_3)).Select(new Func<MongoID, string>(StashGridClass.GClass1545.Class2313.class2313_0.method_4)).ToArray<string>());
			return string.Format("No filter for {0} in {1}.\nAcceptable filters:\n{2}\nExclude filters:\n {3}", new object[]
			{
				this.Item_0,
				this.StashGridClass,
				text,
				text2
			});
		}

		// Token: 0x06013E66 RID: 81510 RVA: 0x00250198 File Offset: 0x0024E398
		public override string GetLocalizedDescription()
		{
			return "Inventory Errors/Item is incompatible".Localized(null);
		}

		// Token: 0x040109AD RID: 68013
		[NonSerialized]
		public Item Item_0;

		// Token: 0x040109AE RID: 68014
		[NonSerialized]
		public StashGridClass StashGridClass;

		// Token: 0x02003AA7 RID: 15015
		[CompilerGenerated]
		[Serializable]
		public class Class2313
		{
			// Token: 0x0601616C RID: 90476 RVA: 0x0026981F File Offset: 0x00267A1F
			public IEnumerable<MongoID> method_0(ItemFilter x)
			{
				return x.Filter;
			}

			// Token: 0x0601616D RID: 90477 RVA: 0x00269827 File Offset: 0x00267A27
			public string method_1(MongoID x)
			{
				return (x + " Name").Localized(null);
			}

			// Token: 0x0601616E RID: 90478 RVA: 0x0026983F File Offset: 0x00267A3F
			public bool method_2(ItemFilter x)
			{
				return x.ExcludedFilter != null;
			}

			// Token: 0x0601616F RID: 90479 RVA: 0x0026984A File Offset: 0x00267A4A
			public IEnumerable<MongoID> method_3(ItemFilter x)
			{
				return x.ExcludedFilter;
			}

			// Token: 0x06016170 RID: 90480 RVA: 0x00269852 File Offset: 0x00267A52
			public string method_4(MongoID x)
			{
				return (x + " Name").Localized(null);
			}

			// Token: 0x04012BC1 RID: 76737
			public static readonly StashGridClass.GClass1545.Class2313 class2313_0 = new StashGridClass.GClass1545.Class2313();

			// Token: 0x04012BC2 RID: 76738
			public static Func<ItemFilter, IEnumerable<MongoID>> func_0;

			// Token: 0x04012BC3 RID: 76739
			public static Func<MongoID, string> func_1;

			// Token: 0x04012BC4 RID: 76740
			public static Func<ItemFilter, bool> func_2;

			// Token: 0x04012BC5 RID: 76741
			public static Func<ItemFilter, IEnumerable<MongoID>> func_3;

			// Token: 0x04012BC6 RID: 76742
			public static Func<MongoID, string> func_4;
		}
	}

	// Token: 0x020030FD RID: 12541
	public class GClass1546 : InventoryError
	{
		// Token: 0x06013E67 RID: 81511 RVA: 0x002501A5 File Offset: 0x0024E3A5
		public GClass1546(Item item, StashGridClass grid)
		{
			this.Item_0 = item;
			this.String_0 = this.Item_0.Id;
			this.StashGridClass = grid;
		}

		// Token: 0x06013E68 RID: 81512 RVA: 0x002501CC File Offset: 0x0024E3CC
		public override string ToString()
		{
			string format = "Cannot remove {0} from {1} because it's not there. Actually it's at {2}";
			Item item_ = this.Item_0;
			string arg;
			if (item_ != null)
			{
				if ((arg = item_.ToString()) != null)
				{
					goto IL_21;
				}
			}
			arg = this.String_0;
			IL_21:
			object stashGridClass = this.StashGridClass;
			Item item_2 = this.Item_0;
			return string.Format(format, arg, stashGridClass, (item_2 != null) ? item_2.Parent : null);
		}

		// Token: 0x040109AF RID: 68015
		[NonSerialized]
		public string String_0;

		// Token: 0x040109B0 RID: 68016
		[NonSerialized]
		public Item Item_0;

		// Token: 0x040109B1 RID: 68017
		[NonSerialized]
		public StashGridClass StashGridClass;
	}

	// Token: 0x020030FE RID: 12542
	public class GClass1547 : InventoryError
	{
		// Token: 0x06013E69 RID: 81513 RVA: 0x0025020C File Offset: 0x0024E40C
		public GClass1547(EFT.InventoryLogic.IContainer grid)
		{
			this.Container = grid;
		}

		// Token: 0x06013E6A RID: 81514 RVA: 0x0025021B File Offset: 0x0024E41B
		public override string ToString()
		{
			return string.Format("Modifications unavailable for container {0}", this.Container);
		}

		// Token: 0x06013E6B RID: 81515 RVA: 0x0025022D File Offset: 0x0024E42D
		public override string GetLocalizedDescription()
		{
			return "InventoryErrors/Container/ContentModificationUnavailable".Localized(null);
		}

		// Token: 0x040109B2 RID: 68018
		public readonly EFT.InventoryLogic.IContainer Container;
	}

	// Token: 0x020030FF RID: 12543
	public class GClass1548 : InventoryError
	{
		// Token: 0x06013E6C RID: 81516 RVA: 0x0025023A File Offset: 0x0024E43A
		public GClass1548(int maxItemsCount)
		{
			this.Int_0 = maxItemsCount;
		}

		// Token: 0x06013E6D RID: 81517 RVA: 0x00250249 File Offset: 0x0024E449
		public override string ToString()
		{
			return string.Format("Max items count reached {0}", this.Int_0);
		}

		// Token: 0x06013E6E RID: 81518 RVA: 0x00250260 File Offset: 0x0024E460
		public override string GetLocalizedDescription()
		{
			return string.Format("InventoryErrors/MaxItemsCountReached".Localized(null), this.Int_0);
		}

		// Token: 0x040109B3 RID: 68019
		[NonSerialized]
		public int Int_0;
	}

	// Token: 0x02003100 RID: 12544
	[CompilerGenerated]
	[Serializable]
	public class Class2314
	{
		// Token: 0x06013E71 RID: 81521 RVA: 0x00250291 File Offset: 0x0024E491
		public bool method_0(StashGridClass grid)
		{
			return grid.Items.Any<Item>();
		}

		// Token: 0x06013E72 RID: 81522 RVA: 0x0025029E File Offset: 0x0024E49E
		public string method_1(KeyValuePair<Item, LocationInGrid> x)
		{
			return x.Key.Id;
		}

		// Token: 0x040109B4 RID: 68020
		public static readonly StashGridClass.Class2314 class2314_0 = new StashGridClass.Class2314();

		// Token: 0x040109B5 RID: 68021
		public static Func<StashGridClass, bool> func_0;

		// Token: 0x040109B6 RID: 68022
		public static Func<KeyValuePair<Item, LocationInGrid>, string> func_1;
	}

	// Token: 0x02003101 RID: 12545
	[CompilerGenerated]
	public class Class2315
	{
		// Token: 0x06013E74 RID: 81524 RVA: 0x002502B4 File Offset: 0x0024E4B4
		public bool method_0(KeyValuePair<Item, LocationInGrid> x)
		{
			return StashGridClass.smethod_0(x.Key, x.Value, this.rect);
		}

		// Token: 0x040109B7 RID: 68023
		public GStruct423 rect;
	}
}
