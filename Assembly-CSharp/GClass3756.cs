using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E0D RID: 7693
public class GClass3756 : ContextInteractionsAbstractClass
{
	// Token: 0x1700284B RID: 10315
	// (get) Token: 0x0600EC08 RID: 60424 RVA: 0x00215ECC File Offset: 0x002140CC
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			if (!this.Bool_0)
			{
				return GClass3756.Ienumerable_2;
			}
			return GClass3756.Ienumerable_3;
		}
	}

	// Token: 0x0600EC09 RID: 60425 RVA: 0x00215EE1 File Offset: 0x002140E1
	public GClass3756(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, Action closeAction, bool isSelected) : base(itemContext, itemUiContext, closeAction)
	{
		this.Bool_0 = isSelected;
	}

	// Token: 0x0400B3A9 RID: 45993
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400B3AA RID: 45994
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect,
		EItemInfoButton.Open,
		EItemInfoButton.Discard
	};

	// Token: 0x0400B3AB RID: 45995
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_3 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect
	};
}
