using System;
using System.Linq;
using EFT.InventoryLogic;

// Token: 0x0200192B RID: 6443
public abstract class GClass3124
{
	// Token: 0x0600C7F2 RID: 51186 RVA: 0x001FBE51 File Offset: 0x001FA051
	public static bool CheckItemExcludedFilter(this ItemFilter[] filters, Item item)
	{
		return GClass3124.smethod_0(filters, item, true);
	}

	// Token: 0x0600C7F3 RID: 51187 RVA: 0x001FBE5B File Offset: 0x001FA05B
	public static bool CheckItemFilter(this ItemFilter[] filters, Item item)
	{
		return GClass3124.smethod_0(filters, item, false);
	}

	// Token: 0x0600C7F4 RID: 51188 RVA: 0x00551EE8 File Offset: 0x005500E8
	public static bool smethod_0(ItemFilter[] filters, Item item, bool checkOnlyExclusive)
	{
		if (filters == null)
		{
			return true;
		}
		if (filters.Length == 0)
		{
			return true;
		}
		GClass3248 gclass = item as GClass3248;
		Item[] array = (gclass != null) ? gclass.GetAllItemsFromCollection().ToArray<Item>() : null;
		foreach (ItemFilter itemFilter in filters)
		{
			if (!(checkOnlyExclusive ? itemFilter.CheckItemExcludedFilter(item) : (itemFilter.CheckItemFilter(item) && itemFilter.CheckItemExcludedFilter(item))))
			{
				return false;
			}
			if (array != null && array.Length != 0)
			{
				for (int j = 0; j < array.Length; j++)
				{
					if (!itemFilter.CheckItemExcludedFilter(array[j]))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	// Token: 0x0600C7F5 RID: 51189 RVA: 0x001FBE65 File Offset: 0x001FA065
	public static bool CanAccept(this EFT.InventoryLogic.IContainer container, Item item)
	{
		return container.Filters.CheckItemFilter(item);
	}
}
