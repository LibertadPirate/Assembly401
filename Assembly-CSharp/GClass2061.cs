using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x02001067 RID: 4199
public abstract class GClass2061
{
	// Token: 0x060083DF RID: 33759 RVA: 0x001CFB7E File Offset: 0x001CDD7E
	public static GClass1949 FromContainer(EFT.InventoryLogic.IContainer container)
	{
		return new GClass1949
		{
			ParentId = container.ParentItem.Id,
			ContainerId = container.ID
		};
	}

	// Token: 0x060083E0 RID: 33760 RVA: 0x001CFBA7 File Offset: 0x001CDDA7
	public static GClass1950 FromItemAddress(ItemAddress location)
	{
		return location.ToDescriptor();
	}

	// Token: 0x060083E1 RID: 33761 RVA: 0x00487328 File Offset: 0x00485528
	public static List<GClass1955> ToItemsDescriptorData(IEnumerable<DestroyedItemsStruct> itemCounts)
	{
		if (itemCounts == null)
		{
			return null;
		}
		List<GClass1955> list = null;
		foreach (DestroyedItemsStruct destroyedItemsStruct in itemCounts)
		{
			if (list == null)
			{
				list = new List<GClass1955>();
			}
			list.Add(destroyedItemsStruct.Data());
		}
		return list;
	}
}
