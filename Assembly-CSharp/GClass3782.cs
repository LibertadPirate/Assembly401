using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.UI;
using UnityEngine;

// Token: 0x02001E2A RID: 7722
public class GClass3782 : ItemInfoInteractionsAbstractClass<GClass3782.EWishlistInteractions>
{
	// Token: 0x17002888 RID: 10376
	// (get) Token: 0x0600ECEE RID: 60654 RVA: 0x00216A2C File Offset: 0x00214C2C
	public override Dictionary<GClass3782.EWishlistInteractions, string> CustomNames
	{
		get
		{
			return this.Dictionary_1;
		}
	}

	// Token: 0x17002889 RID: 10377
	// (get) Token: 0x0600ECEF RID: 60655 RVA: 0x00216A34 File Offset: 0x00214C34
	public override bool HasIcons
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600ECF0 RID: 60656 RVA: 0x005C2F14 File Offset: 0x005C1114
	public GClass3782(ItemContextAbstractClass itemContext, ItemUiContext uiContext) : base(uiContext)
	{
		this.ItemContextAbstractClass = itemContext;
	}

	// Token: 0x0600ECF1 RID: 60657 RVA: 0x005C2F84 File Offset: 0x005C1184
	public override void ExecuteInteractionInternal(GClass3782.EWishlistInteractions interaction)
	{
		if (interaction == GClass3782.EWishlistInteractions.RemoveFromWishlist)
		{
			this.ItemUiContext_0.RemoveFromWishList(this.ItemContextAbstractClass.Item.TemplateId);
			return;
		}
		this.ItemUiContext_0.AddToWishList(this.ItemContextAbstractClass.Item.TemplateId, GClass3782.smethod_0(interaction));
	}

	// Token: 0x0600ECF2 RID: 60658 RVA: 0x00216A37 File Offset: 0x00214C37
	public override bool IsActive(GClass3782.EWishlistInteractions button)
	{
		return true;
	}

	// Token: 0x0600ECF3 RID: 60659 RVA: 0x005C2FD4 File Offset: 0x005C11D4
	public override IResult IsInteractive(GClass3782.EWishlistInteractions button)
	{
		if (button == GClass3782.EWishlistInteractions.RemoveFromWishlist)
		{
			EWishlistGroup ewishlistGroup;
			if (this.ItemUiContext_0.WishlistManager.IsInWishlist(this.ItemContextAbstractClass.Item.TemplateId, false, out ewishlistGroup))
			{
				return new SuccessfulResult();
			}
			return new FailedResult("Not in wishlist", 0);
		}
		else
		{
			EWishlistGroup ewishlistGroup2 = GClass3782.smethod_0(button);
			EWishlistGroup ewishlistGroup3;
			if (this.ItemUiContext_0.WishlistManager.IsInWishlist(this.ItemContextAbstractClass.Item.TemplateId, false, out ewishlistGroup3) && ewishlistGroup3 == ewishlistGroup2)
			{
				return new FailedResult("Already in this group", 0);
			}
			return new SuccessfulResult();
		}
	}

	// Token: 0x0600ECF4 RID: 60660 RVA: 0x005C3060 File Offset: 0x005C1260
	public override bool TryGetCustomIcon(GClass3782.EWishlistInteractions key, out Sprite icon)
	{
		icon = null;
		if (key == GClass3782.EWishlistInteractions.RemoveFromWishlist)
		{
			return false;
		}
		EWishlistGroup key2 = GClass3782.smethod_0(key);
		return EFTHardSettings.Instance.StaticIcons.WishlistSprites.TryGetValue(key2, out icon);
	}

	// Token: 0x0600ECF5 RID: 60661 RVA: 0x00216A3A File Offset: 0x00214C3A
	public static EWishlistGroup smethod_0(GClass3782.EWishlistInteractions interaction)
	{
		switch (interaction)
		{
		case GClass3782.EWishlistInteractions.Quests:
			return EWishlistGroup.Quests;
		case GClass3782.EWishlistInteractions.Equipment:
			return EWishlistGroup.Equipment;
		case GClass3782.EWishlistInteractions.Hideout:
			return EWishlistGroup.Hideout;
		case GClass3782.EWishlistInteractions.Other:
			return EWishlistGroup.Other;
		case GClass3782.EWishlistInteractions.Trading:
			return EWishlistGroup.Trading;
		default:
			throw new ArgumentOutOfRangeException("interaction", interaction, null);
		}
	}

	// Token: 0x0400B3ED RID: 46061
	[NonSerialized]
	public Dictionary<GClass3782.EWishlistInteractions, string> Dictionary_1 = new Dictionary<GClass3782.EWishlistInteractions, string>
	{
		{
			GClass3782.EWishlistInteractions.Equipment,
			"EWishlistGroup/Equipment"
		},
		{
			GClass3782.EWishlistInteractions.Quests,
			"EWishlistGroup/Quests"
		},
		{
			GClass3782.EWishlistInteractions.Hideout,
			"EWishlistGroup/Hideout"
		},
		{
			GClass3782.EWishlistInteractions.Trading,
			"EWishlistGroup/Trading"
		},
		{
			GClass3782.EWishlistInteractions.Other,
			"EWishlistGroup/Other"
		},
		{
			GClass3782.EWishlistInteractions.RemoveFromWishlist,
			"Wishlist/RemoveFromWishlist"
		}
	};

	// Token: 0x0400B3EE RID: 46062
	[NonSerialized]
	public ItemContextAbstractClass ItemContextAbstractClass;

	// Token: 0x020034B2 RID: 13490
	public enum EWishlistInteractions
	{
		// Token: 0x0401176B RID: 71531
		Quests,
		// Token: 0x0401176C RID: 71532
		Equipment,
		// Token: 0x0401176D RID: 71533
		Hideout,
		// Token: 0x0401176E RID: 71534
		Other,
		// Token: 0x0401176F RID: 71535
		Trading,
		// Token: 0x04011770 RID: 71536
		RemoveFromWishlist
	}
}
