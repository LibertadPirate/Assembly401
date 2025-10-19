using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001B40 RID: 6976
public class SearchContentOperationResultClass : GClass3515
{
	// Token: 0x0600D3B1 RID: 54193 RVA: 0x00204127 File Offset: 0x00202327
	public SearchContentOperationResultClass(ushort id, TraderControllerClass controller, IPlayerSearchController searchController, Profile profile, SearchableItemItemClass item) : base(id, controller, searchController, profile, item)
	{
	}

	// Token: 0x0600D3B2 RID: 54194 RVA: 0x00204136 File Offset: 0x00202336
	public static void smethod_4()
	{
		Singleton<GUISounds>.Instance.PlayItemSound("looting_luck2", EInventorySoundType.other, false);
	}

	// Token: 0x0600D3B3 RID: 54195 RVA: 0x00204149 File Offset: 0x00202349
	public static void smethod_5(Item item)
	{
		Singleton<GUISounds>.Instance.PlayItemSound(item.ItemSound, EInventorySoundType.drop, false);
	}

	// Token: 0x0600D3B4 RID: 54196 RVA: 0x0020415D File Offset: 0x0020235D
	public override void ExecuteInternal(Callback callback)
	{
		if (this.Bool_0)
		{
			SearchContentOperationResultClass.smethod_4();
		}
		base.ExecuteInternal(callback);
	}

	// Token: 0x0600D3B5 RID: 54197 RVA: 0x00204173 File Offset: 0x00202373
	public override void DiscoverItem(Item item)
	{
		base.DiscoverItem(item);
		if (!this.Bool_0)
		{
			SearchContentOperationResultClass.smethod_5(item);
		}
	}
}
