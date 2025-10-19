using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E29 RID: 7721
public class GClass3771 : ContextInteractionsAbstractClass
{
	// Token: 0x17002887 RID: 10375
	// (get) Token: 0x0600ECEB RID: 60651 RVA: 0x002169E8 File Offset: 0x00214BE8
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			return GClass3771.Ienumerable_2;
		}
	}

	// Token: 0x0600ECEC RID: 60652 RVA: 0x002169EF File Offset: 0x00214BEF
	public GClass3771(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, Action closeAction) : base(itemContext, itemUiContext, closeAction)
	{
	}

	// Token: 0x0400B3EC RID: 46060
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.Examine,
		EItemInfoButton.Inspect,
		EItemInfoButton.Open,
		EItemInfoButton.Equip,
		EItemInfoButton.Discard
	};
}
