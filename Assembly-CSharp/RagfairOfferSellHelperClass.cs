using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Communications;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001F06 RID: 7942
public class RagfairOfferSellHelperClass : IDisposable
{
	// Token: 0x140003F7 RID: 1015
	// (add) Token: 0x0600F426 RID: 62502 RVA: 0x005E365C File Offset: 0x005E185C
	// (remove) Token: 0x0600F427 RID: 62503 RVA: 0x005E3694 File Offset: 0x005E1894
	public event Action<Item, bool> OnItemSelectionChanged
	{
		[CompilerGenerated]
		add
		{
			Action<Item, bool> action = this.action_0;
			Action<Item, bool> action2;
			do
			{
				action2 = action;
				Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Item, bool> action = this.action_0;
			Action<Item, bool> action2;
			do
			{
				action2 = action;
				Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140003F8 RID: 1016
	// (add) Token: 0x0600F428 RID: 62504 RVA: 0x005E36CC File Offset: 0x005E18CC
	// (remove) Token: 0x0600F429 RID: 62505 RVA: 0x005E3704 File Offset: 0x005E1904
	public event Action<Item> OnItemChanged
	{
		[CompilerGenerated]
		add
		{
			Action<Item> action = this.action_1;
			Action<Item> action2;
			do
			{
				action2 = action;
				Action<Item> value2 = (Action<Item>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Item>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Item> action = this.action_1;
			Action<Item> action2;
			do
			{
				action2 = action;
				Action<Item> value2 = (Action<Item>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Item>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140003F9 RID: 1017
	// (add) Token: 0x0600F42A RID: 62506 RVA: 0x005E373C File Offset: 0x005E193C
	// (remove) Token: 0x0600F42B RID: 62507 RVA: 0x005E3774 File Offset: 0x005E1974
	public event Action<bool, Item> OnOfferTakesMaxCellsChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool, Item> action = this.action_2;
			Action<bool, Item> action2;
			do
			{
				action2 = action;
				Action<bool, Item> value2 = (Action<bool, Item>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool, Item>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool, Item> action = this.action_2;
			Action<bool, Item> action2;
			do
			{
				action2 = action;
				Action<bool, Item> value2 = (Action<bool, Item>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool, Item>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002911 RID: 10513
	// (get) Token: 0x0600F42C RID: 62508 RVA: 0x0021C452 File Offset: 0x0021A652
	public IReadOnlyCollection<Item> SelectedItems
	{
		get
		{
			return this.HashSet_0;
		}
	}

	// Token: 0x17002912 RID: 10514
	// (get) Token: 0x0600F42D RID: 62509 RVA: 0x0021C45A File Offset: 0x0021A65A
	public int OfferItemCount
	{
		get
		{
			return this.HashSet_0.Sum(new Func<Item, int>(RagfairOfferSellHelperClass.Class3098.class3098_0.method_0));
		}
	}

	// Token: 0x17002913 RID: 10515
	// (get) Token: 0x0600F42E RID: 62510 RVA: 0x0021C486 File Offset: 0x0021A686
	public int Int32_0
	{
		get
		{
			if (RagFairClass.Settings.SellInOnePiece > 0)
			{
				return RagFairClass.Settings.SellInOnePiece;
			}
			return int.MaxValue;
		}
	}

	// Token: 0x17002914 RID: 10516
	// (get) Token: 0x0600F42F RID: 62511 RVA: 0x0021C4A5 File Offset: 0x0021A6A5
	public string[] SelectedItemsIds
	{
		get
		{
			return this.HashSet_0.Select(new Func<Item, string>(RagfairOfferSellHelperClass.Class3098.class3098_0.method_1)).ToArray<string>();
		}
	}

	// Token: 0x17002915 RID: 10517
	// (get) Token: 0x0600F430 RID: 62512 RVA: 0x0021C4D6 File Offset: 0x0021A6D6
	// (set) Token: 0x0600F431 RID: 62513 RVA: 0x0021C4DE File Offset: 0x0021A6DE
	public Item SelectedItem { get; set; }

	// Token: 0x17002916 RID: 10518
	// (get) Token: 0x0600F432 RID: 62514 RVA: 0x0021C4E7 File Offset: 0x0021A6E7
	// (set) Token: 0x0600F433 RID: 62515 RVA: 0x0021C4EF File Offset: 0x0021A6EF
	public bool AutoSelectSimilar { get; set; }

	// Token: 0x17002917 RID: 10519
	// (get) Token: 0x0600F434 RID: 62516 RVA: 0x0021C4F8 File Offset: 0x0021A6F8
	// (set) Token: 0x0600F435 RID: 62517 RVA: 0x0021C500 File Offset: 0x0021A700
	public bool IsOfferTakesMaxCellsCount
	{
		get
		{
			return this.Bool_1;
		}
		set
		{
			if (this.Bool_1 == value)
			{
				return;
			}
			this.Bool_1 = value;
			Action<bool, Item> action = this.action_2;
			if (action == null)
			{
				return;
			}
			action(value, this.SelectedItem);
		}
	}

	// Token: 0x17002918 RID: 10520
	// (get) Token: 0x0600F436 RID: 62518 RVA: 0x0021C52A File Offset: 0x0021A72A
	public bool IsAllSelectedItemSame
	{
		get
		{
			return this.HashSet_0.All(new Func<Item, bool>(this.method_4));
		}
	}

	// Token: 0x0600F437 RID: 62519 RVA: 0x0021C543 File Offset: 0x0021A743
	public RagfairOfferSellHelperClass(StashGridClass grid, TraderControllerClass itemController)
	{
		this.TraderControllerClass = itemController;
		this.StashGridClass = grid;
		this.ItemContext = new GClass3465(grid.ParentItem, this);
	}

	// Token: 0x0600F438 RID: 62520 RVA: 0x0021C576 File Offset: 0x0021A776
	public Item GetFirstAvailableItemOrNull()
	{
		return this.StashGridClass.Items.FirstOrDefault(new Func<Item, bool>(this.method_5));
	}

	// Token: 0x0600F439 RID: 62521 RVA: 0x005E37AC File Offset: 0x005E19AC
	public bool TrySelectFirstAvailableItem()
	{
		this.ClearSelectedList();
		Item firstAvailableItemOrNull = this.GetFirstAvailableItemOrNull();
		if (firstAvailableItemOrNull == null)
		{
			return false;
		}
		this.SelectItem(firstAvailableItemOrNull);
		return true;
	}

	// Token: 0x0600F43A RID: 62522 RVA: 0x005E37D4 File Offset: 0x005E19D4
	public void SelectItem(Item selectedItem)
	{
		RagfairOfferSellHelperClass.Class3099 @class = new RagfairOfferSellHelperClass.Class3099();
		@class.selectedItem = selectedItem;
		@class.RagfairOfferSellHelperClass = this;
		if (this.HashSet_0.Contains(@class.selectedItem))
		{
			this.DeselectItem(@class.selectedItem);
			return;
		}
		string message;
		if (!RagFairClass.CanBeSelectedAtRagfair(@class.selectedItem, this.TraderControllerClass, out message))
		{
			if (!this.method_3(@class.selectedItem))
			{
				message = "ragfair/TooManyItemsSelected".Localized(null);
			}
			NotificationManagerClass.DisplayWarningNotification(message, ENotificationDurationType.Default);
			return;
		}
		if (this.AutoSelectSimilar)
		{
			List<Item> list = @class.selectedItem.Parent.Container.Items.Where(new Func<Item, bool>(@class.method_0)).Where(new Func<Item, bool>(@class.method_1)).OrderBy(new Func<Item, int>(@class.method_2)).ToList<Item>();
			this.ClearSelectedList();
			if (!list.Any<Item>())
			{
				list.Add(@class.selectedItem);
			}
			int num = Mathf.Min(list.Count, this.method_2(@class.selectedItem));
			for (int i = 0; i < num; i++)
			{
				this.method_0(list[i]);
			}
		}
		else
		{
			if (this.SelectedItem != null && !this.SelectedItem.Compare(@class.selectedItem))
			{
				this.ClearSelectedList();
			}
			this.method_0(@class.selectedItem);
		}
		this.method_1();
	}

	// Token: 0x0600F43B RID: 62523 RVA: 0x0021C594 File Offset: 0x0021A794
	public void DeselectItem(Item item)
	{
		if (!this.HashSet_0.Remove(item))
		{
			return;
		}
		this.SelectedItem = this.HashSet_0.FirstOrDefault<Item>();
		this.method_1();
		Action<Item, bool> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(item, false);
	}

	// Token: 0x0600F43C RID: 62524 RVA: 0x0021C5CE File Offset: 0x0021A7CE
	public void InvokeItemChanged(Item item)
	{
		Action<Item> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(item);
	}

	// Token: 0x0600F43D RID: 62525 RVA: 0x0021C5E1 File Offset: 0x0021A7E1
	public void method_0(Item item)
	{
		this.HashSet_0.Add(item);
		this.SelectedItem = this.HashSet_0.FirstOrDefault<Item>();
		Action<Item, bool> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(item, true);
	}

	// Token: 0x0600F43E RID: 62526 RVA: 0x005E392C File Offset: 0x005E1B2C
	public void method_1()
	{
		if (this.SelectedItem == null)
		{
			this.IsOfferTakesMaxCellsCount = false;
			return;
		}
		int num = this.method_2(this.SelectedItem);
		this.IsOfferTakesMaxCellsCount = (this.HashSet_0.Count >= num);
	}

	// Token: 0x0600F43F RID: 62527 RVA: 0x005E3970 File Offset: 0x005E1B70
	public int method_2(Item item)
	{
		XYCellSizeStruct xycellSizeStruct = item.CalculateCellSize();
		int num = xycellSizeStruct.X * xycellSizeStruct.Y;
		return this.Int32_0 / num;
	}

	// Token: 0x0600F440 RID: 62528 RVA: 0x0021C613 File Offset: 0x0021A813
	public bool method_3(Item item)
	{
		return this.SelectedItem == null || !this.SelectedItem.Compare(item) || !this.IsOfferTakesMaxCellsCount;
	}

	// Token: 0x0600F441 RID: 62529 RVA: 0x005E399C File Offset: 0x005E1B9C
	public void ClearSelectedList()
	{
		this.SelectedItem = null;
		foreach (Item arg in this.HashSet_0)
		{
			Action<Item, bool> action = this.action_0;
			if (action != null)
			{
				action(arg, false);
			}
		}
		this.HashSet_0.Clear();
		this.method_1();
	}

	// Token: 0x0600F442 RID: 62530 RVA: 0x0021C636 File Offset: 0x0021A836
	public bool HighlightedAtRagfair(Item item)
	{
		return item.CanSellOnRagfair && (!RagFairClass.Settings.isOnlyFoundInRaidAllowed || item.CanSellOnRagfairRaidRelated);
	}

	// Token: 0x0600F443 RID: 62531 RVA: 0x0021C656 File Offset: 0x0021A856
	public void Dispose()
	{
		GClass3465 itemContext = this.ItemContext;
		if (itemContext == null)
		{
			return;
		}
		itemContext.Dispose();
	}

	// Token: 0x0600F444 RID: 62532 RVA: 0x0021C668 File Offset: 0x0021A868
	[CompilerGenerated]
	public bool method_4(Item item)
	{
		return item.Compare(this.SelectedItem);
	}

	// Token: 0x0600F445 RID: 62533 RVA: 0x005E3A14 File Offset: 0x005E1C14
	[CompilerGenerated]
	public bool method_5(Item item)
	{
		string text;
		return RagFairClass.CanBeSelectedAtRagfair(item, this.TraderControllerClass, out text);
	}

	// Token: 0x0400BB0F RID: 47887
	[CompilerGenerated]
	private Action<Item, bool> action_0;

	// Token: 0x0400BB10 RID: 47888
	[CompilerGenerated]
	private Action<Item> action_1;

	// Token: 0x0400BB11 RID: 47889
	[CompilerGenerated]
	private Action<bool, Item> action_2;

	// Token: 0x0400BB12 RID: 47890
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;

	// Token: 0x0400BB13 RID: 47891
	[NonSerialized]
	public StashGridClass StashGridClass;

	// Token: 0x0400BB14 RID: 47892
	public readonly GClass3465 ItemContext;

	// Token: 0x0400BB15 RID: 47893
	[NonSerialized]
	public HashSet<Item> HashSet_0 = new HashSet<Item>();

	// Token: 0x0400BB16 RID: 47894
	[CompilerGenerated]
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400BB17 RID: 47895
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400BB18 RID: 47896
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x020035F9 RID: 13817
	[CompilerGenerated]
	[Serializable]
	public class Class3098
	{
		// Token: 0x06015010 RID: 86032 RVA: 0x0025C355 File Offset: 0x0025A555
		public int method_0(Item x)
		{
			return x.StackObjectsCount;
		}

		// Token: 0x06015011 RID: 86033 RVA: 0x0025C35D File Offset: 0x0025A55D
		public string method_1(Item item)
		{
			return item.Id;
		}

		// Token: 0x04011BB7 RID: 72631
		public static readonly RagfairOfferSellHelperClass.Class3098 class3098_0 = new RagfairOfferSellHelperClass.Class3098();

		// Token: 0x04011BB8 RID: 72632
		public static Func<Item, int> func_0;

		// Token: 0x04011BB9 RID: 72633
		public static Func<Item, string> func_1;
	}

	// Token: 0x020035FA RID: 13818
	[CompilerGenerated]
	public class Class3099
	{
		// Token: 0x06015013 RID: 86035 RVA: 0x0025C36D File Offset: 0x0025A56D
		public bool method_0(Item item)
		{
			return item.Compare(this.selectedItem);
		}

		// Token: 0x06015014 RID: 86036 RVA: 0x00706420 File Offset: 0x00704620
		public bool method_1(Item item)
		{
			string text;
			return RagFairClass.CanBeSelectedAtRagfair(item, this.RagfairOfferSellHelperClass.TraderControllerClass, out text);
		}

		// Token: 0x06015015 RID: 86037 RVA: 0x0025C37B File Offset: 0x0025A57B
		public int method_2(Item item)
		{
			if (this.RagfairOfferSellHelperClass.HashSet_0.Contains(item))
			{
				return 0;
			}
			if (item != this.selectedItem)
			{
				return 2;
			}
			return 1;
		}

		// Token: 0x04011BBA RID: 72634
		public Item selectedItem;

		// Token: 0x04011BBB RID: 72635
		public RagfairOfferSellHelperClass RagfairOfferSellHelperClass;
	}
}
