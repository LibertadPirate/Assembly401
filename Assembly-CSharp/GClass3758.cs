using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E1A RID: 7706
public class GClass3758 : GClass3757
{
	// Token: 0x1700285E RID: 10334
	// (get) Token: 0x0600EC8F RID: 60559 RVA: 0x002164FC File Offset: 0x002146FC
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			return GClass3758.Ienumerable_2;
		}
	}

	// Token: 0x0600EC90 RID: 60560 RVA: 0x00216503 File Offset: 0x00214703
	public GClass3758(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, CompoundItem[] collections, Action closeAction) : base(itemContext, itemUiContext, collections, closeAction)
	{
	}

	// Token: 0x0400B3C6 RID: 46022
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect,
		EItemInfoButton.ViewMap,
		EItemInfoButton.TopUp,
		EItemInfoButton.Reload,
		EItemInfoButton.Load,
		EItemInfoButton.Unload,
		EItemInfoButton.Equip,
		EItemInfoButton.Unequip,
		EItemInfoButton.Modding,
		EItemInfoButton.EditBuild,
		EItemInfoButton.Overlook,
		EItemInfoButton.Use,
		EItemInfoButton.UseAll,
		EItemInfoButton.HealAll,
		EItemInfoButton.Install,
		EItemInfoButton.Uninstall,
		EItemInfoButton.Repair,
		EItemInfoButton.Insure,
		EItemInfoButton.Open,
		EItemInfoButton.Unpack,
		EItemInfoButton.UnloadAmmo,
		EItemInfoButton.LoadAmmo,
		EItemInfoButton.ApplyMagPreset,
		EItemInfoButton.Examine,
		EItemInfoButton.CheckMagazine,
		EItemInfoButton.TurnOn,
		EItemInfoButton.TurnOff,
		EItemInfoButton.Fold,
		EItemInfoButton.Unfold,
		EItemInfoButton.Disassemble,
		EItemInfoButton.AddOffer,
		EItemInfoButton.FilterSearch,
		EItemInfoButton.LinkedSearch,
		EItemInfoButton.NeededSearch,
		EItemInfoButton.Tag,
		EItemInfoButton.ResetTag,
		EItemInfoButton.WatchProfile,
		EItemInfoButton.AddToWishlist,
		EItemInfoButton.SetPin,
		EItemInfoButton.SetLock,
		EItemInfoButton.SetUnPin,
		EItemInfoButton.SetUnLock,
		EItemInfoButton.Discard
	};
}
