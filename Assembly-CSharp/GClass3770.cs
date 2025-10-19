using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E28 RID: 7720
public class GClass3770 : ContextInteractionsAbstractClass
{
	// Token: 0x17002886 RID: 10374
	// (get) Token: 0x0600ECE7 RID: 60647 RVA: 0x002169BC File Offset: 0x00214BBC
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			return GClass3770.Ienumerable_2;
		}
	}

	// Token: 0x0600ECE8 RID: 60648 RVA: 0x002169C3 File Offset: 0x00214BC3
	public GClass3770(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, Action closeAction) : base(itemContext, itemUiContext, closeAction)
	{
	}

	// Token: 0x0600ECE9 RID: 60649 RVA: 0x002169CE File Offset: 0x00214BCE
	public override void ExecuteInteractionInternal(EItemInfoButton interaction)
	{
		if (interaction == EItemInfoButton.Uninstall)
		{
			base.method_24().HandleExceptions();
			return;
		}
		base.ExecuteInteractionInternal(interaction);
	}

	// Token: 0x0400B3EB RID: 46059
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect,
		EItemInfoButton.Uninstall,
		EItemInfoButton.Examine,
		EItemInfoButton.Equip,
		EItemInfoButton.Open,
		EItemInfoButton.Fold,
		EItemInfoButton.Unfold,
		EItemInfoButton.Disassemble,
		EItemInfoButton.SetPin,
		EItemInfoButton.SetUnPin,
		EItemInfoButton.SetLock,
		EItemInfoButton.SetUnLock,
		EItemInfoButton.Discard
	};
}
