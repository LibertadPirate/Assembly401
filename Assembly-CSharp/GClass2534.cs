using System;
using EFT;
using EFT.Communications;

// Token: 0x020014F2 RID: 5362
public class GClass2534 : GClass2531
{
	// Token: 0x170019BD RID: 6589
	// (get) Token: 0x0600AABD RID: 43709 RVA: 0x001E9A00 File Offset: 0x001E7C00
	public override ENotificationIconType Icon
	{
		get
		{
			if (this.Nullable_0 != null)
			{
				return GClass2067.GroupToWishlistIcon(this.Nullable_0.Value);
			}
			return base.Icon;
		}
	}

	// Token: 0x170019BE RID: 6590
	// (get) Token: 0x0600AABE RID: 43710 RVA: 0x004FDF9C File Offset: 0x004FC19C
	public override string Description
	{
		get
		{
			int count = this.CustomizationClass.Count;
			string format = (count > 1) ? "You’ve purchased ({0}) offers. Check your stash!".Localized(null) : "ragfair/You’ve purchased the offer ({0}). Check your stash!".Localized(null);
			if (count == 1 && this.Nullable_0 != null)
			{
				format = "Wishlist/Notify/Purchase{0}".Localized(null);
			}
			string arg = (count > 1) ? count.ToString() : this.CustomizationClass[0].Exchangeable.Item.ShortName.Localized(null);
			return string.Format(format, arg);
		}
	}

	// Token: 0x0600AABF RID: 43711 RVA: 0x001E9A26 File Offset: 0x001E7C26
	public GClass2534(CustomizationClass purchases, EWishlistGroup? wishlistGroup)
	{
		this.CustomizationClass = purchases;
		this.Nullable_0 = wishlistGroup;
	}

	// Token: 0x040089AC RID: 35244
	[NonSerialized]
	public const string String_0 = "You’ve purchased ({0}) offers. Check your stash!";

	// Token: 0x040089AD RID: 35245
	[NonSerialized]
	public const string String_1 = "ragfair/You’ve purchased the offer ({0}). Check your stash!";

	// Token: 0x040089AE RID: 35246
	[NonSerialized]
	public const string String_2 = "Wishlist/Notify/Purchase{0}";

	// Token: 0x040089AF RID: 35247
	[NonSerialized]
	public CustomizationClass CustomizationClass;

	// Token: 0x040089B0 RID: 35248
	[NonSerialized]
	public EWishlistGroup? Nullable_0;
}
