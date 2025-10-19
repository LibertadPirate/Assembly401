using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E27 RID: 7719
public class GClass3769 : ContextInteractionsAbstractClass
{
	// Token: 0x17002885 RID: 10373
	// (get) Token: 0x0600ECE4 RID: 60644 RVA: 0x0021697E File Offset: 0x00214B7E
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			if (this.Bool_1)
			{
				return GClass3769.Ienumerable_4;
			}
			if (!this.Bool_0)
			{
				return GClass3769.Ienumerable_3;
			}
			return GClass3769.Ienumerable_2;
		}
	}

	// Token: 0x0600ECE5 RID: 60645 RVA: 0x002169A1 File Offset: 0x00214BA1
	public GClass3769(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, bool isPlayerStash, bool canAddToFavorites, Action closeAction) : base(itemContext, itemUiContext, closeAction)
	{
		this.Bool_1 = isPlayerStash;
		this.Bool_0 = canAddToFavorites;
	}

	// Token: 0x0400B3E6 RID: 46054
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400B3E7 RID: 46055
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.Examine,
		EItemInfoButton.Inspect,
		EItemInfoButton.Open,
		EItemInfoButton.Fold,
		EItemInfoButton.Unfold,
		EItemInfoButton.AddToFavorites,
		EItemInfoButton.RemoveFromFavorites
	};

	// Token: 0x0400B3E8 RID: 46056
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_3 = new List<EItemInfoButton>
	{
		EItemInfoButton.Examine,
		EItemInfoButton.Inspect,
		EItemInfoButton.Open,
		EItemInfoButton.Fold,
		EItemInfoButton.Unfold
	};

	// Token: 0x0400B3E9 RID: 46057
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_4 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect,
		EItemInfoButton.Uninstall,
		EItemInfoButton.Examine,
		EItemInfoButton.Modding,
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

	// Token: 0x0400B3EA RID: 46058
	[NonSerialized]
	public bool Bool_1;
}
