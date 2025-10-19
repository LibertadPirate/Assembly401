using System;
using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02002082 RID: 8322
public class GClass3772 : ContextInteractionsAbstractClass
{
	// Token: 0x17002AEB RID: 10987
	// (get) Token: 0x060103A9 RID: 66473 RVA: 0x002288AC File Offset: 0x00226AAC
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			return GClass3772.Ienumerable_2;
		}
	}

	// Token: 0x17002AEC RID: 10988
	// (get) Token: 0x060103AA RID: 66474 RVA: 0x002288B3 File Offset: 0x00226AB3
	public override IEnumerable<EItemInfoButton> SubInteractions
	{
		get
		{
			return base.SubInteractions.Append(EItemInfoButton.AddToWishlist);
		}
	}

	// Token: 0x060103AB RID: 66475 RVA: 0x002288C2 File Offset: 0x00226AC2
	public GClass3772(RagFairClass ragfair, ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, Action onClose) : base(itemContext, itemUiContext, onClose)
	{
		this.RagFairClass = ragfair;
	}

	// Token: 0x060103AC RID: 66476 RVA: 0x002288D5 File Offset: 0x00226AD5
	public override void Search(GClass3943 ragfairSearch)
	{
		this.RagFairClass.SetSearch(ragfairSearch, true);
	}

	// Token: 0x060103AD RID: 66477 RVA: 0x0061CD3C File Offset: 0x0061AF3C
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

	// Token: 0x0400C751 RID: 51025
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect,
		EItemInfoButton.Open,
		EItemInfoButton.Examine,
		EItemInfoButton.EditBuild,
		EItemInfoButton.FilterSearch,
		EItemInfoButton.LinkedSearch,
		EItemInfoButton.NeededSearch,
		EItemInfoButton.AddToWishlist
	};

	// Token: 0x0400C752 RID: 51026
	[NonSerialized]
	public RagFairClass RagFairClass;
}
