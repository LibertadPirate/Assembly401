using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E20 RID: 7712
public class GClass3763 : ContextInteractionsAbstractClass
{
	// Token: 0x1700287A RID: 10362
	// (get) Token: 0x0600ECC3 RID: 60611 RVA: 0x002167AE File Offset: 0x002149AE
	public override bool ExaminationRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700287B RID: 10363
	// (get) Token: 0x0600ECC4 RID: 60612 RVA: 0x002167B1 File Offset: 0x002149B1
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			return GClass3763.IreadOnlyList_0;
		}
	}

	// Token: 0x0600ECC5 RID: 60613 RVA: 0x002167B8 File Offset: 0x002149B8
	public GClass3763(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, Action closeAction = null) : base(itemContext, itemUiContext, closeAction)
	{
	}

	// Token: 0x0400B3DB RID: 46043
	[NonSerialized]
	public static IReadOnlyList<EItemInfoButton> IreadOnlyList_0 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect,
		EItemInfoButton.Examine,
		EItemInfoButton.FilterSearch,
		EItemInfoButton.LinkedSearch,
		EItemInfoButton.NeededSearch,
		EItemInfoButton.EditBuild
	};
}
