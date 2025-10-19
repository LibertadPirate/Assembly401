using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;

// Token: 0x02001AE3 RID: 6883
public abstract class GClass3467
{
	// Token: 0x170023CD RID: 9165
	// (get) Token: 0x0600D1D2 RID: 53714 RVA: 0x0020268A File Offset: 0x0020088A
	public InventoryController InventoryController_0 { get; }

	// Token: 0x170023CE RID: 9166
	// (get) Token: 0x0600D1D3 RID: 53715 RVA: 0x00202692 File Offset: 0x00200892
	public CompoundItem[] CompoundItem_0 { get; }

	// Token: 0x0600D1D4 RID: 53716 RVA: 0x0020269A File Offset: 0x0020089A
	public GClass3467(CompoundItem[] collections, InventoryController inventoryController)
	{
		this.InventoryController_0 = inventoryController;
		this.CompoundItem_0 = collections;
	}

	// Token: 0x0600D1D5 RID: 53717
	public abstract IEnumerable<Item> GetItemCollections(Slot slot);

	// Token: 0x0600D1D6 RID: 53718
	public abstract bool Select(Item item, Slot slot, bool simulate, out Error error);

	// Token: 0x0600D1D7 RID: 53719
	public abstract EEditBuildItemAvailability GetItemAvailability(Item item);

	// Token: 0x0600D1D8 RID: 53720 RVA: 0x002026B0 File Offset: 0x002008B0
	public static void smethod_0(Item item)
	{
		Singleton<GUISounds>.Instance.PlayItemSound(item.ItemSound, EInventorySoundType.use, false);
	}

	// Token: 0x0600D1D9 RID: 53721 RVA: 0x0056B248 File Offset: 0x00569448
	public static void smethod_1(Item item)
	{
		if (!(item is Mod))
		{
			return;
		}
		if (item is MagazineItemClass)
		{
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuInstallMag);
			return;
		}
		EModClass modClass = ItemViewFactory.GetModClass(item.GetType());
		if (!Singleton<GUISounds>.Instance.PlayItemSound(modClass))
		{
			Singleton<GUISounds>.Instance.PlayItemSound(item.ItemSound, EInventorySoundType.use, false);
		}
	}

	// Token: 0x0600D1DA RID: 53722 RVA: 0x0056B2A0 File Offset: 0x005694A0
	public bool Select(Item item, Slot slot, out Error error)
	{
		Item containedItem = slot.ContainedItem;
		if (item == containedItem)
		{
			error = null;
			return true;
		}
		if (!this.Select(item, slot, false, out error))
		{
			return false;
		}
		if (item == null)
		{
			GClass3467.smethod_0(containedItem);
		}
		else
		{
			GClass3467.smethod_1(item);
		}
		return true;
	}

	// Token: 0x0600D1DB RID: 53723 RVA: 0x0056B2E0 File Offset: 0x005694E0
	public bool SelectCheck(Item item, Slot slot, out Error error)
	{
		Item containedItem = slot.ContainedItem;
		if (item == containedItem)
		{
			error = null;
			return true;
		}
		return this.Select(item, slot, true, out error);
	}

	// Token: 0x0400A29F RID: 41631
	[CompilerGenerated]
	[NonSerialized]
	public InventoryController InventoryController_0_1;

	// Token: 0x0400A2A0 RID: 41632
	[CompilerGenerated]
	[NonSerialized]
	public CompoundItem[] CompoundItem_0_1;
}
