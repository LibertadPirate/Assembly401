using System;
using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E19 RID: 7705
public class GClass3761 : ContextInteractionsAbstractClass
{
	// Token: 0x1700285C RID: 10332
	// (get) Token: 0x0600EC8A RID: 60554 RVA: 0x002164D2 File Offset: 0x002146D2
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			IEnumerator<EItemInfoButton> enumerator = GClass3761.Ienumerable_2.GetEnumerator();
			for (;;)
			{
				try
				{
					IL_50:
					if (!enumerator.MoveNext())
					{
						break;
					}
					goto IL_98;
					IL_48:
					goto IL_50;
				}
				finally
				{
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				break;
				IL_98:
				EItemInfoButton eitemInfoButton = enumerator.Current;
				yield return eitemInfoButton;
				goto IL_48;
			}
			enumerator = null;
			if (this.ItemContextAbstractClass is GClass3455 && this.Item_0.PinLockState == EItemPinLockState.Locked)
			{
				yield return EItemInfoButton.SetUnLock;
			}
			yield break;
			yield break;
		}
	}

	// Token: 0x1700285D RID: 10333
	// (get) Token: 0x0600EC8B RID: 60555 RVA: 0x002164E2 File Offset: 0x002146E2
	public override IEnumerable<EItemInfoButton> SubInteractions
	{
		get
		{
			return base.SubInteractions.Append(EItemInfoButton.AddToWishlist);
		}
	}

	// Token: 0x0600EC8C RID: 60556 RVA: 0x002164F1 File Offset: 0x002146F1
	public GClass3761(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, Action closeAction) : base(itemContext, itemUiContext, closeAction)
	{
	}

	// Token: 0x0600EC8D RID: 60557 RVA: 0x005C16AC File Offset: 0x005BF8AC
	public override void CreateSubInteractions(EItemInfoButton parentInteraction, ISubInteractions subInteractionsWrapper)
	{
		if (parentInteraction == EItemInfoButton.AddToWishlist)
		{
			GClass3782 subInteractions = new GClass3782(this.ItemContextAbstractClass, this.ItemUiContext_1);
			subInteractionsWrapper.SetSubInteractions<GClass3782.EWishlistInteractions>(subInteractions);
			return;
		}
		base.CreateSubInteractions(parentInteraction, subInteractionsWrapper);
	}

	// Token: 0x0400B3C5 RID: 46021
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.Examine,
		EItemInfoButton.Inspect,
		EItemInfoButton.EditBuild,
		EItemInfoButton.FilterSearch,
		EItemInfoButton.LinkedSearch,
		EItemInfoButton.NeededSearch,
		EItemInfoButton.AddToWishlist
	};
}
