using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001942 RID: 6466
public class ArmorItemClass : ArmoredEquipmentItemClass
{
	// Token: 0x0600C8D2 RID: 51410 RVA: 0x001FC8A5 File Offset: 0x001FAAA5
	public ArmorItemClass(string id, ArmorTemplateClass template) : base(id, template)
	{
		this.Components.Add(new ArmorHolderComponent(this, template));
	}

	// Token: 0x170020CC RID: 8396
	// (get) Token: 0x0600C8D3 RID: 51411 RVA: 0x001FC8C1 File Offset: 0x001FAAC1
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			IEnumerator<EItemInfoButton> enumerator = this.method_13().GetEnumerator();
			for (;;)
			{
				try
				{
					IL_51:
					if (!enumerator.MoveNext())
					{
						break;
					}
					goto IL_7D;
					IL_49:
					goto IL_51;
				}
				finally
				{
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				break;
				IL_7D:
				EItemInfoButton eitemInfoButton = enumerator.Current;
				yield return eitemInfoButton;
				goto IL_49;
			}
			enumerator = null;
			yield return EItemInfoButton.Modding;
			yield break;
			yield break;
		}
	}

	// Token: 0x0600C8D4 RID: 51412 RVA: 0x001FC8D1 File Offset: 0x001FAAD1
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EItemInfoButton> method_13()
	{
		return base.ItemInteractionButtons;
	}
}
