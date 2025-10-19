using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E17 RID: 7703
public class GClass3760 : ContextInteractionsAbstractClass
{
	// Token: 0x1700285B RID: 10331
	// (get) Token: 0x0600EC83 RID: 60547 RVA: 0x00216450 File Offset: 0x00214650
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			return GClass3760.Ienumerable_2;
		}
	}

	// Token: 0x0600EC84 RID: 60548 RVA: 0x00216457 File Offset: 0x00214657
	public GClass3760(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, Action closeAction) : base(itemContext, itemUiContext, closeAction)
	{
	}

	// Token: 0x0400B3C3 RID: 46019
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.Open,
		EItemInfoButton.Inspect,
		EItemInfoButton.EditBuild,
		EItemInfoButton.FilterSearch,
		EItemInfoButton.LinkedSearch,
		EItemInfoButton.NeededSearch
	};
}
