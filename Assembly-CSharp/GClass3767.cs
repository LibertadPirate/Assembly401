using System;
using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E25 RID: 7717
public class GClass3767 : ContextInteractionsAbstractClass
{
	// Token: 0x17002882 RID: 10370
	// (get) Token: 0x0600ECDB RID: 60635 RVA: 0x00216931 File Offset: 0x00214B31
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			return GClass3767.Ienumerable_2;
		}
	}

	// Token: 0x17002883 RID: 10371
	// (get) Token: 0x0600ECDC RID: 60636 RVA: 0x00216938 File Offset: 0x00214B38
	public override IEnumerable<EItemInfoButton> SubInteractions
	{
		get
		{
			return base.SubInteractions.Append(EItemInfoButton.AddToWishlist);
		}
	}

	// Token: 0x0600ECDD RID: 60637 RVA: 0x00216947 File Offset: 0x00214B47
	public GClass3767(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, Action closeAction) : base(itemContext, itemUiContext, closeAction)
	{
	}

	// Token: 0x0600ECDE RID: 60638 RVA: 0x005C2C14 File Offset: 0x005C0E14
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

	// Token: 0x0400B3E4 RID: 46052
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect,
		EItemInfoButton.Uninstall,
		EItemInfoButton.Examine,
		EItemInfoButton.Open,
		EItemInfoButton.Insure,
		EItemInfoButton.Repair,
		EItemInfoButton.Modding,
		EItemInfoButton.EditBuild,
		EItemInfoButton.FilterSearch,
		EItemInfoButton.LinkedSearch,
		EItemInfoButton.NeededSearch,
		EItemInfoButton.Tag,
		EItemInfoButton.ResetTag,
		EItemInfoButton.TurnOn,
		EItemInfoButton.TurnOff,
		EItemInfoButton.Fold,
		EItemInfoButton.Unfold,
		EItemInfoButton.Disassemble,
		EItemInfoButton.AddToWishlist,
		EItemInfoButton.SetPin,
		EItemInfoButton.SetUnPin,
		EItemInfoButton.SetLock,
		EItemInfoButton.SetUnLock,
		EItemInfoButton.Discard
	};
}
