using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E94 RID: 7828
public class GClass3793 : IDisposable, IOnItemAdded, GInterface179, IOnItemRemoved, GInterface186
{
	// Token: 0x0600F17F RID: 61823 RVA: 0x0021A290 File Offset: 0x00218490
	public GClass3793(DisplayMoneyPanel moneyCountPanel, StashItemClass stash, InventoryController inventoryController)
	{
		this.DisplayMoneyPanel_0 = moneyCountPanel;
		this.StashItemClass = stash;
		this.StashItemClass_1 = inventoryController.Inventory.SortingTable;
		this.InventoryController_0 = inventoryController;
		this.InventoryController_0.RegisterView(this);
		this.method_2();
	}

	// Token: 0x0600F180 RID: 61824 RVA: 0x0021A2D0 File Offset: 0x002184D0
	public void OnRefreshItem(GEventArgs18 eventArgs)
	{
		if (eventArgs.Item is MoneyItemClass)
		{
			this.method_2();
		}
	}

	// Token: 0x0600F181 RID: 61825 RVA: 0x0021A2E5 File Offset: 0x002184E5
	public bool method_0(GClass3248 container)
	{
		if (container == null)
		{
			return false;
		}
		return container.GetAllItemsFromCollection().Any(new Func<Item, bool>(GClass3793.Class3016.class3016_0.method_0));
	}

	// Token: 0x0600F182 RID: 61826 RVA: 0x0021A316 File Offset: 0x00218516
	public bool method_1(ItemAddress address)
	{
		return ((address != null) ? address.Container : null) != null && (address.IsChildOf(this.StashItemClass, false) || (this.StashItemClass_1 != null && address.IsChildOf(this.StashItemClass_1, false)));
	}

	// Token: 0x0600F183 RID: 61827 RVA: 0x0021A350 File Offset: 0x00218550
	public void OnItemAdded(GEventArgs2 eventArgs)
	{
		if (eventArgs.Status == CommandStatus.Succeed && this.method_1(eventArgs.To) && (eventArgs.Item is MoneyItemClass || this.method_0(eventArgs.Item as GClass3248)))
		{
			this.method_2();
		}
	}

	// Token: 0x0600F184 RID: 61828 RVA: 0x0021A38F File Offset: 0x0021858F
	public void OnItemRemoved(GEventArgs3 eventArgs)
	{
		if (eventArgs.Status == CommandStatus.Succeed && this.method_1(eventArgs.From) && (eventArgs.Item is MoneyItemClass || this.method_0(eventArgs.Item as GClass3248)))
		{
			this.method_2();
		}
	}

	// Token: 0x0600F185 RID: 61829 RVA: 0x005D7BF4 File Offset: 0x005D5DF4
	public void method_2()
	{
		IEnumerable<Item> enumerable = this.StashItemClass.Grid.Items;
		if (this.StashItemClass_1 != null)
		{
			enumerable = enumerable.Concat(this.StashItemClass_1.Containers.SelectMany(new Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>>(GClass3793.Class3016.class3016_0.method_1)));
		}
		this.DisplayMoneyPanel_0.Show(enumerable);
	}

	// Token: 0x0600F186 RID: 61830 RVA: 0x0021A3CE File Offset: 0x002185CE
	public void Dispose()
	{
		this.InventoryController_0.UnregisterView(this);
	}

	// Token: 0x0400B82B RID: 47147
	[NonSerialized]
	public DisplayMoneyPanel DisplayMoneyPanel_0;

	// Token: 0x0400B82C RID: 47148
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x0400B82D RID: 47149
	[NonSerialized]
	public StashItemClass StashItemClass;

	// Token: 0x0400B82E RID: 47150
	[NonSerialized]
	public StashItemClass StashItemClass_1;

	// Token: 0x0200358B RID: 13707
	[CompilerGenerated]
	[Serializable]
	public class Class3016
	{
		// Token: 0x06014F00 RID: 85760 RVA: 0x0025B4D0 File Offset: 0x002596D0
		public bool method_0(Item containedItem)
		{
			return containedItem is MoneyItemClass;
		}

		// Token: 0x06014F01 RID: 85761 RVA: 0x0025B4DB File Offset: 0x002596DB
		public IEnumerable<Item> method_1(EFT.InventoryLogic.IContainer x)
		{
			return x.Items;
		}

		// Token: 0x04011A3B RID: 72251
		public static readonly GClass3793.Class3016 class3016_0 = new GClass3793.Class3016();

		// Token: 0x04011A3C RID: 72252
		public static Func<Item, bool> func_0;

		// Token: 0x04011A3D RID: 72253
		public static Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>> func_1;
	}
}
