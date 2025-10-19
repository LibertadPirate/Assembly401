using System;
using EFT;
using EFT.Communications;

// Token: 0x02001507 RID: 5383
public class GClass2561 : NotificationAbstractClass
{
	// Token: 0x170019E4 RID: 6628
	// (get) Token: 0x0600AB06 RID: 43782 RVA: 0x001E9D8C File Offset: 0x001E7F8C
	public override ENotificationIconType Icon
	{
		get
		{
			return GClass2067.GroupToWishlistIcon(this.EwishlistGroup_0);
		}
	}

	// Token: 0x170019E5 RID: 6629
	// (get) Token: 0x0600AB07 RID: 43783 RVA: 0x001E9D99 File Offset: 0x001E7F99
	public override string Description
	{
		get
		{
			return string.Format("Wishlist/Notify/Default{0}".Localized(null), (this.String_0 + " Name").Localized(null));
		}
	}

	// Token: 0x0600AB08 RID: 43784 RVA: 0x001E9DC1 File Offset: 0x001E7FC1
	public GClass2561(string templateId, EWishlistGroup wishlistGroup)
	{
		this.String_0 = templateId;
		this.EwishlistGroup_0 = wishlistGroup;
	}

	// Token: 0x040089C6 RID: 35270
	public const string WISHLIST_NOTIFICATION = "Wishlist/Notify/Default{0}";

	// Token: 0x040089C7 RID: 35271
	[NonSerialized]
	public string String_0;

	// Token: 0x040089C8 RID: 35272
	[NonSerialized]
	public EWishlistGroup EwishlistGroup_0;
}
