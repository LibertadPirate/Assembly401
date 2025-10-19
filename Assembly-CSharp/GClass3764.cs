using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E21 RID: 7713
public class GClass3764 : ContextInteractionsAbstractClass
{
	// Token: 0x1700287C RID: 10364
	// (get) Token: 0x0600ECC7 RID: 60615 RVA: 0x002167FD File Offset: 0x002149FD
	public override bool ExaminationRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700287D RID: 10365
	// (get) Token: 0x0600ECC8 RID: 60616 RVA: 0x00216800 File Offset: 0x00214A00
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			return GClass3764.IreadOnlyList_0;
		}
	}

	// Token: 0x0600ECC9 RID: 60617 RVA: 0x00216807 File Offset: 0x00214A07
	public GClass3764(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, Action closeAction = null) : base(itemContext, itemUiContext, closeAction)
	{
	}

	// Token: 0x0400B3DC RID: 46044
	[NonSerialized]
	public static IReadOnlyList<EItemInfoButton> IreadOnlyList_0 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect,
		EItemInfoButton.Examine
	};
}
