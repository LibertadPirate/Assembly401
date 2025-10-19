using System;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;

// Token: 0x020014F4 RID: 5364
public class GClass2539 : NotificationAbstractClass
{
	// Token: 0x170019C1 RID: 6593
	// (get) Token: 0x0600AAC4 RID: 43716 RVA: 0x001E9A74 File Offset: 0x001E7C74
	public override ENotificationIconType Icon
	{
		get
		{
			return GClass2067.GroupToWishlistIcon(this.EwishlistGroup_0);
		}
	}

	// Token: 0x170019C2 RID: 6594
	// (get) Token: 0x0600AAC5 RID: 43717 RVA: 0x001E9A81 File Offset: 0x001E7C81
	public override string Description
	{
		get
		{
			return string.Format("Wishlist/Notify/Purchase{0}".Localized(null), this.Item_0.ShortName.Localized(null));
		}
	}

	// Token: 0x0600AAC6 RID: 43718 RVA: 0x001E9AA4 File Offset: 0x001E7CA4
	public GClass2539(Item item, EWishlistGroup groupType)
	{
		this.Item_0 = item;
		this.EwishlistGroup_0 = groupType;
	}

	// Token: 0x040089B3 RID: 35251
	[NonSerialized]
	public const string String_0 = "Wishlist/Notify/Purchase{0}";

	// Token: 0x040089B4 RID: 35252
	[NonSerialized]
	public EWishlistGroup EwishlistGroup_0;

	// Token: 0x040089B5 RID: 35253
	[NonSerialized]
	public Item Item_0;
}
