using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E26 RID: 7718
public class GClass3768 : ContextInteractionsAbstractClass
{
	// Token: 0x17002884 RID: 10372
	// (get) Token: 0x0600ECE0 RID: 60640 RVA: 0x00216952 File Offset: 0x00214B52
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			return GClass3768.Ienumerable_2;
		}
	}

	// Token: 0x0600ECE1 RID: 60641 RVA: 0x00216959 File Offset: 0x00214B59
	public GClass3768(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, Action closeAction) : base(itemContext, itemUiContext, closeAction)
	{
	}

	// Token: 0x0600ECE2 RID: 60642 RVA: 0x00216964 File Offset: 0x00214B64
	public override void ExecuteInteractionInternal(EItemInfoButton interaction)
	{
		if (interaction == EItemInfoButton.Uninstall)
		{
			base.method_24().HandleExceptions();
			return;
		}
		base.ExecuteInteractionInternal(interaction);
	}

	// Token: 0x0400B3E5 RID: 46053
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect,
		EItemInfoButton.Unequip,
		EItemInfoButton.Uninstall,
		EItemInfoButton.Examine,
		EItemInfoButton.Open,
		EItemInfoButton.UnloadAmmo,
		EItemInfoButton.Fold,
		EItemInfoButton.Unfold,
		EItemInfoButton.SetPin,
		EItemInfoButton.SetUnPin,
		EItemInfoButton.SetLock,
		EItemInfoButton.SetUnLock,
		EItemInfoButton.Discard
	};
}
