using System;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using EFT.UI;

// Token: 0x02001B3F RID: 6975
public class GClass3517 : SearchContentOperation, GInterface441
{
	// Token: 0x0600D3AC RID: 54188 RVA: 0x002040DF File Offset: 0x002022DF
	public GClass3517(ushort id, TraderControllerClass itemController, SearchableItemItemClass item) : base(id, itemController, item)
	{
	}

	// Token: 0x0600D3AD RID: 54189 RVA: 0x002040EA File Offset: 0x002022EA
	public override void ExecuteInternal(Callback callback)
	{
		this.Callback_0 = callback;
	}

	// Token: 0x0600D3AE RID: 54190 RVA: 0x002040F3 File Offset: 0x002022F3
	public override void Terminate()
	{
		this.Callback_0.Succeed();
	}

	// Token: 0x0600D3AF RID: 54191 RVA: 0x00204100 File Offset: 0x00202300
	public static void PlayInstantSearchSound()
	{
		Singleton<GUISounds>.Instance.PlayItemSound("looting_luck2", EInventorySoundType.other, false);
	}

	// Token: 0x0600D3B0 RID: 54192 RVA: 0x00204113 File Offset: 0x00202313
	public static void PlayDiscoverSound(Item item)
	{
		Singleton<GUISounds>.Instance.PlayItemSound(item.ItemSound, EInventorySoundType.drop, false);
	}

	// Token: 0x0400A37D RID: 41853
	[NonSerialized]
	public Callback Callback_0;
}
