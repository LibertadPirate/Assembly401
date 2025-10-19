using System;
using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001B4F RID: 6991
public class GClass3755 : ContextInteractionsAbstractClass
{
	// Token: 0x17002446 RID: 9286
	// (get) Token: 0x0600D41F RID: 54303 RVA: 0x002045EE File Offset: 0x002027EE
	public override IEnumerable<EItemInfoButton> SubInteractions
	{
		get
		{
			return base.SubInteractions.Append(EItemInfoButton.AddToWishlist);
		}
	}

	// Token: 0x17002447 RID: 9287
	// (get) Token: 0x0600D420 RID: 54304 RVA: 0x002045FD File Offset: 0x002027FD
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			return GClass3755.Ienumerable_2;
		}
	}

	// Token: 0x0600D421 RID: 54305 RVA: 0x00204604 File Offset: 0x00202804
	public GClass3755(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext) : base(itemContext, itemUiContext, null)
	{
	}

	// Token: 0x0600D422 RID: 54306 RVA: 0x005708D0 File Offset: 0x0056EAD0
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

	// Token: 0x0400A3C4 RID: 41924
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.EditBuild,
		EItemInfoButton.FilterSearch,
		EItemInfoButton.LinkedSearch,
		EItemInfoButton.NeededSearch,
		EItemInfoButton.AddToWishlist
	};
}
