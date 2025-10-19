using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E1F RID: 7711
public class GClass3762 : ContextInteractionsAbstractClass
{
	// Token: 0x17002879 RID: 10361
	// (get) Token: 0x0600ECC0 RID: 60608 RVA: 0x00216761 File Offset: 0x00214961
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			IEnumerator<EItemInfoButton> enumerator = GClass3762.Ienumerable_2.GetEnumerator();
			for (;;)
			{
				try
				{
					IL_50:
					if (!enumerator.MoveNext())
					{
						break;
					}
					goto IL_A4;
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
				IL_A4:
				EItemInfoButton eitemInfoButton = enumerator.Current;
				yield return eitemInfoButton;
				goto IL_48;
			}
			enumerator = null;
			if (this.Gclass3456_0.ModdingSelectionContext.GetItemAvailability(this.Item_0) == EEditBuildItemAvailability.InInventory && this.Item_0.PinLockState == EItemPinLockState.Locked)
			{
				yield return EItemInfoButton.SetUnLock;
			}
			yield break;
			yield break;
		}
	}

	// Token: 0x0600ECC1 RID: 60609 RVA: 0x00216771 File Offset: 0x00214971
	public GClass3762(GClass3456 itemContext, ItemUiContext itemUiContext, Action closeAction) : base(itemContext, itemUiContext, closeAction)
	{
		this.Gclass3456_0 = itemContext;
	}

	// Token: 0x0400B3D9 RID: 46041
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect,
		EItemInfoButton.FilterSearch,
		EItemInfoButton.LinkedSearch,
		EItemInfoButton.NeededSearch
	};

	// Token: 0x0400B3DA RID: 46042
	[NonSerialized]
	public GClass3456 Gclass3456_0;
}
