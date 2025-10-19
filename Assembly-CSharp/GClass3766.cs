using System;
using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E24 RID: 7716
public class GClass3766 : ContextInteractionsAbstractClass
{
	// Token: 0x17002880 RID: 10368
	// (get) Token: 0x0600ECD6 RID: 60630 RVA: 0x00216910 File Offset: 0x00214B10
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			return GClass3766.Ienumerable_2;
		}
	}

	// Token: 0x17002881 RID: 10369
	// (get) Token: 0x0600ECD7 RID: 60631 RVA: 0x00216917 File Offset: 0x00214B17
	public override IEnumerable<EItemInfoButton> SubInteractions
	{
		get
		{
			return base.SubInteractions.Append(EItemInfoButton.AddToWishlist);
		}
	}

	// Token: 0x0600ECD8 RID: 60632 RVA: 0x00216926 File Offset: 0x00214B26
	public GClass3766(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, Action closeAction) : base(itemContext, itemUiContext, closeAction)
	{
	}

	// Token: 0x0600ECD9 RID: 60633 RVA: 0x005C2B88 File Offset: 0x005C0D88
	public override void CreateSubInteractions(EItemInfoButton parentInteraction, ISubInteractions subInteractionsWrapper)
	{
		if (parentInteraction == EItemInfoButton.AddToWishlist)
		{
			GClass3782 subInteractions = new GClass3782(this.ItemContextAbstractClass, this.ItemUiContext_1);
			subInteractionsWrapper.SetSubInteractions<GClass3782.EWishlistInteractions>(subInteractions);
			return;
		}
		base.CreateSubInteractions(parentInteraction, subInteractionsWrapper);
	}

	// Token: 0x0400B3E3 RID: 46051
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect,
		EItemInfoButton.Examine,
		EItemInfoButton.Open,
		EItemInfoButton.EditBuild,
		EItemInfoButton.FilterSearch,
		EItemInfoButton.LinkedSearch,
		EItemInfoButton.NeededSearch,
		EItemInfoButton.AddToWishlist
	};
}
