using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02002080 RID: 8320
public class GClass3773 : GClass3772
{
	// Token: 0x17002AE8 RID: 10984
	// (get) Token: 0x0601039B RID: 66459 RVA: 0x00228767 File Offset: 0x00226967
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			IEnumerator<EItemInfoButton> enumerator = this.method_46().GetEnumerator();
			for (;;)
			{
				try
				{
					IL_5D:
					if (!enumerator.MoveNext())
					{
						break;
					}
					goto IL_8A;
					IL_55:
					goto IL_5D;
				}
				finally
				{
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				break;
				IL_8A:
				EItemInfoButton eitemInfoButton = enumerator.Current;
				yield return eitemInfoButton;
				goto IL_55;
			}
			enumerator = null;
			yield return EItemInfoButton.SetPin;
			yield return EItemInfoButton.SetUnPin;
			yield return EItemInfoButton.SetLock;
			yield return EItemInfoButton.SetUnLock;
			yield break;
			yield break;
		}
	}

	// Token: 0x0601039C RID: 66460 RVA: 0x00228777 File Offset: 0x00226977
	public GClass3773(RagFairClass ragfair, ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, Action onClose) : base(ragfair, itemContext, itemUiContext, onClose)
	{
	}

	// Token: 0x0601039D RID: 66461 RVA: 0x00228784 File Offset: 0x00226984
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EItemInfoButton> method_46()
	{
		return base.AvailableInteractions;
	}
}
