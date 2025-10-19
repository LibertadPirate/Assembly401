using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001902 RID: 6402
public abstract class GClass3112
{
	// Token: 0x0600C739 RID: 51001 RVA: 0x00550280 File Offset: 0x0054E480
	public static bool TryFindItem<TItemComponent>(this GClass3248 collection, string itemId, out TItemComponent component) where TItemComponent : GClass3379
	{
		bool result;
		using (GClass4062.BeginSampleWithToken("ContainerCollection.FindItem", "TryFindItem"))
		{
			Item item;
			component = (collection.TryFindItem(itemId, out item) ? item.GetItemComponent<TItemComponent>() : default(TItemComponent));
			result = (component != null);
		}
		return result;
	}

	// Token: 0x0600C73A RID: 51002 RVA: 0x005502F4 File Offset: 0x0054E4F4
	public static bool TryFindContainer(this GClass3248 collection, string containerId, string parentId, out EFT.InventoryLogic.IContainer container)
	{
		bool result;
		using (GClass4062.BeginSampleWithToken("ContainerCollection.FindContainer", "TryFindContainer"))
		{
			Item item;
			if (collection.TryFindItem(parentId, out item))
			{
				GClass3248 gclass = item as GClass3248;
				if (gclass != null)
				{
					container = gclass.GetContainer(containerId);
					return true;
				}
			}
			container = null;
			result = false;
		}
		return result;
	}

	// Token: 0x0600C73B RID: 51003 RVA: 0x0055035C File Offset: 0x0054E55C
	public static bool Contains(this GClass3248 container, Item item)
	{
		GClass3112.Class2309 @class = new GClass3112.Class2309();
		@class.container = container;
		return item.GetAllParentItems(false).Any(new Func<Item, bool>(@class.method_0));
	}

	// Token: 0x020030F6 RID: 12534
	[CompilerGenerated]
	public class Class2309
	{
		// Token: 0x06013E59 RID: 81497 RVA: 0x002500BA File Offset: 0x0024E2BA
		public bool method_0(Item parentItem)
		{
			return parentItem == this.container;
		}

		// Token: 0x040109A3 RID: 68003
		public GClass3248 container;
	}
}
