using System;
using EFT;
using EFT.Communications;
using EFT.Hideout;
using Newtonsoft.Json;

// Token: 0x02001508 RID: 5384
public class GClass2560 : GClass2559
{
	// Token: 0x0600AB09 RID: 43785 RVA: 0x001E9DD7 File Offset: 0x001E7FD7
	public GClass2560(EHideoutNotificationType eventType, AreaTemplate areaTemplate, string templateId, EWishlistGroup? wishlistGroup, Action onClick) : base(eventType, areaTemplate, onClick)
	{
		this.TemplateId = templateId;
		this.Nullable_0 = wishlistGroup;
	}

	// Token: 0x170019E6 RID: 6630
	// (get) Token: 0x0600AB0A RID: 43786 RVA: 0x001E9DF2 File Offset: 0x001E7FF2
	public override ENotificationIconType Icon
	{
		get
		{
			if (this.Nullable_0 != null)
			{
				if (this.EventType == EHideoutNotificationType.ItemCollected)
				{
					return GClass2067.GroupToWishlistIcon(this.Nullable_0.Value);
				}
			}
			return base.Icon;
		}
	}

	// Token: 0x170019E7 RID: 6631
	// (get) Token: 0x0600AB0B RID: 43787 RVA: 0x004FE330 File Offset: 0x004FC530
	public override string Description
	{
		get
		{
			switch (this.EventType)
			{
			case EHideoutNotificationType.ItemReady:
				return string.Format("Production completed: {0}".Localized(null), (this.TemplateId + " Name").Localized(null));
			case EHideoutNotificationType.ItemCollected:
				if (this.Nullable_0 == null)
				{
					return string.Format("Item collected: {0}".Localized(null), (this.TemplateId + " Name").Localized(null));
				}
				return string.Format("Wishlist/Notify/Default{0}".Localized(null), (this.TemplateId + " Name").Localized(null));
			case EHideoutNotificationType.RepairComplete:
				return string.Format("Repair completed: {0}".Localized(null), (this.TemplateId + " Name").Localized(null));
			default:
				throw new Exception("HideoutItemNotification: unexpected eventType.");
			}
		}
	}

	// Token: 0x040089C9 RID: 35273
	public const string WISHLIST_NOTIFICATION = "Wishlist/Notify/Default{0}";

	// Token: 0x040089CA RID: 35274
	[JsonProperty("templateId")]
	public string TemplateId;

	// Token: 0x040089CB RID: 35275
	[NonSerialized]
	public EWishlistGroup? Nullable_0;
}
