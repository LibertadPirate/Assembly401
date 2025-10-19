using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E1E RID: 7710
public class GClass3759 : GClass3757
{
	// Token: 0x17002878 RID: 10360
	// (get) Token: 0x0600ECBD RID: 60605 RVA: 0x0021674D File Offset: 0x0021494D
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			return GClass3759.Ienumerable_2;
		}
	}

	// Token: 0x0600ECBE RID: 60606 RVA: 0x00216754 File Offset: 0x00214954
	public GClass3759(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, CompoundItem[] collections, Action closeAction) : base(itemContext, itemUiContext, collections, closeAction)
	{
	}

	// Token: 0x0400B3D8 RID: 46040
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect,
		EItemInfoButton.TopUp,
		EItemInfoButton.Reload,
		EItemInfoButton.Load,
		EItemInfoButton.Unload,
		EItemInfoButton.Install,
		EItemInfoButton.Uninstall,
		EItemInfoButton.Repair,
		EItemInfoButton.Insure,
		EItemInfoButton.Open,
		EItemInfoButton.Unpack,
		EItemInfoButton.UnloadAmmo,
		EItemInfoButton.LoadAmmo,
		EItemInfoButton.Examine,
		EItemInfoButton.CheckMagazine,
		EItemInfoButton.TurnOn,
		EItemInfoButton.TurnOff,
		EItemInfoButton.Fold,
		EItemInfoButton.Unfold,
		EItemInfoButton.Disassemble,
		EItemInfoButton.AddOffer,
		EItemInfoButton.Tag,
		EItemInfoButton.ResetTag,
		EItemInfoButton.AddToWishlist,
		EItemInfoButton.SetPin,
		EItemInfoButton.SetUnPin,
		EItemInfoButton.SetUnLock,
		EItemInfoButton.SetLock,
		EItemInfoButton.Discard
	};
}
