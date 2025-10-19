using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E23 RID: 7715
public class GClass3765 : ContextInteractionsAbstractClass
{
	// Token: 0x1700287E RID: 10366
	// (get) Token: 0x0600ECD2 RID: 60626 RVA: 0x002168DF File Offset: 0x00214ADF
	public override bool ExaminationRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700287F RID: 10367
	// (get) Token: 0x0600ECD3 RID: 60627 RVA: 0x002168E2 File Offset: 0x00214AE2
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			IEnumerator<EItemInfoButton> enumerator = GClass3765.Ienumerable_2.GetEnumerator();
			for (;;)
			{
				try
				{
					IL_50:
					if (!enumerator.MoveNext())
					{
						break;
					}
					goto IL_8B;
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
				IL_8B:
				EItemInfoButton eitemInfoButton = enumerator.Current;
				yield return eitemInfoButton;
				goto IL_48;
			}
			enumerator = null;
			if (this.Item_0.PinLockState == EItemPinLockState.Locked)
			{
				yield return EItemInfoButton.SetUnLock;
			}
			yield break;
			yield break;
		}
	}

	// Token: 0x0600ECD4 RID: 60628 RVA: 0x002168F2 File Offset: 0x00214AF2
	public GClass3765(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, Action closeAction = null) : base(itemContext, itemUiContext, closeAction)
	{
	}

	// Token: 0x0400B3E2 RID: 46050
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect
	};
}
